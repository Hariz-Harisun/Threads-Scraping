using System.Diagnostics;
using System.Net.Http;

namespace ThreadsScraping;

public static class ApiManager
{
    private static Process? _apiProcess;

    public static async Task EnsureApiRunningAsync(HttpClient client, string scraperPath = @"C:\Users\hariz\threads-scraper", int timeoutSeconds = 15)
    {
        // 1. Check if already running
        if (await IsApiHealthyAsync(client))
        {
            return;
        }

        if (!Directory.Exists(scraperPath))
        {
            throw new DirectoryNotFoundException($"Threads scraper directory not found at {scraperPath}. Please clone it first.");
        }

        // Find python interpreter (.venv or system python)
        var pythonExe = Path.Combine(scraperPath, ".venv", "Scripts", "python.exe");
        if (!File.Exists(pythonExe))
        {
            pythonExe = "python";
        }

        Console.WriteLine($"Starting local Threads scraper API from {scraperPath}...");

        var psi = new ProcessStartInfo
        {
            FileName = pythonExe,
            Arguments = "run.py",
            WorkingDirectory = scraperPath,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        _apiProcess = Process.Start(psi);
        if (_apiProcess == null)
        {
            throw new InvalidOperationException("Failed to start the Python API process.");
        }

        // Register exit cleanup
        AppDomain.CurrentDomain.ProcessExit += (s, e) => StopApi();
        Console.CancelKeyPress += (s, e) => { StopApi(); };

        // Wait for health check
        var sw = Stopwatch.StartNew();
        while (sw.Elapsed.TotalSeconds < timeoutSeconds)
        {
            if (_apiProcess.HasExited)
            {
                var err = _apiProcess.StandardError.ReadToEnd();
                throw new InvalidOperationException($"Python API process exited prematurely. {err}");
            }

            if (await IsApiHealthyAsync(client))
            {
                Console.WriteLine("Threads scraper API is ready.");
                return;
            }

            await Task.Delay(1000);
        }

        StopApi();
        throw new TimeoutException("Timed out waiting for the local Threads scraper API to start.");
    }

    private static async Task<bool> IsApiHealthyAsync(HttpClient client)
    {
        try
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            using var response = await client.GetAsync($"{ApiClient.DefaultBaseUrl}/", cts.Token);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static void StopApi()
    {
        try
        {
            if (_apiProcess != null && !_apiProcess.HasExited)
            {
                _apiProcess.Kill(true);
                _apiProcess.Dispose();
                _apiProcess = null;
            }
        }
        catch
        {
        }
    }
}
