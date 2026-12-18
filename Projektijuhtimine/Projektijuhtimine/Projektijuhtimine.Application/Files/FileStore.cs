namespace Projektijuhtimine.Application.Files;
public class FileStore
{
    private readonly IFileClient _client;
    public FileStore(IFileClient client) => _client = client;
    public Task<string> AddFileAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
        => _client.SaveAsync(content, fileName, cancellationToken);
    public Task<Stream?> GetFileAsync(string path, CancellationToken cancellationToken = default)
        => _client.OpenReadAsync(path, cancellationToken);
    public Task DeleteFileAsync(string path, CancellationToken cancellationToken = default)
        => _client.DeleteAsync(path, cancellationToken);
}
