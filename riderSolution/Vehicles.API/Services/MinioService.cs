using Minio;
using Minio.DataModel.Args;
using Microsoft.Extensions.Options;
using Vehicles.API.Options;

namespace Vehicles.API.Services;

public class MinioService
{
    private readonly IMinioClient _minioClient;
    /// <summary>Client used only for presigned URL generation. When PublicHost is set, this uses that endpoint so URLs work in the browser.</summary>
    private readonly IMinioClient _presignedUrlClient;
    private readonly MinioSettings _settings;
    private bool _bucketEnsured;

    public MinioService(IOptions<MinioSettings> options)
    {
        _settings = options.Value;

        var host = (_settings.Host ?? "").Trim();
        var useSsl = host.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        var endpoint = host.Replace("https://", "", StringComparison.OrdinalIgnoreCase)
            .Replace("http://", "", StringComparison.OrdinalIgnoreCase).TrimEnd('/');

        _minioClient = new MinioClient()
            .WithEndpoint(endpoint)
            .WithCredentials(_settings.AccessKey, _settings.SecretKey)
            .WithSSL(useSsl)
            .Build();

        if (!string.IsNullOrWhiteSpace(_settings.PublicHost))
        {
            var publicEndpoint = _settings.PublicHost.Trim().Replace("https://", "", StringComparison.OrdinalIgnoreCase).Replace("http://", "", StringComparison.OrdinalIgnoreCase).TrimEnd('/');
            var publicSsl = _settings.PublicHost.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
            _presignedUrlClient = new MinioClient()
                .WithEndpoint(publicEndpoint)
                .WithCredentials(_settings.AccessKey, _settings.SecretKey)
                .WithSSL(publicSsl)
                .Build();
        }
        else
        {
            _presignedUrlClient = _minioClient;
        }
    }

    private async Task EnsureBucketExistsAsync(CancellationToken cancellationToken = default)
    {
        if (_bucketEnsured) return;
        
        var exists = await _minioClient.BucketExistsAsync(new BucketExistsArgs().WithBucket(_settings.Bucket), cancellationToken);
        if (!exists) await _minioClient.MakeBucketAsync(new MakeBucketArgs().WithBucket(_settings.Bucket), cancellationToken);
        _bucketEnsured = true;
    }
    
    public async Task<string> UploadFileAsync(IFormFile file, string folder)
    {
        await EnsureBucketExistsAsync();

        var objectName = $"{folder}/{Guid.NewGuid()}_{file.FileName}";

        await using var stream = file.OpenReadStream();

        await _minioClient.PutObjectAsync(new PutObjectArgs()
            .WithBucket(_settings.Bucket)
            .WithObject(objectName)
            .WithStreamData(stream)
            .WithObjectSize(file.Length)
            .WithContentType(file.ContentType ?? "application/octet-stream"));

        return objectName;
    }

    public async Task<string> GetPresignedUrlAsync(string objectName)
    {
        var url = await _presignedUrlClient.PresignedGetObjectAsync(new PresignedGetObjectArgs()
            .WithBucket(_settings.Bucket)
            .WithObject(objectName)
            .WithExpiry(60 * 60));

        return url;
    }
}