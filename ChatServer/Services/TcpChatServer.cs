using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ChatCommon.Models;
using ChatServer.Models;

namespace ChatServer.Services;

/// <summary>
/// TcpListener kullanarak asenkron çoklu istemci sohbet sunucusunu yöneten sınıf.
/// </summary>
public class TcpChatServer : IDisposable
{
    private sealed class ClientSession
    {
        public required TcpClient TcpClient { get; init; }
        public required StreamWriter Writer { get; init; }
        public required ConnectedClientInfo Info { get; init; }
        public SemaphoreSlim WriteLock { get; } = new(1, 1);
    }

    private readonly ConcurrentDictionary<string, ClientSession> _clients = new(StringComparer.OrdinalIgnoreCase);
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;

    public bool IsRunning { get; private set; }
    public int Port { get; private set; }

    public event Action<string>? LogReceived;
    public event Action<IReadOnlyList<ConnectedClientInfo>>? ClientsChanged;
    public event Action<bool>? ServerStateChanged;

    public void Start(int port)
    {
        if (IsRunning)
        {
            return;
        }

        if (port is < 1024 or > 65535)
        {
            throw new ArgumentOutOfRangeException(nameof(port), "Port numarası 1024 ile 65535 arasında olmalıdır.");
        }

        Port = port;
        _cts = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        IsRunning = true;

        ServerStateChanged?.Invoke(true);
        Log($"Sunucu {port} portunda başlatıldı.");
        _ = AcceptLoopAsync(_cts.Token);
    }

    public async Task BroadcastSystemAnnouncementAsync(string text)
    {
        if (!IsRunning || string.IsNullOrWhiteSpace(text)) return;

        ChatMessage notice = new()
        {
            Type = MessageType.System,
            Sender = "Sunucu Duyurusu",
            Content = text.Trim(),
            Timestamp = DateTime.Now
        };

        Log(notice.ToFormattedLine());
        await BroadcastAsync(notice, _cts?.Token ?? CancellationToken.None);
    }

    public void Stop()
    {
        if (!IsRunning)
        {
            return;
        }

        IsRunning = false;
        _cts?.Cancel();

        try
        {
            _listener?.Stop();
        }
        catch
        {
            // Durdurma sırasında soket kapanış hatalarını yoksay
        }

        foreach (var kvp in _clients)
        {
            if (_clients.TryRemove(kvp.Key, out ClientSession? session))
            {
                try { session.TcpClient.Close(); } catch { }
            }
        }

        NotifyClientsChanged();
        ServerStateChanged?.Invoke(false);
        Log("Sunucu durduruldu.");
    }

    private async Task AcceptLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested && _listener is not null)
        {
            try
            {
                TcpClient client = await _listener.AcceptTcpClientAsync(token);
                _ = Task.Run(() => HandleClientAsync(client, token), token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                {
                    Log($"İstemci kabul hatası: {ex.Message}");
                }
            }
        }
    }

    private async Task HandleClientAsync(TcpClient tcpClient, CancellationToken token)
    {
        string remoteEndPoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Bilinmeyen";
        string? registeredUsername = null;

        try
        {
            using NetworkStream stream = tcpClient.GetStream();
            using StreamReader reader = new(stream, Encoding.UTF8, leaveOpen: true);
            using StreamWriter writer = new(stream, new UTF8Encoding(false), leaveOpen: true) { AutoFlush = true };

            string? joinLine = await reader.ReadLineAsync(token);
            ChatMessage? joinMessage = joinLine is not null ? ChatMessage.Deserialize(joinLine) : null;
            if (joinMessage is null || string.IsNullOrWhiteSpace(joinMessage.Sender))
            {
                tcpClient.Close();
                return;
            }

            string candidateName = joinMessage.Sender.Trim();
            if (_clients.ContainsKey(candidateName))
            {
                candidateName = $"{candidateName}_{Random.Shared.Next(100, 999)}";
            }

            registeredUsername = candidateName;
            ClientSession session = new()
            {
                TcpClient = tcpClient,
                Writer = writer,
                Info = new ConnectedClientInfo
                {
                    Username = registeredUsername,
                    EndPoint = remoteEndPoint,
                    ConnectedAt = DateTime.Now
                }
            };

            _clients[registeredUsername] = session;
            NotifyClientsChanged();

            ChatMessage joinNotice = new()
            {
                Type = MessageType.Join,
                Sender = "Sunucu",
                Content = $"{registeredUsername} sohbete katıldı.",
                Timestamp = DateTime.Now
            };
            Log(joinNotice.ToFormattedLine());
            await BroadcastAsync(joinNotice, token);
            await BroadcastUserListAsync(token);

            while (!token.IsCancellationRequested)
            {
                string? line = await reader.ReadLineAsync(token);
                if (line is null)
                {
                    break;
                }

                ChatMessage? msg;
                try
                {
                    msg = ChatMessage.Deserialize(line);
                }
                catch
                {
                    continue;
                }

                if (msg is null)
                {
                    continue;
                }

                msg.Sender = registeredUsername;
                msg.Timestamp = DateTime.Now;

                if (msg.Type == MessageType.Leave)
                {
                    break;
                }

                if (msg.Type == MessageType.Private && !string.IsNullOrWhiteSpace(msg.Recipient))
                {
                    Log(msg.ToFormattedLine());
                    await SendPrivateAsync(msg, session, token);
                }
                else
                {
                    msg.Type = MessageType.Broadcast;
                    Log(msg.ToFormattedLine());
                    await BroadcastAsync(msg, token);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Sunucu kapatıldı
        }
        catch (IOException)
        {
            // İstemci bağlantıyı kapattı
        }
        catch (Exception ex)
        {
            Log($"İstemci hatası ({registeredUsername ?? remoteEndPoint}): {ex.Message}");
        }
        finally
        {
            if (registeredUsername is not null && _clients.TryRemove(registeredUsername, out _))
            {
                NotifyClientsChanged();
                ChatMessage leaveNotice = new()
                {
                    Type = MessageType.Leave,
                    Sender = "Sunucu",
                    Content = $"{registeredUsername} sohbetten ayrıldı.",
                    Timestamp = DateTime.Now
                };
                Log(leaveNotice.ToFormattedLine());

                if (!token.IsCancellationRequested)
                {
                    await BroadcastAsync(leaveNotice, CancellationToken.None);
                    await BroadcastUserListAsync(CancellationToken.None);
                }
            }

            try { tcpClient.Close(); } catch { }
        }
    }

    private async Task SendPrivateAsync(ChatMessage msg, ClientSession senderSession, CancellationToken token)
    {
        if (_clients.TryGetValue(msg.Recipient, out ClientSession? targetSession))
        {
            await SendToSessionAsync(targetSession, msg, token);
            if (!string.Equals(targetSession.Info.Username, senderSession.Info.Username, StringComparison.OrdinalIgnoreCase))
            {
                await SendToSessionAsync(senderSession, msg, token);
            }
        }
        else
        {
            ChatMessage errorNotice = new()
            {
                Type = MessageType.System,
                Sender = "Sunucu",
                Content = $"'{msg.Recipient}' kullanıcısı çevrimiçi değil.",
                Timestamp = DateTime.Now
            };
            await SendToSessionAsync(senderSession, errorNotice, token);
        }
    }

    private async Task BroadcastUserListAsync(CancellationToken token)
    {
        ChatMessage userListMsg = new()
        {
            Type = MessageType.UserList,
            Sender = "Sunucu",
            Users = _clients.Values.Select(c => c.Info.Username).OrderBy(n => n).ToList(),
            Timestamp = DateTime.Now
        };
        await BroadcastAsync(userListMsg, token);
    }

    private async Task BroadcastAsync(ChatMessage message, CancellationToken token)
    {
        foreach (ClientSession session in _clients.Values.ToArray())
        {
            await SendToSessionAsync(session, message, token);
        }
    }

    private static async Task SendToSessionAsync(ClientSession session, ChatMessage message, CancellationToken token)
    {
        try
        {
            await session.WriteLock.WaitAsync(token);
            try
            {
                await session.Writer.WriteLineAsync(message.Serialize());
            }
            finally
            {
                session.WriteLock.Release();
            }
        }
        catch
        {
            // Kopan istemci yazma hatası dinleme döngüsünde temizlenir
        }
    }

    private void NotifyClientsChanged()
    {
        List<ConnectedClientInfo> list = _clients.Values
            .Select(c => c.Info)
            .OrderBy(c => c.ConnectedAt)
            .ToList();
        ClientsChanged?.Invoke(list);
    }

    private void Log(string text)
    {
        LogReceived?.Invoke(text);
    }

    public void Dispose()
    {
        Stop();
        _cts?.Dispose();
    }
}
