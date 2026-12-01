namespace Infrastructure.Configurations.Options;

public class GoogleAnalytics4Options
{
    public const string SectionName = "GoogleAnalytics4";

    public string PropertyId { get; set; } = string.Empty;

    public string MeasurementId { get; set; } = string.Empty;

    public Dictionary<string, string> ServiceAccount { get; set; } = new();

    public string MeasurementProtocolApiSecret { get; set; } = string.Empty;
}
