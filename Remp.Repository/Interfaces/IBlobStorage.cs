namespace Remp.Repository.Interfaces;

public interface IBlobStorage
{
    Task<string> UploadAsync(Stream content, string fileName, string contentType);
    Task<(Stream Content, string ContentType, string FileName)> DownloadAsync(string blobUrl);
    Task DeleteAsync(string blobUrl);
    string GetReadUrl(string blobUrl, TimeSpan lifetime);
}
