using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _webRootPath;

    public FileStorageService(string webRootPath)
    {
        _webRootPath = webRootPath;
    }

    public async Task<string> UploadAsync(
        Stream fileStream,
        string fileName,
        string folderName,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        var allowedExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        if (!allowedExtensions.Contains(extension))
            throw new InvalidOperationException(
                "Invalid image extension.");

        if (folderName.Contains("..") ||
            Path.IsPathRooted(folderName))
            throw new InvalidOperationException(
                "Invalid folder name.");

        var generatedFileName =
            $"{Guid.NewGuid():N}{extension}";

        var folderPath = Path.Combine(
            _webRootPath,
            "uploads",
            folderName);

        Directory.CreateDirectory(folderPath);

        var filePath = Path.Combine(
            folderPath,
            generatedFileName);

        await using var outputStream = new FileStream(
            filePath,
            FileMode.CreateNew);

        await fileStream.CopyToAsync(
            outputStream,
            cancellationToken);

        return $"/uploads/{folderName}/{generatedFileName}";
    }

    public Task DeleteAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return Task.CompletedTask;

        var uploadsRoot = Path.GetFullPath(
            Path.Combine(_webRootPath, "uploads"));

        var fullPath = Path.GetFullPath(
            Path.Combine(
                _webRootPath,
                filePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));

        if (!fullPath.StartsWith(
                uploadsRoot + Path.DirectorySeparatorChar,
                StringComparison.Ordinal))
            throw new InvalidOperationException("Invalid file path.");

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}