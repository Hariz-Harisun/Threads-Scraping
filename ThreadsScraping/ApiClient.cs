using System.Net.Http.Json;
using System.Text.Json;

namespace ThreadsScraping;

public static class ApiClient
{
    public const string DefaultBaseUrl = "http://localhost:8000";

    public static string BuildUserThreadsUrl(string username, string baseUrl = DefaultBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.", nameof(username));

        return $"{baseUrl.TrimEnd('/')}/users/threads?user={Uri.EscapeDataString(username.Trim())}";
    }

    public static async Task FetchAndSaveAsync(
        HttpClient client,
        string username,
        string outputPath,
        CancellationToken cancellationToken = default)
    {
        var url = BuildUserThreadsUrl(username);
        using var response = await client.GetAsync(url, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(body);
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(document.RootElement, options);
        await File.WriteAllTextAsync(outputPath, json + Environment.NewLine, cancellationToken);
    }
}
