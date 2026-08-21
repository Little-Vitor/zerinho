using Microsoft.Extensions.Configuration;
using UserService.Application.Interfaces;

namespace UserService.Infrastructure.Storage;

/// <summary>
/// Armazenamento local em disco, usado em desenvolvimento. Em produção, deve ser substituído
/// por um provedor de object storage (decisão de hospedagem em aberto).
/// </summary>
public class LocalFileStorage : IFileStorage
{
    private readonly string _basePath;
    private readonly string _publicBaseUrl;

    public LocalFileStorage(IConfiguration configuration)
    {
        _basePath = configuration["FileStorage:BasePath"] ?? "uploads";
        _publicBaseUrl = configuration["FileStorage:PublicBaseUrl"] ?? "http://localhost:5002/uploads/avatars";
        Directory.CreateDirectory(_basePath);
    }

    public async Task<StoredFile> SaveAsync(Stream content, string fileName, string contentType, CancellationToken ct = default)
    {
        var safeFileName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var fullPath = Path.Combine(_basePath, safeFileName);

        await using var fileStream = File.Create(fullPath);
        await content.CopyToAsync(fileStream, ct);

        var url = $"{_publicBaseUrl.TrimEnd('/')}/{safeFileName}";
        return new StoredFile(url, fileName, contentType);
    }
}
