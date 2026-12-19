namespace project.Services;

public class FileService
{
    private readonly IWebHostEnvironment _env;

    public FileService(IWebHostEnvironment env)
    {
        _env = env;
    }

    /// <summary>Legacy method — kept for backward compatibility.</summary>
    public async Task<string> UploadImageAsync(IFormFile file, string subFolder = "profiles")
        => await SaveFileAsync(file, subFolder);

    /// <summary>Saves an uploaded file under wwwroot/uploads/{subFolder}/ and returns the web-relative path.</summary>
    public async Task<string> SaveFileAsync(IFormFile file, string subFolder = "uploads")
    {
        if (file == null || file.Length == 0)
            return string.Empty;

        var folderPath = Path.Combine(_env.WebRootPath, "uploads", subFolder);
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        var ext      = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/{subFolder}/{fileName}";
    }

    /// <summary>Deletes a file given its web-relative path (e.g. /uploads/categories/abc.png).</summary>
    public void DeleteFile(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return;

        var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
