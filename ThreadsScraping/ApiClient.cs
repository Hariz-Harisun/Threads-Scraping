using System.Net.Http.Json;
using System.Text.Json;

namespace ThreadsScraping;

public static class ApiClient
{
    public const string DefaultBaseUrl = "http://localhost:8000";

    public static string BuildUserThreadsUrl(string username, string? cursor = null, string baseUrl = DefaultBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.", nameof(username));

        var url = $"{baseUrl.TrimEnd('/')}/users/threads?user={Uri.EscapeDataString(username.Trim())}";
        if (!string.IsNullOrEmpty(cursor))
        {
            url += $"&cursor={Uri.EscapeDataString(cursor)}";
        }
        return url;
    }

    public static async Task FetchAndSaveAsync(
        HttpClient client,
        string username,
        string outputPath,
        int maxPages = 1,
        CancellationToken cancellationToken = default)
    {
        string? cursor = null;

        for (int page = 1; page <= maxPages; page++)
        {
            var url = BuildUserThreadsUrl(username, cursor);
            using var response = await client.GetAsync(url, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            response.EnsureSuccessStatusCode();

            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;

            string pagePath = outputPath;
            if (maxPages > 1)
            {
                var dir = Path.GetDirectoryName(outputPath) ?? "";
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                var fileNameWithoutExt = Path.GetFileNameWithoutExtension(outputPath);
                if (string.IsNullOrEmpty(fileNameWithoutExt)) fileNameWithoutExt = "threads";
                var ext = Path.GetExtension(outputPath);
                if (string.IsNullOrEmpty(ext)) ext = ".json";
                pagePath = Path.Combine(dir, $"{fileNameWithoutExt}_page{page}{ext}");
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(root, options);
            await File.WriteAllTextAsync(pagePath, json + Environment.NewLine, cancellationToken);
            Console.WriteLine($"Saved page {page} to {Path.GetFullPath(pagePath)}");

            bool hasMore = root.TryGetProperty("has_more", out var hasMoreProp) && hasMoreProp.GetBoolean();
            if (!hasMore || !root.TryGetProperty("next_cursor", out var cursorProp) || cursorProp.ValueKind == JsonValueKind.Null)
            {
                break;
            }

            cursor = cursorProp.GetString();
            if (string.IsNullOrEmpty(cursor))
            {
                break;
            }
        }
    }
}
