using System.Text.Json;
using ThreadsScraping;

if (args.Length == 0)
{
    PrintUsage();
    return 0;
}

var command = args[0].ToLowerInvariant();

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
    Console.WriteLine("  dotnet run --project ThreadsScraping -- user-threads <username> [outputPath] [maxPages]");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- user-replies <username> [outputPath] [maxPages]");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- all <username> [maxPages]");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- user-threads selenagomez threads.json 3");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- user-replies nasa replies.json 2");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- all selenagomez 3");
}

static async Task<int> RunUserThreadsAsync(string[] args)
{
    var username = args.Length > 0 ? args[0] : "selenagomez";
    var outputPath = args.Length > 1 ? args[1] : "threads.json";
    int maxPages = args.Length > 2 && int.TryParse(args[2], out var p) ? Math.Max(1, p) : 1;

    try
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        await ApiManager.EnsureApiRunningAsync(client);
        await ApiClient.FetchAndSaveAsync(client, username, outputPath, maxPages);
        Console.WriteLine("Finished fetching " + maxPages + " page(s) of threads for @" + username.Trim() + ".");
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
    var outputPath = args.Length > 1 ? args[1] : "user_replies.json";
    int maxPages = args.Length > 2 && int.TryParse(args[2], out var p) ? Math.Max(1, p) : 1;

    try
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        await ApiManager.EnsureApiRunningAsync(client);
        await ApiClient.FetchUserRepliesAndSaveAsync(client, username, outputPath, maxPages);
        Console.WriteLine("Finished fetching " + maxPages + " page(s) of user replies for @" + username.Trim() + ".");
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
    int maxPages = args.Length > 1 && int.TryParse(args[1], out var p) ? Math.Max(1, p) : 1;

    try
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        await ApiManager.EnsureApiRunningAsync(client);

        Console.WriteLine("=== 1/2: Fetching user threads for @" + username + " (up to " + maxPages + " pages) ===");
        await ApiClient.FetchAndSaveAsync(client, username, username + "_threads.json", maxPages);

        Console.WriteLine("\n=== 2/2: Fetching user replies for @" + username + " (up to " + maxPages + " pages) ===");
        await ApiClient.FetchUserRepliesAndSaveAsync(client, username, username + "_replies.json", maxPages);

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
        Console.Error.WriteLine("Invalid input: " + argEx.Message);
    else if (ex is HttpRequestException httpEx)
        Console.Error.WriteLine("HTTP error: " + httpEx.Message);
    else if (ex is JsonException jsonEx)
        Console.Error.WriteLine("JSON error: " + jsonEx.Message);
    else if (ex is IOException ioEx)
        Console.Error.WriteLine("I/O error: " + ioEx.Message);
    else
        Console.Error.WriteLine("Error: " + ex.Message);
}

public partial class Program;
