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
		ServerData.Instance = new ServerData();
		InitializeServerData();
		StartServer();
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
			{ (int)PacketTypes.connect, ServerHandle.ConnectValidationPacket },
			{ (int)PacketTypes.disconnect, ServerHandle.DisconnectPacket },
			{ (int)PacketTypes.readyState, ServerHandle.ReadyPacket },

			{ (int)PacketTypes.position, ServerHandle.PositionPacket },
			{ (int)PacketTypes.rotation, ServerHandle.RotationPacket },
			{ (int)PacketTypes.sceneChange, ServerHandle.SceneChangePacket },

			{ (int)PacketTypes.item, ServerHandle.ItemPacket },
			{ (int)PacketTypes.groupItem, ServerHandle.GroupItemPacket },

			{ (int)PacketTypes.stat, ServerHandle.StatPacket },
			{ (int)PacketTypes.exp, ServerHandle.ExpPacket },
			{ (int)PacketTypes.point, ServerHandle.PointPacket },
			{ (int)PacketTypes.skillChange, ServerHandle.SkillChangePacket },
			{ (int)PacketTypes.garageUpgrade, ServerHandle.GarageUpgradePacket },
			{ (int)PacketTypes.resync, ServerHandle.ResyncPacket },

			{ (int)PacketTypes.lifter, ServerHandle.LifterPacket },
			{ (int)PacketTypes.setSpringClamp, ServerHandle.SetSpringClampPacket },
			{ (int)PacketTypes.clearSpringClamp, ServerHandle.SpringClampClearPacket },
			{ (int)PacketTypes.setTireChanger, ServerHandle.SetTireChangerPacket },
			{ (int)PacketTypes.clearTireChanger, ServerHandle.ClearTireChangerPacket },
			{ (int)PacketTypes.wheelBalance, ServerHandle.WheelBalancePacket },
			{ (int)PacketTypes.toolMove, ServerHandle.ToolsMovePacket },
			{ (int)PacketTypes.oilBinUse, ServerHandle.OilBin },
			{ (int)PacketTypes.engineCrane, ServerHandle.EngineCraneHandlePacket },
			{ (int)PacketTypes.engineStandSetGroup, ServerHandle.EngineStandSetGroupPacket },
			{ (int)PacketTypes.engineStandTakeOff, ServerHandle.EngineStandTakeOffPacket },
			{ (int)PacketTypes.engineStandAngle, ServerHandle.EngineStandAnglePacket },
			{ (int)PacketTypes.carWash, ServerHandle.CarWashPacket },
			{ (int)PacketTypes.useWelder, ServerHandle.WelderPacket },
			{ (int)PacketTypes.carPaint, ServerHandle.CarPaintPacket },
			{ (int)PacketTypes.repairPart, ServerHandle.RepairPartPacket },

			{ (int)PacketTypes.parkAdd, ServerHandle.AddCarToParkPacket },
			{ (int)PacketTypes.parkRemove, ServerHandle.RemoveCarFromParkPacket },
			{ (int)PacketTypes.loadJobCar, ServerHandle.LoadJobCarPacket },
			{ (int)PacketTypes.loadCar, ServerHandle.LoadCarPacket },
			{ (int)PacketTypes.bodyPart, ServerHandle.BodyPartPacket },
			{ (int)PacketTypes.partScript, ServerHandle.PartScriptPacket },
			{ (int)PacketTypes.carFluid, ServerHandle.CarFluidPacket },

			{ (int)PacketTypes.deleteCar, ServerHandle.DeleteCarPacket },
			{ (int)PacketTypes.carPosition, ServerHandle.CarPositionPacket },

			{ (int)PacketTypes.newJob, ServerHandle.JobPacket },
			{ (int)PacketTypes.jobAction, ServerHandle.JobActionPacket },
			{ (int)PacketTypes.selectedJob, ServerHandle.SelectedJobPacket },
			{ (int)PacketTypes.endJob, ServerHandle.EndJobPacket }
		};
		Console.WriteLine("Data Initialized Correctly!");
	}
}