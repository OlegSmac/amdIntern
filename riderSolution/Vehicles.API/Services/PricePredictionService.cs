using System.Text;
using Newtonsoft.Json;
using Vehicles.API.Contracts.DTOs.PricePrediction;

namespace Vehicles.API.Services;

public sealed class PricePredictionService
{
    private readonly ILogger<PricePredictionService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public PricePredictionService(
        ILogger<PricePredictionService> logger,
        IHttpClientFactory httpClientFactory,
        IConfiguration config)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<PredictResponseDTO> PredictAsync(PredictRequestDTO request, CancellationToken ct = default)
    {
        var client = _httpClientFactory.CreateClient("MlApi");
        var json = JsonConvert.SerializeObject(request);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/predict")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        using var response = await client.SendAsync(httpRequest, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("ML API failed. Status: {Status}. Body: {Body}", response.StatusCode, body);
            response.EnsureSuccessStatusCode();
        }

        var result = JsonConvert.DeserializeObject<PredictResponseDTO>(body);
        return result ?? throw new InvalidOperationException("ML API returned empty/invalid JSON.");
    }
}