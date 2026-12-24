using System.Net.Sockets;
using System.Text.Json;

namespace Aetherion.Server;

internal sealed class Settings
{
    public string Environment { get; set; } = "Development";
    public ServerOptions Server { get; set; } = new();
    public DataOptions Data { get; set; } = new();
}
internal sealed class ServerOptions
{
    public string BindAddress { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 17000;
    public bool EnableNetworkListener { get; set; } = false;
}
internal sealed class DataOptions
{
    public string JsonRoot { get; set; } = "";
    public string MySqlHost { get; set; } = "127.0.0.1";
    public int MySqlPort { get; set; } = 3306;
    public bool RequireMySqlConnectivity { get; set; } = false;
}
internal static class Program
{
    private static async Task<int> Main()
    {
        Console.WriteLine("AETHERION-003 | World Runtime");
        string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        Settings settings;
        try
        {
            settings = JsonSerializer.Deserialize<Settings>(await File.ReadAllTextAsync(configPath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidDataException("Empty settings");
        }
        catch (Exception ex) { Console.Error.WriteLine($"Configuration error: {ex.Message}"); return 2; }
        if (settings.Server.EnableNetworkListener)
        {
            Console.Error.WriteLine("Network listener is not implemented. Keep EnableNetworkListener=false.");
            return 2;
        }
        if (string.IsNullOrWhiteSpace(settings.Data.JsonRoot))
        {
            Console.Error.WriteLine("Set Data.JsonRoot in appsettings.json."); return 2;
        }
        string jsonRoot = Path.GetFullPath(settings.Data.JsonRoot, AppContext.BaseDirectory);
        Console.WriteLine($"Environment: {settings.Environment}; JSON root: {jsonRoot}");
        bool mysqlReachable = false;
        try
        {
            using var client = new TcpClient();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            await client.ConnectAsync(settings.Data.MySqlHost, settings.Data.MySqlPort, timeout.Token);
            mysqlReachable = true;
        }
        catch (Exception ex) { Console.WriteLine($"MySQL TCP unavailable: {ex.GetType().Name}"); }
        Console.WriteLine($"MySQL TCP reachable: {mysqlReachable} (authentication not tested)");
        if (settings.Data.RequireMySqlConnectivity && !mysqlReachable) return 3;
        WorldRuntime runtime;
        try { runtime = WorldRuntime.Load(jsonRoot, Console.WriteLine); }
        catch (Exception ex) { Console.Error.WriteLine($"World startup failed: {ex}"); return 4; }
        Console.WriteLine($"World ready in memory: {runtime.Catalog.GetAll().Count} records. No client protocol yet.");
        Console.WriteLine("Press Ctrl+C to stop.");
        using var shutdown = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) => { e.Cancel = true; shutdown.Cancel(); };
        try { await Task.Delay(Timeout.InfiniteTimeSpan, shutdown.Token); }
        catch (OperationCanceledException) { }
        Console.WriteLine("Shutdown complete.");
        return 0;
    }
}
