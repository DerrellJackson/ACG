using Fusion;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputBehaviour : Fusion.Behaviour, INetworkRunnerCallbacks
{
    public void OnInput(NetworkRunner runner, NetworkInput input)
    {
        PlayerInput i = new();

        Vector2 move = new(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        i.MoveAmount = move.magnitude;
        
        //i.MoveDirection = Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg;

        i.Inventory = Input.GetButton("Inventory");
        i.Interact = Input.GetButton("Interact");
        i.Jump = Input.GetButton("Jump");
        i.Equip = Input.GetButton("Equipment");

        var localPlayer = runner.LocalPlayer;
        var playerObject = runner.GetPlayerObject(localPlayer);

        if (playerObject != null)
        {
            var navMeshController = playerObject.GetComponent<NavmeshController>();
            if (navMeshController != null)
            {
                if(navMeshController.movementEnabled)
                {
                    i.MoveDirection = Mathf.Atan2(move.x, move.y) * Mathf.Rad2Deg;
                }
            }
        }

        input.Set(i);
    }

    #region INetworkRunnerCallbacks
    public void OnConnectedToServer(NetworkRunner runner) { }
	public void OnConnectFailed(NetworkRunner runner, Fusion.Sockets.NetAddress remoteAddress, Fusion.Sockets.NetConnectFailedReason reason) { }
	public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
	public void OnCustomAuthenticationResponse(NetworkRunner runner, System.Collections.Generic.Dictionary<string, object> data) { }
	public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
	public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
	public void OnPlayerJoined(NetworkRunner runner, PlayerRef player) { }
	public void OnPlayerLeft(NetworkRunner runner, PlayerRef player) { }
	public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, System.ArraySegment<byte> data) { }
	public void OnSceneLoadDone(NetworkRunner runner) { }
	public void OnSceneLoadStart(NetworkRunner runner) { }
	public void OnSessionListUpdated(NetworkRunner runner, System.Collections.Generic.List<SessionInfo> sessionList) { }
	public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
	public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
	public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
	public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
	public void OnDisconnectedFromServer(NetworkRunner runner, Fusion.Sockets.NetDisconnectReason reason) { }
	public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, Fusion.Sockets.ReliableKey key, System.ArraySegment<byte> data) { }
	public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, Fusion.Sockets.ReliableKey key, float progress) { }
	#endregion
}

public struct PlayerInput : INetworkInput
{
    public Angle MoveDirection;
    public float MoveAmount;

    public bool Jump;
    public bool Interact;
    public bool Inventory;
    public bool Equip;

    public float SwimVertical;

    public readonly Vector3 GetMoveVector()
    {
        if (MoveAmount < 0.01f) return Vector3.zero;
        return new Vector3(
            Mathf.Sin((float)MoveDirection * Mathf.Deg2Rad),
            0,
            Mathf.Cos((float)MoveDirection * Mathf.Deg2Rad)
        ) * Mathf.Clamp01(MoveAmount);
    }

    public readonly bool InteractPressed(in PlayerInput prevInput) => Interact && !prevInput.Interact;
    public readonly bool JumpPressed(in PlayerInput prevInput) => Jump && !prevInput.Jump;
    public readonly bool InventoryPressed(in PlayerInput prevInput) => Inventory && !prevInput.Inventory;
    public readonly bool EquipPressed(in PlayerInput prevInput) => Equip && !prevInput.Equip;
    public readonly bool EquipReleased(in PlayerInput prevInput) => !Equip && prevInput.Equip;

}