using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Remp.Repository.Interfaces;

namespace Remp.Repository.Repositories;

public class BlobStorage : IBlobStorage
{
    private readonly BlobContainerClient _container;
    public BlobStorage(BlobContainerClient container)
    {
        _container = container;
    }

    public async Task<string> UploadAsync(Stream content, string fileName, string contentType)
    {
        var blobName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var blob = _container.GetBlobClient(blobName);

        await blob.UploadAsync(content, new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
        });
        return blob.Uri.ToString();
    }

    public async Task<(Stream Content, string ContentType, string FileName)> DownloadAsync(string blobUrl)
    {
        var blob = _container.GetBlobClient(GetBlobName(blobUrl));
        var result = await blob.DownloadStreamingAsync();
        return (result.Value.Content, result.Value.Details.ContentType, blob.Name);
    }

    public async Task DeleteAsync(string blobUrl)
    {
        await _container.GetBlobClient(GetBlobName(blobUrl)).DeleteIfExistsAsync();
    }

    public string GetReadUrl(string blobUrl, TimeSpan lifeTime)
    {
        var blob = _container.GetBlobClient(GetBlobName(blobUrl));
        return blob.GenerateSasUri(BlobSasPermissions.Read, DateTimeOffset.UtcNow.Add(lifeTime)).ToString();
    }

    private static string GetBlobName(string blobUrl) =>
        new BlobUriBuilder(new Uri(blobUrl)).BlobName;
}
