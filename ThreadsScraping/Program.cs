using System.Text.Json;
using ThreadsScraping;

if (args.Length == 0)
{
    PrintUsage();
    return 0;
}

var command = args[0].ToLowerInvariant();

if (command == "combine")
{
    // dotnet run --project ThreadsScraping -- combine <username> <threads|replies> <startPage> <endPage> [resultDir] [json|txt]
    var username = args.Length > 1 ? args[1] : "selenagomez";
    var dataType = args.Length > 2 ? args[2] : "threads";
    int startPage = args.Length > 3 && int.TryParse(args[3], out var sp) ? sp : 1;
    int endPage = args.Length > 4 && int.TryParse(args[4], out var ep) ? ep : 10;
    var resultDir = args.Length > 5 ? args[5] : "results";
    var fileType = args.Length > 6 ? args[6] : "txt";

    try
    {
        ApiClient.CombineRange(username, resultDir, dataType, startPage, endPage, fileType);
        return 0;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error combining range: {ex.Message}");
        return 1;
    }
}

if (command != "user-threads" && command != "user-replies" && command != "all" && command != "--help" && command != "-h")
{
    return await RunUserThreadsAsync(args);
}

if (command == "--help" || command == "-h")
{
    PrintUsage();
    return 0;
}

if (command == "user-threads")
{
    return await RunUserThreadsAsync(args.Skip(1).ToArray());
}
else if (command == "user-replies")
{
    return await RunUserRepliesAsync(args.Skip(1).ToArray());
}
else if (command == "all")
{
    return await RunAllAsync(args.Skip(1).ToArray());
}
else
{
    Console.Error.WriteLine("Unknown command: " + command);
    PrintUsage();
    return 2;
}

static void PrintUsage()
{
    Console.WriteLine("Threads Scraping CLI (.NET)");
    Console.WriteLine();
    Console.WriteLine("Commands:");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- user-threads <username> [resultDir] [additionalPages] [txt]");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- user-replies <username> [resultDir] [additionalPages] [txt]");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- all <username> [resultDir] [additionalPages] [txt]");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- combine <username> <threads|replies> <startPage> <endPage> [resultDir] [json|txt]");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- combine aznahabas threads 1 10 results txt");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- combine aznahabas replies 11 20 results json");
}

static async Task<int> RunUserThreadsAsync(string[] args)
{
    var username = args.Length > 0 ? args[0] : "selenagomez";
    var resultDir = args.Length > 1 ? args[1] : "results";
    int maxPages = args.Length > 2 && int.TryParse(args[2], out var p) ? Math.Max(1, p) : 1;
    bool useTxt = args.Length > 3 && (args[3].Equals("txt", StringComparison.OrdinalIgnoreCase) || args[3].Equals("--txt", StringComparison.OrdinalIgnoreCase));

    try
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        await ApiManager.EnsureApiRunningAsync(client);
        await ApiClient.FetchAndSaveAsync(client, username, resultDir, maxPages, useTxt);
        Console.WriteLine($"Finished fetching threads for @{username.Trim()}.");
        return 0;
    }
    catch (Exception ex)
    {
        PrintError(ex);
        return 1;
    }
    finally
    {
        ApiManager.StopApi();
    }
}

static async Task<int> RunUserRepliesAsync(string[] args)
{
    var username = args.Length > 0 ? args[0] : "nasa";
    var resultDir = args.Length > 1 ? args[1] : "results";
    int maxPages = args.Length > 2 && int.TryParse(args[2], out var p) ? Math.Max(1, p) : 1;
    bool useTxt = args.Length > 3 && (args[3].Equals("txt", StringComparison.OrdinalIgnoreCase) || args[3].Equals("--txt", StringComparison.OrdinalIgnoreCase));

    try
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        await ApiManager.EnsureApiRunningAsync(client);
        await ApiClient.FetchUserRepliesAndSaveAsync(client, username, resultDir, maxPages, useTxt);
        Console.WriteLine($"Finished fetching user replies for @{username.Trim()}.");
        return 0;
    }
    catch (Exception ex)
    {
        PrintError(ex);
        return 1;
    }
    finally
    {
        ApiManager.StopApi();
    }
}

static async Task<int> RunAllAsync(string[] args)
{
    var username = args.Length > 0 ? args[0] : "selenagomez";
    var resultDir = args.Length > 1 ? args[1] : "results";
    int maxPages = args.Length > 2 && int.TryParse(args[2], out var p) ? Math.Max(1, p) : 1;
    bool useTxt = args.Length > 3 && (args[3].Equals("txt", StringComparison.OrdinalIgnoreCase) || args[3].Equals("--txt", StringComparison.OrdinalIgnoreCase));

    try
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        await ApiManager.EnsureApiRunningAsync(client);

        Console.WriteLine($"=== 1/2: Fetching user threads for @{username} ===");
        await ApiClient.FetchAndSaveAsync(client, username, resultDir, maxPages, useTxt);

        Console.WriteLine($"\n=== 2/2: Fetching user replies for @{username} ===");
        await ApiClient.FetchUserRepliesAndSaveAsync(client, username, resultDir, maxPages, useTxt);

        Console.WriteLine("\nAll user data successfully fetched and saved!");
        return 0;
    }
    catch (Exception ex)
    {
        PrintError(ex);
        return 1;
    }
    finally
    {
        ApiManager.StopApi();
    }
}

static void PrintError(Exception ex)
{
    if (ex is ArgumentException argEx)
        Console.Error.WriteLine($"Invalid input: {argEx.Message}");
    else if (ex is HttpRequestException httpEx)
        Console.Error.WriteLine($"HTTP error: {httpEx.Message}");
    else if (ex is JsonException jsonEx)
        Console.Error.WriteLine($"JSON error: {jsonEx.Message}");
    else if (ex is IOException ioEx)
        Console.Error.WriteLine($"I/O error: {ioEx.Message}");
    else
        Console.Error.WriteLine($"Error: {ex.Message}");
}

public partial class Program;
