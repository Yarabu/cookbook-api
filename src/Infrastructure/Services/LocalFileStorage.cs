using Application.Common.Interfaces.Services;
using Application.Common.Settings;

namespace Infrastructure.Services;

public class LocalFileStorage(ApplicationSettings settings) : IFileStorage
{
    public async Task SaveAsync(string path, Stream content, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(settings.FileStorage.RootPath, path);

        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, cancellationToken);
    }
}