namespace ExpenseService.Application.Interfaces;

public record StoredFile(string Url, string FileName, string ContentType);

public interface IFileStorage
{
    Task<StoredFile> SaveAsync(Stream content, string fileName, string contentType, CancellationToken ct = default);
}
