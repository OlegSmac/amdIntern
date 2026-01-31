namespace Vehicles.API.Contracts.DTOs.PricePrediction;

using Newtonsoft.Json;

public sealed class PredictResponseDTO
{
    [JsonProperty("predicted_price_eur")]
    public double PredictedPriceEur { get; set; }
}
