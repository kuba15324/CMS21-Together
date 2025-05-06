using System;
using Server.Shared.Data.Vanilla;
using Server.Shared.Data.Vanilla.Cars;

namespace Server.Data;

public static class ServerResyncs
{
	public static void ResyncCar(int playerID, int carLoaderID)
	{
		var carToResync = ServerData.Instance.CarSpawnDatas[carLoaderID];
		var carInfo = ServerData.Instance.CarPartInfo[carLoaderID];

		Console.WriteLine($"Sent a resync car from: {carLoaderID}  {carToResync.CarInfoData.CarFrom}");

		DataSend.LoadCarPacket(playerID, carToResync, carLoaderID, true);

		foreach (var partsReference in carInfo.BodyPartsReferences) 
			DataSend.BodyPartPacket(playerID, partsReference.Value, carLoaderID, true);

		foreach (var partsReference in carInfo.OtherPartsReferences)
		{
			foreach (var modPartScript in partsReference.Value)
			{
				DataSend.PartScriptPacket(playerID, modPartScript.Value, carLoaderID, true);
				Console.WriteLine("Sent part.");
			}
		}

		foreach (var partsReference in carInfo.DriveshaftPartsReferences)
			DataSend.PartScriptPacket(playerID, partsReference.Value, carLoaderID, true);

		foreach (var partsReference in carInfo.EnginePartsReferences)
			DataSend.PartScriptPacket(playerID, partsReference.Value, carLoaderID, true);

		foreach (var partsReference in carInfo.SuspensionPartsReferences)
		{
			foreach (var modPartScript in partsReference.Value)
			{
				DataSend.PartScriptPacket(playerID, modPartScript.Value, carLoaderID, true);
				Console.WriteLine("Sent part.");
			}
		}
		Console.WriteLine("[ServerResyncs->ResyncCar] Resent car info to client!");
	}

	public static void ResyncEngineStand(int fromClient, bool alt)
	{
		Console.WriteLine("Client asked for es resync!");
		if (alt)
		{
			if (ServerData.Instance.engineStand2 != null && ServerData.Instance.engineStand2.engineGroupItem != null)
			{
				DataSend.EngineStandSetGroupPacket(fromClient, ServerData.Instance.engineStand2.engineGroupItem, ServerData.Instance.engineStand2.position, true, true);
				foreach (var part in ServerData.Instance.engineStand2.parts)
				{
					DataSend.PartScriptPacket(fromClient, part.Value, -2, true);
					Console.WriteLine($"Sent Engine Stand part {part.Value.id}!");
				}

				Console.WriteLine("Sent Engine Stand Resync!");
			}
		}
		else
		{
			if (ServerData.Instance.engineStand != null && ServerData.Instance.engineStand.engineGroupItem != null)
			{
				DataSend.EngineStandSetGroupPacket(fromClient, ServerData.Instance.engineStand.engineGroupItem, ServerData.Instance.engineStand.position, false, true);
				foreach (var part in ServerData.Instance.engineStand.parts) DataSend.PartScriptPacket(fromClient, part.Value, -1, true);
				Console.WriteLine("Sent Engine Stand Resync!");
			}
		}
	}

	public static void ResyncTools(int fromClient)
	{
		foreach (var tool in ServerData.Instance.toolsPosition)
			DataSend.ToolsMovePacket(fromClient, tool.Key, tool.Value, false, true);
	}

	public static void ResyncPark(int fromClient)
	{
		foreach (var car in ServerData.Instance.CarOnPark) DataSend.AddCarToParkPacket(fromClient, car.Value, car.Key, true);
	}

	public static void ResyncUpgrade(int fromClient)
	{
		foreach (var upgrade in ServerData.Instance.garageUpgrades) DataSend.GarageUpgradePacket(fromClient, upgrade.Value, true);
	}

	public static void ResyncAll(int fromClient)
	{
		foreach (ModCarInfo carData in ServerData.Instance.CarPartInfo.Values)
			ResyncCar(fromClient, carData.carLoaderID);
		ResyncEngineStand(fromClient, false);
		ResyncEngineStand(fromClient, true);
		ResyncTools(fromClient);
		ResyncUpgrade(fromClient);
		DataSend.StatPacket(fromClient, ServerData.Instance.money, ModStats.money, true);
		DataSend.StatPacket(fromClient, ServerData.Instance.scrap, ModStats.scrap, true);
		
		//DataSend.PlayerSpawnPacket(fromClient);
		Console.WriteLine($"Sent Full Resync for {fromClient}.");
	}
}