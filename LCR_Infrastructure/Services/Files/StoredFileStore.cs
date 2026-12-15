using System.Data;
using LCR_Application.Common.Files;
using LCR_Domain.Common;
using LCR_Domain.Entities;
using LCR_Infrastructure.Config;
using LCR_Infrastructure.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LCR_Infrastructure.Services.Files;

/// <summary>
/// EF Core implementation of <see cref="IStoredFileStore{TEntity}"/>. One open generic class
/// serves FileDocuments and FileImages. Metadata reads never load the bytes, and downloads
/// stream the bytes from SQL Server instead of buffering the whole file.
/// </summary>
/// <typeparam name="TEntity">FileDocument or FileImage.</typeparam>
/// <param name="context">The request's shared DbContext.</param>
/// <param name="timeProvider">The clock, for UpdatedAtUtc on direct updates.</param>
internal sealed class StoredFileStore<TEntity>(ApplicationContext context, TimeProvider timeProvider) : IStoredFileStore<TEntity>
    where TEntity : StoredFileEntity
{
    /// <inheritdoc />
    public StoredFileKind Kind { get; } = typeof(TEntity) == typeof(FileImage) ? StoredFileKind.Image : StoredFileKind.Document;

    /// <inheritdoc />
    public Task<StoredFileRecord?> FindAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var kind = Kind;

        // The owner comes from the parent profile through the shadow ProfileId key: one SQL query with a subquery.
        return context.Set<TEntity>()
            .AsNoTracking()
            .Where(f => f.Id == id)
            .Select(f => new StoredFileRecord(
                new StoredFileDto(
                    f.Id,
                    kind,
                    f.Name,
                    f.Description,
                    f.OriginalName,
                    f.ContentType,
                    f.FileSize,
                    f.CreatedAtUtc,
                    f.UpdatedAtUtc),
                context.Profiles
                    .Where(p => p.Id == EF.Property<Guid>(f, ShadowKeys.ProfileId))
                    .Select(p => p.OwnerId)
                    .FirstOrDefault()))
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Stream?> OpenContentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entityType = context.Model.FindEntityType(typeof(TEntity))
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} is not part of the EF Core model.");

        // Table and column names come from the EF model, never from user input.
        var table = entityType.GetSchema() is { } schema
            ? $"[{schema}].[{entityType.GetTableName()}]"
            : $"[{entityType.GetTableName()}]";
        var contentColumn = entityType.FindProperty(nameof(StoredFileEntity.Content))!.GetColumnName();
        var idColumn = entityType.FindProperty(nameof(StoredFileEntity.Id))!.GetColumnName();

        // A connection of its own: the stream outlives the action method and is read while
        // the response is written, so it must not depend on the DbContext's connection.
        var connection = new SqlConnection(context.Database.GetConnectionString());
        SqlCommand? command = null;
        SqlDataReader? reader = null;

        try
        {
            await connection.OpenAsync(cancellationToken);

            command = connection.CreateCommand();
            command.CommandText = $"SELECT [{contentColumn}] FROM {table} WHERE [{idColumn}] = @id";
            command.Parameters.Add(new SqlParameter("@id", SqlDbType.UniqueIdentifier) { Value = id });

            // SequentialAccess lets GetStream read the varbinary(max) in chunks.
            reader = await command.ExecuteReaderAsync(CommandBehavior.SequentialAccess | CommandBehavior.SingleRow, cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                await DisposeAllAsync(reader, command, connection);
                return null;
            }

            return new OwningStream(reader.GetStream(0), reader, command, connection);
        }
        catch
        {
            await DisposeAllAsync(reader, command, connection);
            throw;
        }
    }

    /// <inheritdoc />
    public void Add(TEntity file, Guid profileId)
    {
        context.Set<TEntity>().Add(file);
        context.Entry(file).Property(ShadowKeys.ProfileId).CurrentValue = profileId;
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(Guid id, StoredFileChanges changes, CancellationToken cancellationToken = default)
    {
        // ExecuteUpdate writes one UPDATE without loading the old bytes. It bypasses the
        // change tracker, so UpdatedAtUtc is set here instead of by AuditTimestampsInterceptor.
        DateTime? now = timeProvider.GetUtcNow().UtcDateTime;

        var rows = await context.Set<TEntity>()
            .Where(f => f.Id == id)
            .ExecuteUpdateAsync(
                setters =>
                {
                    setters.SetProperty(f => f.Name, changes.Name);
                    setters.SetProperty(f => f.Description, changes.Description);
                    setters.SetProperty(f => f.UpdatedAtUtc, now);

                    if (changes.Content is { } content)
                    {
                        setters.SetProperty(f => f.Content, content);
                        setters.SetProperty(f => f.FileSize, (long?)content.LongLength);
                        setters.SetProperty(f => f.ContentType, changes.ContentType ?? "application/octet-stream");
                        setters.SetProperty(f => f.OriginalName, changes.OriginalName);
                    }
                },
                cancellationToken);

        return rows > 0;
    }

    private static async Task DisposeAllAsync(SqlDataReader? reader, SqlCommand? command, SqlConnection connection)
    {
        if (reader is not null)
        {
            await reader.DisposeAsync();
        }

        if (command is not null)
        {
            await command.DisposeAsync();
        }

        await connection.DisposeAsync();
    }

    /// <summary>The content stream, which also closes the reader, command and connection when disposed.</summary>
    private sealed class OwningStream(Stream inner, SqlDataReader reader, SqlCommand command, SqlConnection connection) : Stream
    {
        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(byte[] buffer, int offset, int count) => inner.Read(buffer, offset, count);

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
            inner.ReadAsync(buffer, offset, count, cancellationToken);

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) =>
            inner.ReadAsync(buffer, cancellationToken);

        public override void Flush()
        {
        }

        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                inner.Dispose();
                reader.Dispose();
                command.Dispose();
                connection.Dispose();
            }

            base.Dispose(disposing);
        }

        public override async ValueTask DisposeAsync()
        {
            await inner.DisposeAsync();
            await DisposeAllAsync(reader, command, connection);
            GC.SuppressFinalize(this);
        }
    }
}
