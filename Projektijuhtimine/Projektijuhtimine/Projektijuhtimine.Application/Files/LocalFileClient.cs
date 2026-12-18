namespace Projektijuhtimine.Application.Files;
public class LocalFileClient : IFileClient
{
    private readonly string _root;
    public LocalFileClient(string root) { _root = Path.GetFullPath(root); Directory.CreateDirectory(_root); }
    public async Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        var safeName = Path.GetFileName(fileName);
        var storedName = $"{Guid.NewGuid():N}_{safeName}";
        var fullPath = Path.Combine(_root, storedName);
        await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(output, cancellationToken);
        return storedName;
    }
    private string Resolve(string storedPath)
    {
        var name = Path.GetFileName(storedPath);
        var full = Path.GetFullPath(Path.Combine(_root, name));
        if (!full.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Vigane failitee.");
        return full;
    }
    public Task<Stream?> OpenReadAsync(string storedPath, CancellationToken cancellationToken = default)
    {
        var path = Resolve(storedPath);
        Stream? result = File.Exists(path) ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read) : null;
        return Task.FromResult(result);
    }
    public Task DeleteAsync(string storedPath, CancellationToken cancellationToken = default)
    {
        var path = Resolve(storedPath);
        if (File.Exists(path)) File.Delete(path);
        return Task.CompletedTask;
    }
}
