using System;
using System.Collections.Generic;
using System.Text.Json;

namespace ChatCommon.Models;

public enum MessageType
{
    Join,
    Leave,
    Broadcast,
    Private,
    System,
    UserList
}

/// <summary>
/// İstemci ve sunucu arasında satır bazlı JSON protokolü ile taşınan mesaj modeli.
/// </summary>
public class ChatMessage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public MessageType Type { get; set; }
    public string Sender { get; set; } = string.Empty;
    public string Recipient { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public List<string> Users { get; set; } = new();

    public string Serialize() => JsonSerializer.Serialize(this, JsonOptions);

    public static ChatMessage? Deserialize(string jsonLine)
    {
        if (string.IsNullOrWhiteSpace(jsonLine))
        {
            return null;
        }

        return JsonSerializer.Deserialize<ChatMessage>(jsonLine, JsonOptions);
    }

    public string ToFormattedLine()
    {
        string time = Timestamp.ToString("HH:mm:ss");
        return Type switch
        {
            MessageType.Private => $"[{time}] [Özel: {Sender} -> {Recipient}] {Content}",
            MessageType.System or MessageType.Join or MessageType.Leave => $"[{time}] [Sistem] {Content}",
            _ => $"[{time}] {Sender}: {Content}"
        };
    }
}
