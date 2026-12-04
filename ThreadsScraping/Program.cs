using System.Text.Json;
using ThreadsScraping;

var username = args.Length > 0 ? args[0] : "selenagomez";
var outputPath = args.Length > 1 ? args[1] : "threads.json";
int maxPages = args.Length > 2 && int.TryParse(args[2], out var p) ? Math.Max(1, p) : 1;

try
{
    using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
    // Automatically start and ensure local Python API is running
    await ApiManager.EnsureApiRunningAsync(client);

    await ApiClient.FetchAndSaveAsync(client, username, outputPath, maxPages);
    Console.WriteLine($"Finished fetching {maxPages} page(s) for @{username.Trim()}.");
    return 0;
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine($"Invalid input: {ex.Message}");
    return 2;
}
catch (HttpRequestException ex)
{
    Console.Error.WriteLine($"Could not reach the Threads scraper API at {ApiClient.DefaultBaseUrl}. Start it with: python run.py");
    Console.Error.WriteLine(ex.Message);
    return 3;
}
catch (JsonException ex)
{
    Console.Error.WriteLine($"The API returned invalid JSON: {ex.Message}");
    return 4;
}
catch (IOException ex)
{
    Console.Error.WriteLine($"Could not write {outputPath}: {ex.Message}");
    return 5;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}
finally
{
    ApiManager.StopApi();
}

public partial class Program;
