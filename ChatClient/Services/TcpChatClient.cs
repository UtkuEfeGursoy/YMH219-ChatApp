using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ChatCommon.Models;

namespace ChatClient.Services;

/// <summary>
/// TcpClient ve StreamReader/StreamWriter ile asenkron sohbet istemcisini yöneten servis sınıfı.
/// </summary>
public class TcpChatClient : IDisposable
{
    private TcpClient? _client;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private CancellationTokenSource? _cts;
    private readonly SemaphoreSlim _sendLock = new(1, 1);

    public bool IsConnected { get; private set; }
    public string Username { get; private set; } = string.Empty;

    public event Action<ChatMessage>? MessageReceived;
    public event Action<IReadOnlyList<string>>? UserListUpdated;
    public event Action<bool, string>? ConnectionStateChanged;
    public event Action<string>? ErrorOccurred;

    public async Task ConnectAsync(string host, int port, string username)
    {
        if (IsConnected)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(host))
        {
            throw new ArgumentException("Sunucu IP veya adresi boş olamaz.", nameof(host));
        }

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Kullanıcı adı boş olamaz.", nameof(username));
        }

        Username = username.Trim();
        _cts = new CancellationTokenSource();
        _client = new TcpClient();

        try
        {
            await _client.ConnectAsync(host.Trim(), port, _cts.Token);
            NetworkStream stream = _client.GetStream();
            _reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
            _writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true) { AutoFlush = true };

            ChatMessage joinMsg = new()
            {
                Type = MessageType.Join,
                Sender = Username,
                Timestamp = DateTime.Now
            };
            await _writer.WriteLineAsync(joinMsg.Serialize());

            IsConnected = true;
            ConnectionStateChanged?.Invoke(true, $"{host}:{port} sunucusuna '{Username}' olarak bağlandı.");
            _ = ReceiveLoopAsync(_cts.Token);
        }
        catch (Exception ex)
        {
            CleanupConnection();
            throw new IOException($"Sunucuya bağlanılamadı: {ex.Message}", ex);
        }
    }

    public async Task SendMessageAsync(string content, string? recipient = null)
    {
        if (!IsConnected || _writer is null)
        {
            throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            return;
        }

        bool isPrivate = !string.IsNullOrWhiteSpace(recipient) &&
                         !string.Equals(recipient, "Herkes (Genel Oda)", StringComparison.OrdinalIgnoreCase);

        ChatMessage msg = new()
        {
            Type = isPrivate ? MessageType.Private : MessageType.Broadcast,
            Sender = Username,
            Recipient = isPrivate ? recipient! : string.Empty,
            Content = content.Trim(),
            Timestamp = DateTime.Now
        };

        await _sendLock.WaitAsync();
        try
        {
            await _writer.WriteLineAsync(msg.Serialize());
        }
        finally
        {
            _sendLock.Release();
        }
    }

    public void Disconnect(string reason = "Bağlantı kullanıcı tarafından kesildi.")
    {
        if (!IsConnected && _client is null)
        {
            return;
        }

        try
        {
            if (IsConnected && _writer is not null)
            {
                ChatMessage leaveMsg = new()
                {
                    Type = MessageType.Leave,
                    Sender = Username,
                    Timestamp = DateTime.Now
                };
                _writer.WriteLine(leaveMsg.Serialize());
            }
        }
        catch
        {
            // Kapanışta yazma hatasını yoksay
        }

        CleanupConnection();
        ConnectionStateChanged?.Invoke(false, reason);
    }

    private async Task ReceiveLoopAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested && _reader is not null)
            {
                string? line = await _reader.ReadLineAsync(token);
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

                if (msg.Type == MessageType.UserList)
                {
                    UserListUpdated?.Invoke(msg.Users);
                }
                else
                {
                    MessageReceived?.Invoke(msg);
                }
            }

            if (!token.IsCancellationRequested)
            {
                CleanupConnection();
                ConnectionStateChanged?.Invoke(false, "Sunucu bağlantısı kapatıldı.");
            }
        }
        catch (OperationCanceledException)
        {
            // Normal çıkış
        }
        catch (Exception ex)
        {
            CleanupConnection();
            ErrorOccurred?.Invoke($"Bağlantı kesildi: {ex.Message}");
            ConnectionStateChanged?.Invoke(false, "Bağlantı hatası nedeniyle kesildi.");
        }
    }

    private void CleanupConnection()
    {
        IsConnected = false;
        try { _cts?.Cancel(); } catch { }
        try { _reader?.Dispose(); } catch { }
        try { _writer?.Dispose(); } catch { }
        try { _client?.Close(); } catch { }
        _reader = null;
        _writer = null;
        _client = null;
    }

    public void Dispose()
    {
        Disconnect("Uygulama kapatıldı.");
        _cts?.Dispose();
        _sendLock.Dispose();
    }
}
