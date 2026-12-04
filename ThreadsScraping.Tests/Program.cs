using System.Net;
using System.Net.Http;
using ThreadsScraping;

var tests = new (string Name, Action Test)[]
{
    ("Builds the API URL with escaped username", BuildsApiUrlWithEscapedUsername),
    ("Rejects invalid usernames", RejectsInvalidUsernames),
    ("Writes indented JSON to user directory", WritesIndentedJson)
};

var failures = new List<string>();
foreach (var test in tests)
{
    try
    {
        test.Test();
        Console.WriteLine($"PASS {test.Name}");
    }
    catch (Exception ex)
    {
        failures.Add($"FAIL {test.Name}: {ex.Message}");
        Console.WriteLine(failures[^1]);
    }
}

return failures.Count == 0 ? 0 : 1;

static void BuildsApiUrlWithEscapedUsername()
{
    var url = ApiClient.BuildUserThreadsUrl("name with spaces");
    Assert(url == "http://localhost:8000/users/threads?user=name%20with%20spaces", url);
}

static void RejectsInvalidUsernames()
{
    AssertThrows<ArgumentException>(() => ApiClient.BuildUserThreadsUrl(""));
    AssertThrows<ArgumentException>(() => ApiClient.BuildUserThreadsUrl("  "));
}

static void WritesIndentedJson()
{
    using var client = new HttpClient(new StubHandler("{\"threads\":[]}"));
    var tempDir = Path.Combine(Path.GetTempPath(), $"threads-test-{Guid.NewGuid():N}");
    Directory.CreateDirectory(tempDir);

    ApiClient.FetchAndSaveAsync(client, "selena", tempDir).GetAwaiter().GetResult();

    var expectedFile = Path.Combine(tempDir, "selena", "threads_page1.json");
    Assert(File.Exists(expectedFile), $"File not found at {expectedFile}");

    var content = File.ReadAllText(expectedFile);
    Assert(content.Contains(Environment.NewLine), "JSON was not indented");
    Assert(content.Contains("\"threads\""), content);
    
    Directory.Delete(tempDir, true);
}

static void Assert(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

static void AssertThrows<T>(Action action) where T : Exception
{
    try
    {
        action();
        throw new InvalidOperationException($"Expected {typeof(T).Name}");
    }
    catch (T)
    {
    }
}

sealed class StubHandler(string response) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(response)
        });
}
