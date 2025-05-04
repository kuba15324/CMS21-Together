using System;
using System.Net;
using System.Net.Sockets;
using Server.Data;
using Server.Shared;
using Server.Shared.Data;
using Server.Transports;

namespace Server;

public class ServerConnection
{
	public NetworkType connectionType;
	public int id;
	public bool isConnected;
	public SteamConnection steam;

	public TCPConnection tcp;
	public UDPConnection udp;

	public ServerConnection(int i)
	{
		id = i;
		tcp = new TCPConnection(id);
		udp = new UDPConnection(id);
		steam = new SteamConnection(id);
		isConnected = false;
	}

	public void Connect(TcpClient connection)
	{
		tcp.Connect(connection);
		connectionType = NetworkType.TCP;
		isConnected = true;

		DataSend.ConnectPacket(id, "Connected to the server.");
	}

	public void Connect()
	{
		connectionType = NetworkType.Steam;
		isConnected = true;

		DataSend.ConnectPacket(id, "Connected to the server.");
	}

	public void Connect(IPEndPoint endpoint)
	{
		udp.Connect(endpoint);
		isConnected = true;
	}

	public void SendData(Packet packet, bool reliable)
	{
		if (connectionType == NetworkType.Steam)
		{
			steam.Send(packet, reliable);
		}
		else if (connectionType == NetworkType.TCP)
		{
			if (reliable)
				tcp.Send(packet);
			else
				udp.Send(packet);
		}
	}

	public void Disconnect()
	{
		tcp.Disconnect();
		udp.Disconnect();
		steam.Disconnect();

		isConnected = false;
	}
}