using System.Net;
using System.Net.Sockets;

namespace Aetherion.Server.Gateway;

/// <summary>Local TCP transport only. No MIR4 protocol or authentication.</summary>
public sealed class TcpGateway : IAsyncDisposable
{
    private readonly IPAddress _address;
    private readonly int _port;
    private readonly Action<string> _log;
    private readonly object _sync = new();
    private TcpListener? _listener;
    private CancellationTokenSource? _stop;
    private Task? _acceptLoop;
    private readonly HashSet<Task> _clients = new();
    private readonly HashSet<TcpClient> _sockets = new();
    private bool _disposed;

    public TcpGateway(string bindAddress, int port, Action<string>? log = null)
    {
        if (!IPAddress.TryParse(bindAddress, out var address) || !IPAddress.IsLoopback(address))
            throw new ArgumentException("Gateway V1 accepts loopback IP addresses only.", nameof(bindAddress));
        if (port < 0 || port > 65535)
            throw new ArgumentOutOfRangeException(nameof(port));
        _address = address;
        _port = port;
        _log = log ?? (_ => { });
    }

    public int BoundPort { get; private set; }
    public bool IsRunning { get { lock (_sync) return _listener is not null; } }

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_sync)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_listener is not null) throw new InvalidOperationException("Gateway already running.");
            var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var listener = new TcpListener(_address, _port);
            try { listener.Start(); }
            catch { stop.Dispose(); throw; }
            _stop = stop;
            _listener = listener;
            BoundPort = ((IPEndPoint)listener.LocalEndpoint).Port;
            _acceptLoop = AcceptLoopAsync(listener, stop.Token);
        }
        _log($"Gateway listening on {_address}:{BoundPort} (local transport only).");
        return Task.CompletedTask;
    }

    private async Task AcceptLoopAsync(TcpListener listener, CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient client = await listener.AcceptTcpClientAsync(token);
                lock (_sync)
                {
                    if (token.IsCancellationRequested) { client.Dispose(); break; }
                    _sockets.Add(client);
                    var task = HandleClientAsync(client, token);
                    _clients.Add(task);
                    _ = task.ContinueWith(t => { lock (_sync) _clients.Remove(t); }, TaskScheduler.Default);
                }
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (ObjectDisposedException) when (token.IsCancellationRequested) { }
        catch (SocketException) when (token.IsCancellationRequested) { }
        catch (Exception ex) { _log($"Gateway accept error: {ex.GetType().Name}: {ex.Message}"); }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken token)
    {
        string remote = client.Client.RemoteEndPoint?.ToString() ?? "unknown";
        _log($"Gateway connected: {remote}");
        try
        {
            // Read and discard bytes: this version does not interpret client traffic.
            using var stream = client.GetStream();
            byte[] buffer = new byte[4096];
            while (await stream.ReadAsync(buffer, token) != 0) { }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (IOException) { }
        catch (ObjectDisposedException) { }
        finally
        {
            lock (_sync) _sockets.Remove(client);
            client.Dispose();
            _log($"Gateway disconnected: {remote}");
        }
    }

    public async Task StopAsync()
    {
        Task? loop;
        Task[] clients;
        CancellationTokenSource? stop;
        lock (_sync)
        {
            if (_listener is null) return;
            _listener.Stop();
            _listener = null;
            stop = _stop;
            _stop = null;
            stop?.Cancel();
            foreach (var socket in _sockets) socket.Dispose();
            loop = _acceptLoop;
            _acceptLoop = null;
            clients = _clients.ToArray();
            BoundPort = 0;
        }
        try { if (loop is not null) await loop; await Task.WhenAll(clients); }
        finally { stop?.Dispose(); }
        _log("Gateway stopped.");
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync();
        lock (_sync) _disposed = true;
    }
}
