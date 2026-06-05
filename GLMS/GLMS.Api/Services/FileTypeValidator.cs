namespace GLMS.Api.Services;

// same pdf-only rule as part 2 mvc - lives in api now cos pdf upload happens here
public class FileTypeValidator
{
    public void EnsurePdfOnly(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.", nameof(fileName));

        var ext = Path.GetExtension(fileName);
        if (!string.Equals(ext, ".pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Invalid file type. Only .pdf files are allowed.", nameof(fileName));
    }
}

// References (accessed 5 Jun 2026):
// - Path.GetExtension: https://learn.microsoft.com/en-us/dotnet/api/system.io.path.getextension
