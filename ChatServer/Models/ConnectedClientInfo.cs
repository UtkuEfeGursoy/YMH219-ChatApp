using System;

namespace ChatServer.Models;

/// <summary>
/// Sunucuya bağlı tek bir istemcinin temel bilgilerini tutar.
/// </summary>
public class ConnectedClientInfo
{
    public string Username { get; set; } = string.Empty;
    public string EndPoint { get; set; } = string.Empty;
    public DateTime ConnectedAt { get; set; } = DateTime.Now;

    public override string ToString() => $"{Username} ({EndPoint}) — {ConnectedAt:HH:mm:ss}";
}
