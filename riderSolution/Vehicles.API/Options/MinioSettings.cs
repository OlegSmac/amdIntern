namespace Vehicles.API.Options;

public class MinioSettings
{
    public string Host { get; set; } = "";
    /// <summary>
    /// Optional. When set (e.g. 209.250.235.231:9000), presigned URLs use this host so browsers can load images.
    /// Use when API runs in Docker with Host=minio:9000 but clients must use the server's public URL.
    /// </summary>
    public string? PublicHost { get; set; }
    public string AccessKey { get; set; } = "";
    public string SecretKey { get; set; } = "";
    public string Bucket { get; set; } = "";
}
