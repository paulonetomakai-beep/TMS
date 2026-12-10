namespace SaresErp.Data;

public interface IErpDocumentStorage
{
    Task<string> SaveAsync(Guid companyId, Guid documentId, string extension, Stream content, CancellationToken cancellationToken);
    Task DeleteAsync(string storageKey, CancellationToken cancellationToken);
    Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken);
}

public sealed class LocalErpDocumentStorage(IWebHostEnvironment environment) : IErpDocumentStorage
{
    private readonly string root = Path.GetFullPath(Path.Combine(environment.ContentRootPath, "App_Data", "documents"));

    public async Task<string> SaveAsync(Guid companyId, Guid documentId, string extension, Stream content, CancellationToken cancellationToken)
    {
        var storageKey = $"{companyId:N}/{documentId:N}{extension}";
        var path = ResolvePath(storageKey);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await using var target = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous);
        try
        {
            await content.CopyToAsync(target, cancellationToken);
        }
        catch
        {
            await target.DisposeAsync();
            File.Delete(path);
            throw;
        }
        return storageKey;
    }

    public Task DeleteAsync(string storageKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        File.Delete(ResolvePath(storageKey));
        return Task.CompletedTask;
    }

    public Task<Stream> OpenReadAsync(string storageKey, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Stream content = new FileStream(ResolvePath(storageKey), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
        return Task.FromResult(content);
    }

    private string ResolvePath(string storageKey)
    {
        if (Path.IsPathRooted(storageKey))
            throw new InvalidOperationException("A chave de armazenamento tem de ser relativa.");

        var relativePath = storageKey.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
        var path = Path.GetFullPath(Path.Combine(root, relativePath));
        var rootPrefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
        if (!path.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("A chave de armazenamento está fora da pasta documental.");
        return path;
    }
}
