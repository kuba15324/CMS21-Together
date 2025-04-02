using CMS21Together.Shared;
using CMS21Together.Shared.Data;

namespace CMS21Together.ClientSide.Data.Handle;

public class ClientSend
{
	private static void SendData(Packet _packet, bool reliable = true)
	{
		_packet.WriteLength();
		Client.Instance.SendData(_packet, reliable);
	}

	public static void ConnectValidationPacket()
	{
		using (var packet = new Packet((int)PacketTypes.connect))
		{
			packet.Write(ClientData.UserData.playerID);
			packet.Write(ClientData.UserData.username);
			packet.Write(ContentManager.Instance.ownedContents);
			packet.Write(ContentManager.Instance.gameVersion);
			packet.Write(MainMod.ASSEMBLY_MOD_VERSION);
			packet.Write(ClientData.UserData.playerGUID);

			SendData(packet);
		}
	}

	public static void ReadyPacket(bool isReady, int playerID)
	{
		using (var packet = new Packet((int)PacketTypes.readyState))
		{
			packet.Write(playerID);
			packet.Write(isReady);

			SendData(packet);
		}
	}

	public static void PositionPacket(Vector3Serializable position)
	{
		using (var packet = new Packet((int)PacketTypes.position))
		{
			packet.Write(position);
			SendData(packet);
		}
	}

	public static void RotationPacket(QuaternionSerializable rotation)
	{
		using (var packet = new Packet((int)PacketTypes.rotation))
		{
			packet.Write(rotation);
			SendData(packet);
		}
	}

	public static void SceneChangePacket(GameScene scene)
	{
		using (var packet = new Packet((int)PacketTypes.sceneChange))
		{
			packet.Write(scene);

			SendData(packet);
		}
	}

	public static void DisconnectPacket()
	{
		using (var packet = new Packet((int)PacketTypes.disconnect))
		{
			SendData(packet);
		}
	}
	
}