namespace LCR_Infrastructure.Services.Storage;

/// <summary>Settings for <see cref="LocalFileStorage"/>, read from the "FileStorage" config section.</summary>
public sealed class LocalFileStorageOptions
{
    /// <summary>The appsettings.json section these options are read from.</summary>
    public const string SectionName = "FileStorage";

    /// <summary>Folder that holds the uploaded files. A relative path starts at the app's folder.</summary>
    public string RootPath { get; set; } = "App_Data/uploads";
}
