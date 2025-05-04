using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using Server.Data;
using Server.Shared;
using Server.Shared.Data;
using Steamworks;

namespace Server;

//[RegisterTypeInIl2Cpp]
public class Server
{
	public delegate void packetHandler(int fromClient, Packet packet);

	public static Server Instance;
	public static Dictionary<int, packetHandler> packetHandlers;

	public Dictionary<int, ServerConnection> clients = new();

	public bool isRunning;
	public NetworkType networkType;

	public string serverID;
	public SteamSocket steam;
	public TcpListener tcp;
	public UdpClient udp;

	public void StartServer(NetworkType type)
	{
		serverID = null;
		networkType = type;
		ServerData.Instance = SaveManager.Load();
		InitializeServerData();
		StartServer();
		SaveManager.InitAutoSave(ServerData.Instance);
	}

	private void StartServer()
	{
		if (networkType == NetworkType.Steam)
		{
			steam = SteamNetworkingSockets.CreateRelaySocket<SteamSocket>();
			if (steam != null)
				Console.WriteLine($"[Server] Server is running with SteamID: {steam.GetServerID()}");
			else
				Console.WriteLine("[Server] Failed to create RelaySocket.");

			tcp = new TcpListener(IPAddress.Any, 7777); // launch tcp for host and maybe other client?
			tcp.Start();
			tcp.BeginAcceptTcpClient(TCPConnectCallback, null);

			udp = new UdpClient(7777);
			udp.BeginReceive(UDPReceiveCallback, null);
		}
		else if (networkType == NetworkType.TCP)
		{
			tcp = new TcpListener(IPAddress.Any, 7777);
			tcp.Start();
			tcp.BeginAcceptTcpClient(TCPConnectCallback, null);

			udp = new UdpClient(7777);
			udp.BeginReceive(UDPReceiveCallback, null);
		}

		isRunning = true;
		Console.WriteLine("[Server->StartServer] Server started Succefully.");
		SaveManager.Save(ServerData.Instance);
	}

	public void CloseServer()
	{
		if (!isRunning) return;
		
		isRunning = false;
		if (udp != null)
			udp.Close();
		if (tcp != null)
			tcp.Stop();
		if (steam != null)
		  steam.Close();

		if (clients != null)
			clients.Clear();
		if (packetHandlers != null)
			packetHandlers.Clear();

		Console.WriteLine("[Server->CloseServer] Server Closed.");
	}

	private void UDPReceiveCallback(IAsyncResult result)
	{
		if (!isRunning) return;
		try
		{
			var receivedIP = new IPEndPoint(IPAddress.Any, 0);
			var _data = udp.EndReceive(result, ref receivedIP);
			udp.BeginReceive(UDPReceiveCallback, null);

			if (_data.Length < 4)
				return;

			using (var _packet = new Packet(_data))
			{
				var _clientId = _packet.ReadInt();
				if (_clientId == 0)
					return;

				if (clients[_clientId].udp.endPoint == null)
				{
					Console.WriteLine("[UDPReceiveCallback]Connecting Client.");
					clients[_clientId].Connect(receivedIP);
					return;
				}

				if (clients[_clientId].udp.endPoint.ToString() == receivedIP.ToString())
					clients[_clientId].udp.HandleData(_packet);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"[Server->UDPReceiveCallback] Error receiving UDP data: {ex}");
		}
	}

	private void TCPConnectCallback(IAsyncResult result)
	{
		if (!isRunning) return;

		var _client = tcp.EndAcceptTcpClient(result);
		tcp.BeginAcceptTcpClient(TCPConnectCallback, null);

		Console.WriteLine($"[Server->TCPConnectCallback] Incoming connection from {_client.Client.RemoteEndPoint}...");

		for (var i = 1; i <= 4; i++)
			if (!clients[i].isConnected)
			{
				clients[i].Connect(_client);
				Console.WriteLine($"[Server->TCPConnectCallback] Connecting client with id:{i}.");
				return;
			}

		Console.WriteLine($"[Server->TCPConnectCallback] {_client.Client.RemoteEndPoint} failed to connect: Server full!");
	}

	private void InitializeServerData()
	{
		for (var i = 1; i <= 4; i++) clients.Add(i, new ServerConnection(i));

		packetHandlers = new Dictionary<int, packetHandler>
		{
			{ (int)PacketTypes.connect, DataHandle.ConnectValidationPacket },
			{ (int)PacketTypes.disconnect, DataHandle.DisconnectPacket },

			{ (int)PacketTypes.position, DataHandle.PositionPacket },
			{ (int)PacketTypes.rotation, DataHandle.RotationPacket },
			{ (int)PacketTypes.sceneChange, DataHandle.SceneChangePacket },

			{ (int)PacketTypes.item, DataHandle.ItemPacket },
			{ (int)PacketTypes.groupItem, DataHandle.GroupItemPacket },

			{ (int)PacketTypes.stat, DataHandle.StatPacket },
			{ (int)PacketTypes.exp, DataHandle.ExpPacket },
			{ (int)PacketTypes.point, DataHandle.PointPacket },
			{ (int)PacketTypes.skillChange, DataHandle.SkillChangePacket },
			{ (int)PacketTypes.garageUpgrade, DataHandle.GarageUpgradePacket },
			{ (int)PacketTypes.resync, DataHandle.ResyncPacket },

			{ (int)PacketTypes.lifter, DataHandle.LifterPacket },
			{ (int)PacketTypes.setSpringClamp, DataHandle.SetSpringClampPacket },
			{ (int)PacketTypes.clearSpringClamp, DataHandle.SpringClampClearPacket },
			{ (int)PacketTypes.setTireChanger, DataHandle.SetTireChangerPacket },
			{ (int)PacketTypes.clearTireChanger, DataHandle.ClearTireChangerPacket },
			{ (int)PacketTypes.wheelBalance, DataHandle.WheelBalancePacket },
			{ (int)PacketTypes.toolMove, DataHandle.ToolsMovePacket },
			{ (int)PacketTypes.oilBinUse, DataHandle.OilBin },
			{ (int)PacketTypes.engineCrane, DataHandle.EngineCraneHandlePacket },
			{ (int)PacketTypes.engineStandSetGroup, DataHandle.EngineStandSetGroupPacket },
			{ (int)PacketTypes.engineStandTakeOff, DataHandle.EngineStandTakeOffPacket },
			{ (int)PacketTypes.engineStandAngle, DataHandle.EngineStandAnglePacket },
			{ (int)PacketTypes.carWash, DataHandle.CarWashPacket },
			{ (int)PacketTypes.useWelder, DataHandle.WelderPacket },
			{ (int)PacketTypes.carPaint, DataHandle.CarPaintPacket },
			{ (int)PacketTypes.repairPart, DataHandle.RepairPartPacket },

			{ (int)PacketTypes.parkAdd, DataHandle.AddCarToParkPacket },
			{ (int)PacketTypes.parkRemove, DataHandle.RemoveCarFromParkPacket },
			{ (int)PacketTypes.loadJobCar, DataHandle.LoadJobCarPacket },
			{ (int)PacketTypes.loadCar, DataHandle.LoadCarPacket },
			{ (int)PacketTypes.bodyPart, DataHandle.BodyPartPacket },
			{ (int)PacketTypes.partScript, DataHandle.PartScriptPacket },
			{ (int)PacketTypes.carFluid, DataHandle.CarFluidPacket },

			{ (int)PacketTypes.deleteCar, DataHandle.DeleteCarPacket },
			{ (int)PacketTypes.carPosition, DataHandle.CarPositionPacket },

			{ (int)PacketTypes.newJob, DataHandle.JobPacket },
			{ (int)PacketTypes.jobAction, DataHandle.JobActionPacket },
			{ (int)PacketTypes.selectedJob, DataHandle.SelectedJobPacket },
			{ (int)PacketTypes.endJob, DataHandle.EndJobPacket }
		};
	}
}