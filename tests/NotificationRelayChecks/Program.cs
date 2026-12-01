using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.SignalR.Client;

// Runs the actual server in a separate process with a disposable identity key. No database is needed.
string repository = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
string serverPath = Path.Combine(repository, "ConstructionApp/bin/Debug/net10.0/ConstructionAppServer.dll");
string secret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
var listener = new TcpListener(IPAddress.Loopback, 0);
listener.Start();
int port = ((IPEndPoint)listener.LocalEndpoint).Port;
listener.Stop();
string rootUrl = "http://127.0.0.1:" + port;
var start = new ProcessStartInfo("dotnet")
{
    WorkingDirectory = Path.Combine(repository, "ConstructionApp"),
    UseShellExecute = false, CreateNoWindow = true,
    RedirectStandardOutput = true, RedirectStandardError = true
};
start.ArgumentList.Add(serverPath);
start.ArgumentList.Add("--urls");
start.ArgumentList.Add(rootUrl);
start.Environment["Notifications__SigningKey"] = secret;
start.Environment["ASPNETCORE_ENVIRONMENT"] = "Production";
using var server = Process.Start(start) ?? throw new Exception("Could not start server.");
var logs = new StringBuilder();
server.OutputDataReceived += (_, e) => { lock (logs) { if (logs.Length < 12000) logs.AppendLine(e.Data); } };
server.ErrorDataReceived += (_, e) => { lock (logs) { if (logs.Length < 12000) logs.AppendLine(e.Data); } };
server.BeginOutputReadLine();
server.BeginErrorReadLine();

string Token(int userId, string? signingKey = null, int expirySeconds = 300)
{
    string payload = userId + "." + DateTimeOffset.UtcNow.AddSeconds(expirySeconds).ToUnixTimeSeconds();
    return payload + "." + Convert.ToBase64String(HMACSHA256.HashData(
        Encoding.UTF8.GetBytes(signingKey ?? secret), Encoding.UTF8.GetBytes(payload)));
}

HubConnection Client(int userId, string? key = null, int expirySeconds = 300)
{
    return new HubConnectionBuilder().WithUrl(rootUrl + "/notificationHub",
        options => options.AccessTokenProvider = () => Task.FromResult<string?>(Token(userId, key, expirySeconds)))
        .Build();
}

void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
    Console.WriteLine("PASS " + message);
}

try
{
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(1) };
    bool ready = false;
    for (int attempt = 0; attempt < 40; attempt++)
    {
        try { using var response = await http.GetAsync(rootUrl); ready = true; break; }
        catch (HttpRequestException) { await Task.Delay(100); }
        catch (TaskCanceledException) { await Task.Delay(100); }
    }
    if (!ready) throw new Exception("Server did not start: " + logs);
    foreach (string route in new[] { "api/auth/login", "api/sites", "api/workers", "api/progressupdates" })
    {
        using var response = await http.PostAsync(rootUrl + "/" + route, null);
        Check(response.StatusCode == HttpStatusCode.NotFound, "REST endpoint removed: " + route);
    }

    await using var sender = Client(101);
    await using var recipient = Client(202);
    await using var secondSession = Client(202);
    await using var bystander = Client(303);
    var received = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
    var receivedSecond = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
    int unrelatedMessages = 0;
    recipient.On<int>("ReceiveNotification", id => received.TrySetResult(id));
    secondSession.On<int>("ReceiveNotification", id => receivedSecond.TrySetResult(id));
    bystander.On<int>("ReceiveNotification", _ => Interlocked.Increment(ref unrelatedMessages));
    await Task.WhenAll(sender.StartAsync(), recipient.StartAsync(), secondSession.StartAsync(), bystander.StartAsync());
    await sender.InvokeAsync("SendNotification", 77, 202);
    Check(await received.Task.WaitAsync(TimeSpan.FromSeconds(5)) == 77, "notification reaches its recipient");
    Check(await receivedSecond.Task.WaitAsync(TimeSpan.FromSeconds(5)) == 77, "all recipient sessions receive notification");
    await Task.Delay(200);
    Check(unrelatedMessages == 0, "other user does not receive notification");

    await recipient.StopAsync();
    await recipient.StartAsync();
    var reconnected = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
    recipient.On<int>("ReceiveNotification", id => reconnected.TrySetResult(id));
    await sender.InvokeAsync("SendNotification", 78, 202);
    Check(await reconnected.Task.WaitAsync(TimeSpan.FromSeconds(5)) == 78, "recipient identity survives reconnect");

    foreach (var invalid in new[] { Client(202, "wrong-signing-key"), Client(202, expirySeconds: -30), Client(0) })
    {
        await using (invalid)
        {
            bool rejected = false;
            try
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await invalid.StartAsync(timeout.Token);
                await invalid.InvokeAsync("SendNotification", 79, 202, timeout.Token);
            }
            catch { rejected = true; }
            Check(rejected, "forged, expired, or invalid user identity rejected");
        }
    }
}
finally
{
    if (!server.HasExited) server.Kill(entireProcessTree: true);
    await server.WaitForExitAsync();
}
