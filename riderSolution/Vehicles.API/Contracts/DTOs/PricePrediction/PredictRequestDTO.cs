namespace Vehicles.API.Contracts.DTOs.PricePrediction;

using Newtonsoft.Json;

public sealed class PredictRequestDTO
{
    [JsonProperty("brand")]
    public string Brand { get; set; } = "";

    [JsonProperty("model")]
    public string Model { get; set; } = "";

    [JsonProperty("year")]
    public int Year { get; set; }

    [JsonProperty("power_ps")]
    public double PowerPs { get; set; }

    [JsonProperty("transmission_type")]
    public string TransmissionType { get; set; } = "";

    [JsonProperty("fuel_type")]
    public string FuelType { get; set; } = "";

    [JsonProperty("fuel_consumption_l_100km")]
    public string FuelConsumptionL100Km { get; set; } = "";

    [JsonProperty("mileage_in_km")]
    public double MileageInKm { get; set; }

    [JsonProperty("engine_volume")]
    public double EngineVolume { get; set; }
}
