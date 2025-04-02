using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CMS21Together.ClientSide.Data;
using CMS21Together.Shared;
using CMS21Together.Shared.Data;
using MelonLoader;
using UnityEngine;

namespace CMS21Together.ServerSide.Data;

public static class ServerHandle
{
	public static void ConnectValidationPacket(int fromClient, Packet packet)
	{
		var clientIdCheck = packet.ReadInt();
		var username = packet.Read<string>();
		var content = packet.Read<ReadOnlyDictionary<string, bool>>();
		var gameVersion = packet.Read<string>();
		var modVersion = packet.Read<string>();
		string playerID = packet.Read<string>();

		//MelonLogger.Msg($"[ServerHandle->ConnectValidationPacket] Received info : {clientIdCheck},{username},{modVersion}");

		if (modVersion != MainMod.ASSEMBLY_MOD_VERSION)
		{
			ServerSend.DisconnectPacket(fromClient, $"Server mod version is on {MainMod.ASSEMBLY_MOD_VERSION}.");
			return;
		}

		if (gameVersion != ContentManager.Instance.gameVersion)
		{
			ServerSend.DisconnectPacket(fromClient, $"Server is on game version : {ContentManager.Instance.gameVersion}.");
			return;
		}

		var a = ApiCalls.API_M1(content, ContentManager.Instance.ownedContents);
		ServerSend.ContentInfoPacket(new ReadOnlyDictionary<string, bool>(a));

		if (fromClient != clientIdCheck)
		{
			ServerSend.DisconnectPacket(fromClient, "Error on ClientIdCheck.");
			return;
		}

		
		MelonLogger.Msg($"[ServerHandle->ConnectValidationPacket] {username} connected successfully.");
		Server.Instance.clients[fromClient].SendToLobby(username, playerID);
		
		if (SavesManager.ModSaves[SavesManager.currentSaveIndex].playerInfos.Any(s => s.id == playerID))
			ServerSend.PlayerSpawnPacket(clientIdCheck, SavesManager.ModSaves[SavesManager.currentSaveIndex].playerInfos.First(s => s.id == playerID));
		else
		{
			SavesManager.ModSaves[SavesManager.currentSaveIndex].playerInfos.Add(new PlayerInfo(playerID,Vector3.zero, Quaternion.identity, 0,1, 0));
			SavesManager.SaveModSave(SavesManager.currentSaveIndex);
		}
	}

	public static void DisconnectPacket(int fromclient, Packet packet)
	{
		if (ServerData.Instance.connectedClients.ContainsKey(fromclient))
		{
			MelonLogger.Msg($"[ServerHandle->DisconnectPacket] {ServerData.Instance.connectedClients[fromclient].username} as disconnected from server.");
			Server.Instance.clients[fromclient].Disconnect();
		}
		else
			MelonLogger.Msg($"[ServerHandle->DisconnectPacket] a unknown client with id:{fromclient} as disconnected from server.");
	}

	public static void ReadyPacket(int fromClient, Packet packet)
	{
		var id = packet.ReadInt();
		var ready = packet.Read<bool>();

		ServerData.Instance.connectedClients[id].isReady = ready;

		ServerSend.ReadyPacket(fromClient, ready, id);
	}
	

	public static void PositionPacket(int fromClient, Packet packet)
	{
		var _position = packet.Read<Vector3Serializable>();
		ServerData.Instance.connectedClients[fromClient].position = _position;

		ServerSend.PositionPacket(fromClient, _position);
	}

	public static void RotationPacket(int fromClient, Packet packet)
	{
		var _rotation = packet.Read<QuaternionSerializable>();
		ServerData.Instance.connectedClients[fromClient].rotation = _rotation;

		ServerSend.RotationPacket(fromClient, _rotation);
	}
}