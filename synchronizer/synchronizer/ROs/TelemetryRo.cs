using System.Text.Json.Serialization;

// same names as the engine expects - the client passes this block to it as is
namespace Synchronizer.ROs;
public class TelemetryRo
{
    [JsonPropertyName("SensorLatitude")]
    public double? SensorLatitude { get; set; }
    [JsonPropertyName("SensorLongitude")]
    public double? SensorLongitude { get; set; }
    [JsonPropertyName("SensorAltitudeMeters")]
    public double? SensorAltitudeMeters { get; set; }
    [JsonPropertyName("PlatformHeadingDeg")]
    public double? PlatformHeadingDeg { get; set; }
    [JsonPropertyName("PlatformPitchDeg")]
    public double? PlatformPitchDeg { get; set; }
    [JsonPropertyName("PlatformRollDeg")]
    public double? PlatformRollDeg { get; set; }
    [JsonPropertyName("GimbalAzimuthDeg")]
    public double? GimbalAzimuthDeg { get; set; }
    [JsonPropertyName("GimbalElevationDeg")]
    public double? GimbalElevationDeg { get; set; }
    [JsonPropertyName("FrameCenterLatitude")]
    public double? FrameCenterLatitude { get; set; }
    [JsonPropertyName("FrameCenterLongitude")]
    public double? FrameCenterLongitude { get; set; }
    [JsonPropertyName("FrameCenterElevation")]
    public double? FrameCenterElevation { get; set; }
    [JsonPropertyName("HorizontalFovDeg")]
    public double? HorizontalFovDeg { get; set; }
    [JsonPropertyName("VerticalFovDeg")]
    public double? VerticalFovDeg { get; set; }
}
