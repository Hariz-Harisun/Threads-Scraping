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

    public static string BuildUserRepliesUrl(string username, string? cursor = null, string baseUrl = DefaultBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username cannot be empty.", nameof(username));

        var url = $"{baseUrl.TrimEnd('/')}/users/replies?user={Uri.EscapeDataString(username.Trim())}";
        if (!string.IsNullOrEmpty(cursor))
        {
            url += $"&cursor={Uri.EscapeDataString(cursor)}";
        }
        return url;
    }

    public static async Task FetchAndSaveAsync(
        HttpClient client,
        string username,
        string baseDirectory,
        int additionalPages = 1,
        bool useTxtExtension = false,
        CancellationToken cancellationToken = default)
    {
        await FetchPagedEndpointAsync(client, username, baseDirectory, additionalPages, endpointType: "threads", useTxtExtension, cancellationToken);
    }

    public static async Task FetchUserRepliesAndSaveAsync(
        HttpClient client,
        string username,
        string baseDirectory,
        int additionalPages = 1,
        bool useTxtExtension = false,
        CancellationToken cancellationToken = default)
    {
        await FetchPagedEndpointAsync(client, username, baseDirectory, additionalPages, endpointType: "replies", useTxtExtension, cancellationToken);
    }

    private static async Task FetchPagedEndpointAsync(
        HttpClient client,
        string username,
        string baseDirectory,
        int additionalPages,
        string endpointType,
        bool useTxtExtension,
        CancellationToken cancellationToken)
    {
        var cleanUser = username.Trim().TrimStart('@');
        var userDir = Path.Combine(baseDirectory, cleanUser);
        Directory.CreateDirectory(userDir);

        var ext = useTxtExtension ? ".txt" : ".json";

        // Find existing pages to determine starting page index and last cursor
        int existingCount = 0;
        string? cursor = null;

        while (true)
        {
            var testPageNum = existingCount + 1;
            var testPath = Path.Combine(userDir, $"{endpointType}_page{testPageNum}{ext}");
            if (!File.Exists(testPath))
            {
                break;
            }

            existingCount++;
            try
            {
                var content = await File.ReadAllTextAsync(testPath, cancellationToken);
                using var doc = JsonDocument.Parse(content);
                if (doc.RootElement.TryGetProperty("next_cursor", out var cp) && cp.ValueKind != JsonValueKind.Null)
                {
                    cursor = cp.GetString();
                }
                else
                {
                    cursor = null;
                }
            }
            catch
            {
                // If file is unparseable, stop scanning
                break;
            }
        }

        if (existingCount > 0)
        {
            Console.WriteLine($"Found {existingCount} existing {endpointType} page(s) in {userDir}. Continuing from page {existingCount + 1}...");
        }

        int startPage = existingCount + 1;
        int endPage = existingCount + additionalPages;

        for (int page = startPage; page <= endPage; page++)
        {
            var url = endpointType switch
            {
                "threads" => BuildUserThreadsUrl(username, cursor),
                "replies" => BuildUserRepliesUrl(username, cursor),
                _ => throw new ArgumentException($"Unknown endpoint type: {endpointType}")
            };

            using var response = await client.GetAsync(url, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            response.EnsureSuccessStatusCode();

            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;

            var pageFileName = $"{endpointType}_page{page}{ext}";
            var pagePath = Path.Combine(userDir, pageFileName);

            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(root, options);
            await File.WriteAllTextAsync(pagePath, json + Environment.NewLine, cancellationToken);
            Console.WriteLine($"Saved {endpointType} page {page} to {Path.GetFullPath(pagePath)}");

            bool hasMore = root.TryGetProperty("has_more", out var hasMoreProp) && hasMoreProp.GetBoolean();
            if (!hasMore || !root.TryGetProperty("next_cursor", out var cursorProp) || cursorProp.ValueKind == JsonValueKind.Null)
            {
                Console.WriteLine($"Reached end of {endpointType} stream (no more pages).");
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
