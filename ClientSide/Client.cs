using System.Collections.Generic;
using CMS21Together.ClientSide.Data;
using CMS21Together.ClientSide.Data.CustomUI;
using CMS21Together.ClientSide.Data.Handle;
using CMS21Together.ClientSide.Transports;
using CMS21Together.Shared;
using CMS21Together.Shared.Data;
using MelonLoader;
using Steamworks;
using UnityEngine;
using SceneManager = UnityEngine.SceneManagement.SceneManager;

namespace CMS21Together.ClientSide;

//[RegisterTypeInIl2Cpp]
public class Client
{
	public delegate void PacketHandler(Packet _packet);

	public static Client Instance;
	public static Dictionary<int, PacketHandler> PacketHandlers;
	public bool isConnected;

	public NetworkType networkType;

	public ClientSteam steam;
	public ClientTCP tcp;
	public ClientUDP udp;

	public void ConnectToServer(NetworkType type, string ip = "")
	{
		networkType = type;
		ClientData.Instance = new ClientData();
		ConnectToServer(ip);
	}

	private void ConnectToServer(string ip = "")
	{
		InitializeClientData();

		if (networkType == NetworkType.Steam)
		{
			SteamId lobbyID = new SteamId();
			lobbyID.Value = SteamworksUtils.ConvertServerID(ip);
			MelonLogger.Msg($"LobbyID : {ip} ConvertedID : {lobbyID.Value}.");
			
		    steam = SteamNetworkingSockets.ConnectRelay<ClientSteam>(lobbyID);
		}
		else
		if (networkType == NetworkType.TCP)
		{
			tcp = new ClientTCP();
			udp = new ClientUDP();

			tcp.Connect(ip);
		}

		isConnected = true;
	}

	public void SendData(Packet packet, bool reliable)
	{
		switch (networkType)
		{
			case NetworkType.TCP:
				if (reliable) tcp.Send(packet);
				else udp.Send(packet);
				break;
			case NetworkType.Steam:
			    steam.Send(packet, reliable);
			    break;
		}
	}

	private void InitializeClientData()
	{
		PacketHandlers = new Dictionary<int, PacketHandler>
		{
			{ (int)PacketTypes.connect, ClientHandle.ConnectPacket },
			{ (int)PacketTypes.disconnect, ClientHandle.DisconnectPacket },
			{ (int)PacketTypes.userData, ClientHandle.UserDataPacket },
			{ (int)PacketTypes.readyState, ClientHandle.ReadyPacket },
			{ (int)PacketTypes.start, ClientHandle.StartPacket },
			{ (int)PacketTypes.contentInfo, ClientHandle.ContentsInfoPacket },

			{ (int)PacketTypes.spawn, ClientHandle.SpawnPacket },
			{ (int)PacketTypes.position, ClientHandle.PositionPacket },
			{ (int)PacketTypes.rotation, ClientHandle.RotationPacket },
		};
	}

	public void Disconnect(bool fromServer=false)
	{
		if (!isConnected) return;


		if (!fromServer)
			ClientSend.DisconnectPacket();
		Application.runInBackground = false;
		isConnected = false;

		tcp.Disconnect();
		udp.Disconnect();
		
		if (SceneManager.GetActiveScene().name != "Menu")
		{
			var manager = NotificationCenter.m_instance;
			manager.StartCoroutine(manager.SelectSceneToLoad("Menu", SceneType.Menu, true, true));
		}
		else
		{
			if (CustomUIManager.currentSection == CustomUISection.MP_Lobby)
			{
				CustomUIManager.DisableUI(CustomUISection.MP_Lobby);
				CustomUIManager.EnableUI(CustomUISection.MP_Main);
			}
		}
		
		MelonLogger.Msg("[Client->Disconnect] Disconnected from server.");
		ApiCalls.API_M2(ContentManager.Instance.ownedContents);
	}
}