using System.Net;
using System.Net.Sockets;
using Aetherion.Server.Gateway;
using Xunit;

namespace Aetherion.Server.Tests;

public sealed class TcpGatewayTests
{
    [Fact]
    public async Task AcceptsAndClosesLoopbackConnection()
    {
        var messages = new System.Collections.Concurrent.ConcurrentQueue<string>();
        await using var gateway = new TcpGateway("127.0.0.1", 0, messages.Enqueue);
        await gateway.StartAsync();
        Assert.True(gateway.IsRunning);
        Assert.True(gateway.BoundPort > 0);
        using (var client = new TcpClient())
        {
            await client.ConnectAsync(IPAddress.Loopback, gateway.BoundPort);
            await client.GetStream().WriteAsync(new byte[] { 1, 2, 3 });
        }
        await gateway.StopAsync();
        Assert.False(gateway.IsRunning);
        Assert.Contains(messages, m => m.Contains("connected:"));
        Assert.Contains(messages, m => m.Contains("disconnected:"));
    }

    [Fact]
    public async Task StopsWithActiveClientAndCanRestart()
    {
        await using var gateway = new TcpGateway("127.0.0.1", 0);
        await gateway.StartAsync();
        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, gateway.BoundPort);
        await gateway.StopAsync();
        Assert.False(gateway.IsRunning);
        await gateway.StartAsync();
        Assert.True(gateway.IsRunning);
        await gateway.StopAsync();
    }

    [Fact]
    public async Task RejectsInvalidOptionsAndDoubleStart()
    {
        Assert.Throws<ArgumentException>(() => new TcpGateway("0.0.0.0", 17000));
        Assert.Throws<ArgumentException>(() => new TcpGateway("invalid", 17000));
        Assert.Throws<ArgumentOutOfRangeException>(() => new TcpGateway("127.0.0.1", -1));
        await using var gateway = new TcpGateway("127.0.0.1", 0);
        await gateway.StartAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => gateway.StartAsync());
    }

    [Fact]
    public async Task CancellationStopsAcceptingAfterExplicitStop()
    {
        using var cancellation = new CancellationTokenSource();
        await using var gateway = new TcpGateway("127.0.0.1", 0);
        await gateway.StartAsync(cancellation.Token);
        cancellation.Cancel();
        await gateway.StopAsync();
        Assert.False(gateway.IsRunning);
    }
}
