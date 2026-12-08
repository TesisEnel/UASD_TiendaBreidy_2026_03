namespace BonaoSells.AppAndroid.Services;

public class ApiSettingsService
{
    private const string BaseUrlKey = "BonaoSells_ApiBaseUrl";
    public const string DefaultEmulatorUrl = "http://10.0.2.2:5011";

    public string BaseUrl
    {
        get => Preferences.Default.Get(BaseUrlKey, DefaultEmulatorUrl);
        set
        {
            var normalized = string.IsNullOrWhiteSpace(value)
                ? DefaultEmulatorUrl
                : value.Trim().TrimEnd('/');

            if (!normalized.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !normalized.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                normalized = $"http://{normalized}";
            }

            Preferences.Default.Set(BaseUrlKey, normalized);
        }
    }

    public Uri BuildUri(string relativeEndpoint)
    {
        var cleanEndpoint = relativeEndpoint.TrimStart('/');
        return new Uri($"{BaseUrl}/{cleanEndpoint}", UriKind.Absolute);
    }
}
