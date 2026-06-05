namespace GLMS.Api.Services;

// pdf files on disk under Uploads/Contracts - api owns storage in part 3
public class SignedAgreementStorageService
{
    private readonly IWebHostEnvironment _env;
    private readonly FileTypeValidator _validator;

    public SignedAgreementStorageService(IWebHostEnvironment env, FileTypeValidator validator)
    {
        _env = env;
        _validator = validator;
    }

    private string ContractsFolder =>
        Path.Combine(_env.ContentRootPath, "Uploads", "Contracts");

    public async Task<string> SavePdfAsync(IFormFile file, CancellationToken ct = default)
    {
        if (file is null || file.Length == 0)
            throw new ArgumentException("A PDF file is required.", nameof(file));

        _validator.EnsurePdfOnly(file.FileName);

        Directory.CreateDirectory(ContractsFolder);

        var storedName = $"{Guid.NewGuid():N}.pdf";
        var fullPath = Path.Combine(ContractsFolder, storedName);

        await using var stream = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write);
        await file.CopyToAsync(stream, ct);

        return storedName;
    }

    public string? GetFullPath(string? storedFileName)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
            return null;

        var safeName = Path.GetFileName(storedFileName);
        var fullPath = Path.Combine(ContractsFolder, safeName);
        return File.Exists(fullPath) ? fullPath : null;
    }

    public void TryDelete(string? storedFileName)
    {
        var fullPath = GetFullPath(storedFileName);
        if (fullPath is not null)
            File.Delete(fullPath);
    }
}

// References (accessed 5 Jun 2026):
// - IFormFile upload: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads
