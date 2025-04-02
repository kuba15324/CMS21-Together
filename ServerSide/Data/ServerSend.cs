using System.Collections.Generic;
using System.Collections.ObjectModel;
using CMS21Together.ClientSide.Data;
using CMS21Together.ClientSide.Data.Player;
using CMS21Together.Shared;
using CMS21Together.Shared.Data;
using CMS21Together.Shared.Data.Vanilla;
using CMS21Together.Shared.Data.Vanilla.Cars;
using CMS21Together.Shared.Data.Vanilla.GarageTool;
using CMS21Together.Shared.Data.Vanilla.Jobs;
using MelonLoader;

namespace CMS21Together.ServerSide.Data;

public static class ServerSend
{
	public static void PlayerSpawnPacket(int id, PlayerInfo info)
	{
		if (id == 1) return; // don't send if it's host (1 == host)
		ServerData.Instance.SetPlayerInfo(id, info);
		using (var packet = new Packet((int)PacketTypes.spawn))
		{
			packet.Write(SavesManager.ModSaves[SavesManager.currentSaveIndex].money);
			packet.Write(info.playerExp);
			packet.Write(info.playerLevel);
			packet.Write(info.skillPoints);
			packet.Write(info.position);
			packet.Write(info.rotation);
			packet.Write(info.skillsInfo);
			packet.Write(SavesManager.ModSaves[SavesManager.currentSaveIndex].inventoryItemUID[id - 1]);
			packet.Write(SavesManager.ModSaves[SavesManager.currentSaveIndex].missionFinished);
			packet.Write(SavesManager.ModSaves[SavesManager.currentSaveIndex].storyMissionInProgress);

			SendData(id, packet);
		}
	}
	
	public static void PositionPacket(int fromClient, Vector3Serializable position)
	{
		using (var packet = new Packet((int)PacketTypes.position))
		{
			packet.Write(fromClient);
			packet.Write(position);

			SendDataToAll(fromClient, packet);
		}
	}

	public static void RotationPacket(int fromClient, QuaternionSerializable rotation)
	{
		using (var packet = new Packet((int)PacketTypes.rotation))
		{
			packet.Write(fromClient);
			packet.Write(rotation);

			SendDataToAll(fromClient, packet);
		}
	}

	public static void ContentInfoPacket(ReadOnlyDictionary<string, bool> dictionary)
	{
		using (var packet = new Packet((int)PacketTypes.contentInfo))
		{
			packet.Write(dictionary);

			SendDataToAll(packet);
		}
	}
	

	#region Functions

	private static void SendData(int _toClient, Packet _packet, bool reliable = true)
	{
		_packet.WriteLength();
		//MelonLogger.Msg($"SendData[{_toClient}]");
		Server.Instance.clients[_toClient].SendData(_packet, reliable);
	}

	private static void SendDataToAll(Packet _packet, bool reliable = true)
	{
		_packet.WriteLength();
		foreach (var serverClient in Server.Instance.clients) serverClient.Value.SendData(_packet, reliable);
	}

	private static void SendDataToAll(int _exceptClient, Packet _packet, bool reliable = true)
	{
		_packet.WriteLength();
		foreach (var serverClient in Server.Instance.clients)
			if (serverClient.Key != _exceptClient)
				serverClient.Value.SendData(_packet, reliable);
	}

	#endregion

	#region User

	public static void ConnectPacket(int clientId, string message)
	{
		using (var packet = new Packet((int)PacketTypes.connect))
		{
			packet.Write(message);
			packet.Write(clientId);

			SendData(clientId, packet);
		}
	}

	public static void DisconnectPacket(int fromClient, string message)
	{
		using (var packet = new Packet((int)PacketTypes.disconnect))
		{
			packet.Write(message);

			SendData(fromClient, packet);
		}
	}

	public static void UserDataPacket(UserData userData, int id = -1)
	{
		using (var packet = new Packet((int)PacketTypes.userData))
		{
			packet.Write(userData);


			if (id == -1)
				SendDataToAll(packet);
			else
				SendData(id, packet);
		}
	}

	public static void ReadyPacket(int fromClient, bool ready, int id)
	{
		using (var packet = new Packet((int)PacketTypes.readyState))
		{
			packet.Write(id);
			packet.Write(ready);

			SendDataToAll(fromClient, packet);
		}
	}

	public static void StartPacket(Gamemode gamemode/*, List<ModNewCarData> parkCars*/)
	{
		using (var packet = new Packet((int)PacketTypes.start))
		{
			packet.Write(gamemode);
			//packet.Write(parkCars);
			
			SendDataToAll(1, packet);
		}
	}

	#endregion
	
}