using System.Text.Json;
using ThreadsScraping;

if (args.Length == 0)
{
    PrintUsage();
    return 0;
}

var command = args[0].ToLowerInvariant();

if (command != "user-threads" && command != "user-replies" && command != "post-replies" && command != "all" && command != "--help" && command != "-h")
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
else if (command == "post-replies")
{
    return await RunPostRepliesAsync(args.Skip(1).ToArray());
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
    Console.WriteLine("  dotnet run --project ThreadsScraping -- post-replies <postId> [outputPath]");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- all <username> <postId> [maxPages]");
    Console.WriteLine();
    Console.WriteLine("Examples:");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- user-threads selenagomez threads.json 3");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- user-replies nasa replies.json 2");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- post-replies DHcqKN_ufwv post_replies.json");
    Console.WriteLine("  dotnet run --project ThreadsScraping -- all selenagomez DHcqKN_ufwv 2");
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

static async Task<int> RunPostRepliesAsync(string[] args)
{
    var postId = args.Length > 0 ? args[0] : "DHcqKN_ufwv";
    var outputPath = args.Length > 1 ? args[1] : "post_replies.json";

    try
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        await ApiManager.EnsureApiRunningAsync(client);
        await ApiClient.FetchPostRepliesAndSaveAsync(client, postId, outputPath);
        Console.WriteLine("Finished fetching post replies for " + postId + ".");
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
    var postId = args.Length > 1 ? args[1] : "DHcqKN_ufwv";
    int maxPages = args.Length > 2 && int.TryParse(args[2], out var p) ? Math.Max(1, p) : 1;

    try
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
        await ApiManager.EnsureApiRunningAsync(client);

        Console.WriteLine("=== 1/3: Fetching user threads for @" + username + " (up to " + maxPages + " pages) ===");
        await ApiClient.FetchAndSaveAsync(client, username, username + "_threads.json", maxPages);

        Console.WriteLine("\n=== 2/3: Fetching user replies for @" + username + " (up to " + maxPages + " pages) ===");
        await ApiClient.FetchUserRepliesAndSaveAsync(client, username, username + "_replies.json", maxPages);

        Console.WriteLine("\n=== 3/3: Fetching post replies for post " + postId + " ===");
        await ApiClient.FetchPostRepliesAndSaveAsync(client, postId, postId + "_post_replies.json");

        Console.WriteLine("\nAll 3 data types successfully fetched and saved!");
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
