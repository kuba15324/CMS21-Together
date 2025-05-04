using System;
using System.Runtime.InteropServices;
using Server.Shared;
using Steamworks;
using Steamworks.Data;

namespace Server.Transports;

public class SteamConnection
{
	public readonly int id;
	public Connection connection;
	public bool isConnected;

	public SteamConnection(int _id)
	{
		isConnected = false;
		id = _id;
	}

	public void Send(Packet packet, bool reliable = true)
	{
		var type = reliable ? SendType.Reliable : SendType.Unreliable;

		var data = packet.ToArray();
		var _data = SteamworksUtils.ConvertByteArrayToIntPtr(data);

		var res = connection.SendMessage(_data, data.Length, type);
		if (res != Result.OK)
			Console.WriteLine($"[SteamConnection->Send] Could not send packet:{res.ToString()}.");

		if (_data != IntPtr.Zero) Marshal.FreeHGlobal(_data);
	}

	public void Disconnect()
	{
		if (isConnected)
		{
			isConnected = false;
			connection.Close();
		}
	}

	public void HandleData(byte[] data)
	{
		var _packetLenght = 0;
		var receivedData = new Packet();

		receivedData.SetBytes(data);
		if (receivedData.UnreadLength() >= 4)
		{
			_packetLenght = receivedData.ReadInt();
			if (_packetLenght <= 0) return;
		}

		while (_packetLenght > 0 && _packetLenght <= receivedData.UnreadLength())
		{
			var _packetBytes = receivedData.ReadBytes(_packetLenght);
			ThreadManager.ExecuteOnMainThread<Exception>(ex =>
			{
				using (var _packet = new Packet(_packetBytes))
				{
					var _packetId = _packet.ReadInt();
					if (Server.packetHandlers.ContainsKey(_packetId))
						Server.packetHandlers[_packetId](id, _packet);
				}
			}, null);
		}
	}
}