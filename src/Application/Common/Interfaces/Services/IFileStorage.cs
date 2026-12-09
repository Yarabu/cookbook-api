namespace Application.Common.Interfaces.Services;

public interface IFileStorage
{
    Task SaveAsync(string path, Stream content, CancellationToken cancellationToken);
}