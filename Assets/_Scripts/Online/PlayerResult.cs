using System;
using Unity.Collections;
using Unity.Netcode;

/// <summary>How one player did in an online match. Plain data, so it can be sent and survives scene loads.</summary>
public struct PlayerResult : INetworkSerializeByMemcpy, IEquatable<PlayerResult>
{
    public ulong clientId;
    public FixedString32Bytes name;
    public float score;
    public int kills, deaths;

    public bool Equals(PlayerResult other) =>
        clientId == other.clientId && name.Equals(other.name) && score.Equals(other.score) && kills == other.kills && deaths == other.deaths;
}
