using LCR_Application.Common.Files;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace LCR_API.Common;

/// <summary>
/// Raises the request body limit of one endpoint to the configured file size
/// ("FileUpload:MaxFileSizeBytes") plus room for the form fields. Works on Kestrel and
/// on IIS (App Service on Windows), whose default limit is about 30 MB.
/// </summary>
/// <remarks>A resource filter, because it must run before model binding reads the body.</remarks>
[AttributeUsage(AttributeTargets.Method)]
public sealed class FileUploadLimitAttribute : Attribute, IResourceFilter
{
    private const long FormOverheadBytes = 1024 * 1024;

    /// <summary>The largest request an upload endpoint accepts.</summary>
    public static long BodyLimitFor(FileUploadOptions options) => options.MaxFileSizeBytes + FormOverheadBytes;

    public void OnResourceExecuting(ResourceExecutingContext context)
    {
        var feature = context.HttpContext.Features.Get<IHttpMaxRequestBodySizeFeature>();
        if (feature is { IsReadOnly: false })
        {
            var options = context.HttpContext.RequestServices.GetRequiredService<IOptions<FileUploadOptions>>();
            feature.MaxRequestBodySize = BodyLimitFor(options.Value);
        }
    }

    public void OnResourceExecuted(ResourceExecutedContext context)
    {
    }
}
