using Unity.Netcode;
using UnityEngine;

/// <summary>AI aircraft in an online match. The host flies it, the others repeat its shots.</summary>
[RequireComponent(typeof(EnemyAircraft), typeof(NetworkCombatant))]
public class NetworkEnemy : NetworkBehaviour
{
    EnemyAircraft aircraft;

    void Awake() => aircraft = GetComponent<EnemyAircraft>();

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            aircraft.BurstStarted += SendBurst;
            return;
        }
        // Moved by the network
        var body = GetComponent<Rigidbody>();
        body.isKinematic = true;
        body.interpolation = RigidbodyInterpolation.None;
    }

    void SendBurst(int shots) => BurstRpc(shots);

    [Rpc(SendTo.NotServer)]
    void BurstRpc(int shots) => aircraft.StartBurst(shots);
}
