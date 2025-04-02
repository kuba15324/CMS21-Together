using System.Collections.Generic;
using System.Collections.ObjectModel;
using CMS21Together.ClientSide.Data.CustomUI;
using CMS21Together.ClientSide.Data.Player;
using CMS21Together.Shared;
using CMS21Together.Shared.Data;

using MelonLoader;

namespace CMS21Together.ClientSide.Data.Handle;

public static class ClientHandle
{
	public static void ConnectPacket(Packet packet)
	{
		var message = packet.Read<string>();
		var newID = packet.ReadInt();

		MelonLogger.Msg($"[ClientHandle->ConnectPacket] {message}");
		ClientData.UserData.playerID = newID;

		if (Client.Instance.networkType == NetworkType.TCP)
			Client.Instance.udp.Connect();

		ClientSend.ConnectValidationPacket();
	}

	public static void DisconnectPacket(Packet packet)
	{
		var message = packet.Read<string>();

		MelonLogger.Msg($"[ClientHandle->DisconnectPacket] You've been disconnected from server: {message}");
		Client.Instance.Disconnect(true);
	}

	public static void UserDataPacket(Packet packet)
	{
		var data = packet.Read<UserData>();

		ClientData.Instance.connectedClients[data.playerID] = data;
		UI_Lobby.AddPlayerToLobby(data.username, data.playerID);
		//MelonLogger.Msg("[ClientHandle->UserDataPacket] Receive userData from server.");
	}

	public static void ContentsInfoPacket(Packet _packet)
	{
		var infos = _packet.Read<ReadOnlyDictionary<string, bool>>();
		ApiCalls.API_M2(infos);
	}

	public static void ReadyPacket(Packet packet)
	{
		var id = packet.ReadInt();
		var ready = packet.Read<bool>();

		ClientData.Instance.connectedClients[id].isReady = ready;
		UI_Lobby.ChangeReadyState(id, ready);
	}

	public static void StartPacket(Packet packet)
	{
		var gamemode = packet.Read<Gamemode>();
		//var parkCars = packet.Read<List<ModNewCarData>>();

		var data = new ModSaveData();
		data.selectedGamemode = gamemode;

		SavesManager.LoadSave(data/*, parkCars*/,true);
	}
	
	public static void SpawnPacket(Packet packet)
	{
		int playerMoney = packet.ReadInt();
		int playerExp = packet.ReadInt();
		int playerLevel = packet.ReadInt();
		int skillPoints = packet.ReadInt();
		Vector3Serializable position = packet.Read<Vector3Serializable>();
		QuaternionSerializable rotation = packet.Read<QuaternionSerializable>();
		Dictionary<string, List<bool>> skills = packet.Read<Dictionary<string, List<bool>>>();
		long startItemUID = packet.Read<long>();
		int missionFinished = packet.ReadInt();
		bool missionInProgress = packet.Read<bool>();
		
		MelonCoroutines.Start(ClientData.Instance.SpawnPlayer(playerMoney, playerExp, playerLevel, position.toVector3(),
			rotation.toQuaternion(), skillPoints, skills, startItemUID, missionFinished, missionInProgress));
	}

	public static void PositionPacket(Packet packet)
	{
		var id = packet.ReadInt();
		var position = packet.Read<Vector3Serializable>();
		Movement.UpdatePosition(id, position);
		packet.Dispose();
	}

	public static void RotationPacket(Packet packet)
	{
		var id = packet.ReadInt();
		var rotation = packet.Read<QuaternionSerializable>();
		Rotation.UpdateRotation(id, rotation);
		packet.Dispose();
	}
}