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

    public static void CombinePages(string username, string baseDirectory, string fileType)
    {
        var cleanUser = username.Trim().TrimStart('@');
        var userDir = Path.Combine(baseDirectory, cleanUser);
        if (!Directory.Exists(userDir))
        {
            Console.WriteLine($"Directory not found: {userDir}");
            return;
        }

        var ext = fileType.TrimStart('.').ToLowerInvariant();
        if (ext != "json" && ext != "txt")
        {
            throw new ArgumentException("File type must be either 'json' or 'txt'");
        }

        // Combine threads_page*.{json|txt} and replies_page*.{json|txt}
        foreach (var prefix in new[] { "threads", "replies" })
        {
            var matchedFiles = Directory.GetFiles(userDir, $"{prefix}_page*.{ext}")
                .OrderBy(f => ExtractPageNumber(f, prefix))
                .ToList();

            if (matchedFiles.Count == 0)
            {
                continue;
            }

            var combinedThreads = new List<JsonElement>();
            JsonElement? userObj = null;
            int totalThreadCount = 0;
            string? lastCursor = null;
            bool finalHasMore = false;

            foreach (var filePath in matchedFiles)
            {
                try
                {
                    var content = File.ReadAllText(filePath);
                    using var doc = JsonDocument.Parse(content);
                    var root = doc.RootElement;

                    if (userObj == null && root.TryGetProperty("user", out var u))
                    {
                        userObj = u.Clone();
                    }

                    if (root.TryGetProperty("thread_count", out var tc) && tc.ValueKind == JsonValueKind.Number)
                    {
                        totalThreadCount += tc.GetInt32();
                    }

                    if (root.TryGetProperty("threads", out var thArr) && thArr.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var th in thArr.EnumerateArray())
                        {
                            combinedThreads.Add(th.Clone());
                        }
                    }

                    if (root.TryGetProperty("next_cursor", out var nc))
                    {
                        if (nc.ValueKind != JsonValueKind.Null)
                            lastCursor = nc.GetString();
                        else
                            lastCursor = null;
                    }

                    if (root.TryGetProperty("has_more", out var hm))
                    {
                        finalHasMore = hm.GetBoolean();
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Warning: Error reading {filePath}: {ex.Message}");
                }
            }

            // Build combined structure
            var combinedObj = new Dictionary<string, object?>
            {
                { "user", userObj },
                { "thread_count", totalThreadCount },
                { "threads", combinedThreads },
                { "next_cursor", lastCursor },
                { "has_more", finalHasMore }
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            var combinedJson = JsonSerializer.Serialize(combinedObj, options);

            var combinedFileName = $"{prefix}_combined.{ext}";
            var combinedPath = Path.Combine(userDir, combinedFileName);
            File.WriteAllText(combinedPath, combinedJson + Environment.NewLine);
            Console.WriteLine($"Successfully combined {matchedFiles.Count} {prefix} pages into {Path.GetFullPath(combinedPath)}");
        }
    }

    private static int ExtractPageNumber(string filePath, string prefix)
    {
        try
        {
            var fileName = Path.GetFileNameWithoutExtension(filePath); // e.g. threads_page1
            var numPart = fileName.Replace($"{prefix}_page", "");
            if (int.TryParse(numPart, out var num))
            {
                return num;
            }
        }
        catch
        {
        }
        return 0;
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
