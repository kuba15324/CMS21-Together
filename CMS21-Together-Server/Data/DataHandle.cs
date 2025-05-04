using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Server.Shared;
using Server.Shared.Data;
using Server.Shared.Data.Vanilla;
using Server.Shared.Data.Vanilla.Cars;
using Server.Shared.Data.Vanilla.GarageTool;
using Server.Shared.Data.Vanilla.Jobs;

namespace Server.Data;

public static class DataHandle
{
	public static void ConnectValidationPacket(int fromClient, Packet packet)
	{
		var clientIdCheck = packet.ReadInt();
		var username = packet.Read<string>();
		var content = packet.Read<ReadOnlyDictionary<string, bool>>();
		var gameVersion = packet.Read<string>();
		var modVersion = packet.Read<string>();
		var playerID = packet.Read<string>();

		Console.WriteLine($"[ServerHandle->ConnectValidationPacket] Received info : {clientIdCheck},{username},{modVersion}");

		if (modVersion != Program.MOD_VERSION)
		{
			DataSend.DisconnectPacket(fromClient, $"Server mod version is on {Program.MOD_VERSION}.");
			return;
		}

		if (gameVersion != Program.GAME_VERSION)
		{
			DataSend.DisconnectPacket(fromClient, $"Server is on game version : {Program.GAME_VERSION}.");
			return;
		}

		if (fromClient != clientIdCheck)
		{
			DataSend.DisconnectPacket(fromClient, "Error on ClientIdCheck.");
			return;
		}


		Console.WriteLine($"[ServerHandle->ConnectValidationPacket] {username} connected successfully.");
		ServerData.Instance.connectedClients[fromClient] = new UserData(username, fromClient, playerID);
		DataSend.StartPacket(fromClient, ConfigManager.GetGamemode(), new Dictionary<int, ModNewCarData>());
		/*if (SavesManager.ModSaves[SavesManager.currentSaveIndex].playerInfos.Any(s => s.id == playerID))
			ServerSend.PlayerSpawnPacket(clientIdCheck, SavesManager.ModSaves[SavesManager.currentSaveIndex].playerInfos.First(s => s.id == playerID));
		else
		{
			SavesManager.ModSaves[SavesManager.currentSaveIndex].playerInfos.Add(new PlayerInfo(playerID,Vector3.zero, Quaternion.identity, 0,1, 0));
			SavesManager.SaveModSave(SavesManager.currentSaveIndex);
		}*/
	}

	public static void DisconnectPacket(int fromclient, Packet packet)
	{
		if (ServerData.Instance.connectedClients.ContainsKey(fromclient))
		{
			Console.WriteLine($"[ServerHandle->DisconnectPacket] {ServerData.Instance.connectedClients[fromclient].username} as disconnected from server.");
			Server.Instance.clients[fromclient].Disconnect();
		}
		else
		{
			Console.WriteLine($"[ServerHandle->DisconnectPacket] a unknown client with id:{fromclient} as disconnected from server.");
		}
	}
	

	public static void SkillChangePacket(int fromClient, Packet packet)
	{
		var playerID = packet.Read<string>();
		var id = packet.Read<string>();
		var skill = packet.Read<List<bool>>();

		//SavesManager.ModSaves[SavesManager.currentSaveIndex].playerInfos.First(p => playerID == p.id).UpdateSkill(id, skill);
	}

	public static void PositionPacket(int fromClient, Packet packet)
	{
		var _position = packet.Read<Vector3Serializable>();
		ServerData.Instance.connectedClients[fromClient].position = _position;

		DataSend.PositionPacket(fromClient, _position);
	}

	public static void RotationPacket(int fromClient, Packet packet)
	{
		var _rotation = packet.Read<QuaternionSerializable>();
		ServerData.Instance.connectedClients[fromClient].rotation = _rotation;

		DataSend.RotationPacket(fromClient, _rotation);
	}

	public static void ItemPacket(int fromClient, Packet _packet)
	{
		/*var action = _packet.Read<InventoryAction>();


		if (action != InventoryAction.resync)
		{
			var item = _packet.Read<ModItem>();


			if (action == InventoryAction.add && ServerData.Instance.items.All(i => i.UID != item.UID))
			{
				SavesManager.ModSaves[SavesManager.currentSaveIndex].inventoryItemUID[fromClient - 1]++;
				ServerData.Instance.items.Add(item);
				ServerSend.ItemPacket(fromClient, item, action);
			}
			else
			{
				if (ServerData.Instance.items.Any(s => s.UID == item.UID))
				{
					var index = ServerData.Instance.items.FindIndex(s => s.UID == item.UID);
					ServerData.Instance.items.Remove(ServerData.Instance.items[index]);
				}
				ServerSend.ItemPacket(fromClient, item, action);
			}
			return;
		}

		foreach (var modItem in ServerData.Instance.items) ServerSend.ItemPacket(fromClient, modItem, action);*/
	}

	public static void GroupItemPacket(int fromClient, Packet _packet)
	{
		/*var action = _packet.Read<InventoryAction>();


		if (action != InventoryAction.resync)
		{
			var item = _packet.Read<ModGroupItem>();

			if (action == InventoryAction.add && ServerData.Instance.groupItems.All(i => i.UID != item.UID))
			{
				ServerData.Instance.groupItems.Add(item);
				ServerSend.GroupItemPacket(fromClient, item, action);
			}
			else
			{
				if (ServerData.Instance.groupItems.Any(s => s.UID == item.UID))
				{
					var index = ServerData.Instance.groupItems.FindIndex(s => s.UID == item.UID);
					ServerData.Instance.groupItems.Remove(ServerData.Instance.groupItems[index]);
				}
				ServerSend.GroupItemPacket(fromClient, item, action);
			}
			return;
		}

		foreach (var modItem in ServerData.Instance.groupItems) ServerSend.GroupItemPacket(fromClient, modItem, action);*/
	}

	public static void StatPacket(int fromClient, Packet packet)
	{
		var value = packet.ReadInt();
		var type = packet.Read<ModStats>();
		var initial = packet.Read<bool>();

		if (initial)
			switch (type)
			{
				case ModStats.money:
					ServerData.Instance.money = value;
					break;
				case ModStats.scrap:
					ServerData.Instance.scrap = value;
					break;
			}
		else
			switch (type)
			{
				case ModStats.money:
					ServerData.Instance.money += value;
					break;
				case ModStats.scrap:
					ServerData.Instance.scrap += value;
					break;
			}

		DataSend.StatPacket(fromClient, value, type, initial);
	}

	public static void ExpPacket(int fromClient, Packet packet)
	{
		var exp = packet.ReadInt();
		var lvl = packet.ReadInt();

		//MelonLogger.Msg($"Received XP Packet : {GlobalData.PlayerExp} , {GlobalData.PlayerLevel}");
		ServerData.Instance.connectedClients[fromClient].playerExp = exp;
		ServerData.Instance.connectedClients[fromClient].playerLevel = lvl;
	}

	public static void PointPacket(int fromClient, Packet packet)
	{
		var points = packet.ReadInt();

		//MelonLogger.Msg($"Received PointPacket Packet : {points}");
		ServerData.Instance.connectedClients[fromClient].playerSkillPoints = points;
	}

	public static void LifterPacket(int fromClient, Packet packet)
	{
		var state = packet.Read<ModLifterState>();
		var carLoaderID = packet.ReadInt();

		DataSend.LifterPacket(fromClient, state, carLoaderID);
	}

	public static void LoadJobCarPacket(int fromClient, Packet packet)
	{
		var carData = packet.Read<ModCar>();
		ServerData.Instance.SetLoadJobCar(carData);
	}

	public static void LoadCarPacket(int fromClient, Packet packet)
	{
		var carData = packet.Read<ModNewCarData>();
		var carLoaderID = packet.ReadInt();

		ServerData.Instance.CarSpawnDatas[carLoaderID] = carData;
		ServerData.Instance.SetLoadJobCar(new ModCar(carLoaderID, carData.carToLoad, carData.configVersion, carData.carPosition, carData.customerCar));

		DataSend.LoadCarPacket(fromClient, carData, carLoaderID);
	}

	public static void BodyPartPacket(int fromClient, Packet packet)
	{
		var carPart = packet.Read<ModCarPart>();
		var carLoaderID = packet.ReadInt();

		ServerData.Instance.UpdateBodyParts(carPart, carLoaderID);
		DataSend.BodyPartPacket(fromClient, carPart, carLoaderID);
	}

	public static void PartScriptPacket(int fromClient, Packet packet)
	{
		var partScript = packet.Read<ModPartScript>();
		var carLoaderID = packet.ReadInt();

		ServerData.Instance.UpdatePartScripts(partScript, carLoaderID);
		DataSend.PartScriptPacket(fromClient, partScript, carLoaderID);
	}

	public static void CarFluidPacket(int fromClient, Packet packet)
	{
		var carLoaderID = packet.ReadInt();
		var fluid = packet.Read<ModFluidData>();

		ServerData.Instance.UpdateFluid(fluid, carLoaderID);
		DataSend.CarFluidPacket(fromClient, carLoaderID, fluid);
	}

	public static void DeleteCarPacket(int fromClient, Packet packet)
	{
		var carLoaderID = packet.ReadInt();

		ServerData.Instance.DeleteCar(carLoaderID);
		DataSend.DeleteCarPacket(fromClient, carLoaderID);
	}

	public static void CarPositionPacket(int fromClient, Packet packet)
	{
		var placeNo = packet.ReadInt();
		var carLoaderID = packet.ReadInt();

		ServerData.Instance.ChangePosition(carLoaderID, placeNo);
		DataSend.CarPositionPacket(fromClient, carLoaderID, placeNo);
	}

	public static void GarageUpgradePacket(int fromClient, Packet packet)
	{
		var upgrade = packet.Read<GarageUpgrade>();

		ServerData.Instance.SetGarageUpgrade(upgrade);
		DataSend.GarageUpgradePacket(fromClient, upgrade);
	}

	public static void JobPacket(int fromClient, Packet packet)
	{
		var job = packet.Read<ModJob>();

		//MelonLogger.Msg("SV: Received JobPacket!");
		ServerData.Instance.AddJob(job);
		DataSend.JobPacket(fromClient, job);
	}

	public static void JobActionPacket(int fromClient, Packet packet)
	{
		var job = packet.Read<ModJob>();
		var takeJob = packet.Read<bool>();

		//MelonLogger.Msg("SV: Received JobAction!");
		ServerData.Instance.RemoveJob(job.id);
		DataSend.JobActionPacket(fromClient, job, takeJob);
	}

	public static void SelectedJobPacket(int fromClient, Packet packet)
	{
		var job = packet.Read<ModJob>();
		var action = packet.Read<bool>();

		//MelonLogger.Msg("cl: Received SelectedJobPacket!");
		ServerData.Instance.UpdateSelectedJobs(job, action);
		DataSend.SelectedJobPacket(fromClient, job, action);
	}

	public static void EndJobPacket(int fromClient, Packet packet)
	{
		var job = packet.Read<ModJob>();

		//MelonLogger.Msg("SV : endjob !");
		ServerData.Instance.EndJob(job);
		DataSend.EndJobPacket(fromClient, job);
	}

	public static void SceneChangePacket(int fromClient, Packet packet)
	{
		var scene = packet.Read<GameScene>();

		ServerData.Instance.connectedClients[fromClient].scene = scene;
		DataSend.SceneChangePacket(fromClient, scene);
	}

	public static void ToolsMovePacket(int _fromClient, Packet _packet)
	{
		var tool = _packet.Read<ModIOSpecialType>();
		var place = _packet.Read<ModCarPlace>();
		var playSound = _packet.Read<bool>();

		ServerData.Instance.ChangeToolPosition(tool, place);

		DataSend.ToolsMovePacket(_fromClient, tool, place, playSound);
	}


	public static void SetSpringClampPacket(int fromClient, Packet packet)
	{
		var item = packet.Read<ModGroupItem>();
		var instant = packet.Read<bool>();
		var mount = packet.Read<bool>();

		ServerData.Instance.SetSpringClampState(false, item);
		DataSend.SetSpringClampPacket(fromClient, item, instant, mount);
	}

	public static void SpringClampClearPacket(int fromClient, Packet packet)
	{
		ServerData.Instance.SetSpringClampState(true, null);
		DataSend.SpringClampClearPacket(fromClient);
	}

	public static void SetTireChangerPacket(int fromClient, Packet packet)
	{
		var item = packet.Read<ModGroupItem>();
		var instant = packet.Read<bool>();
		var connect = packet.Read<bool>();

		ServerData.Instance.SetTireChangerState(false, item);
		DataSend.SetTireChangerPacket(fromClient, item, instant, connect);
	}

	public static void ClearTireChangerPacket(int fromClient, Packet packet)
	{
		ServerData.Instance.SetTireChangerState(true, null);
		DataSend.ClearTireChangerPacket(fromClient);
	}

	public static void OilBin(int _fromclient, Packet _packet)
	{
		var loaderID = _packet.ReadInt();

		DataSend.SendOilBin(_fromclient, loaderID);
	}

	public static void WheelBalancePacket(int fromClient, Packet packet)
	{
		var aType = packet.ReadInt();
		ModGroupItem item;

		if ((ModWheelBalancerActionType)aType == ModWheelBalancerActionType.start || (ModWheelBalancerActionType)aType == ModWheelBalancerActionType.setGroup)
		{
			item = packet.Read<ModGroupItem>();
			DataSend.WheelBalancerPacket(fromClient, (ModWheelBalancerActionType)aType, item);
			return;
		}

		DataSend.WheelBalancerPacket(fromClient, (ModWheelBalancerActionType)aType);
	}


	public static void EngineCraneHandlePacket(int fromClient, Packet packet)
	{
		var action = packet.ReadInt();
		var carLoaderID = packet.ReadInt();
		ModGroupItem item;
		if (action == 1)
		{
			item = packet.Read<ModGroupItem>();

			DataSend.EngineCraneHandlePacket(fromClient, action, carLoaderID, item);
			return;
		}

		DataSend.EngineCraneHandlePacket(fromClient, action, carLoaderID);
	}

	public static void EngineStandSetGroupPacket(int fromClient, Packet packet)
	{
		var engineGroup = packet.Read<ModGroupItem>();
		var position = packet.Read<Vector3Serializable>();
		var alt = packet.Read<bool>();

		Console.WriteLine("SV: received new engine");
		ServerData.Instance.SetEngineOnStand(engineGroup, position, alt);
		DataSend.EngineStandSetGroupPacket(fromClient, engineGroup, position, alt);
	}


	public static void EngineStandTakeOffPacket(int fromClient, Packet packet)
	{
		var alt = packet.Read<bool>();

		ServerData.Instance.ClearEngineFromStand(alt);
		DataSend.EngineStandTakeOffPacket(fromClient, alt);
	}

	public static void EngineStandAnglePacket(int fromClient, Packet packet)
	{
		var val = packet.Read<float>();
		var alt = packet.Read<bool>();

		ServerData.Instance.IncreaseStandAngle(val, alt);
		DataSend.IncreaseStandAnglePacket(fromClient, val, alt);
	}

	public static void CarWashPacket(int fromClient, Packet packet)
	{
		var loaderID = packet.ReadInt();
		var interior = packet.Read<bool>();

		ServerData.Instance.SetCarWash(loaderID, interior);
		DataSend.CarWashPacket(fromClient, loaderID, interior);
	}

	public static void WelderPacket(int fromClient, Packet packet)
	{
		var loaderID = packet.ReadInt();

		ServerData.Instance.SetWelder(loaderID);
		DataSend.WelderPacket(fromClient, loaderID);
	}

	public static void CarPaintPacket(int fromClient, Packet packet)
	{
		var color = packet.Read<ModColor>();

		ServerData.Instance.SetCarColor(color);
		DataSend.CarPaintPacket(fromClient, color);
	}

	public static void AddCarToParkPacket(int fromClient, Packet packet)
	{
		var car = packet.Read<ModNewCarData>();
		var index = packet.ReadInt();

		ServerData.Instance.AddCarToPark(car, index);
		DataSend.AddCarToParkPacket(fromClient, car, index);
	}

	public static void RemoveCarFromParkPacket(int fromClient, Packet packet)
	{
		var index = packet.ReadInt();

		ServerData.Instance.RemoveCarFromPark(index);
		DataSend.RemoveCarFromParkPacket(fromClient, index);
	}

	public static void RepairPartPacket(int fromClient, Packet packet)
	{
		var info = packet.Read<ModPartInfo>();
		var isBody = packet.Read<bool>();
		var success = packet.Read<bool>();

		ServerData.Instance.UpdatePartInfo(info, isBody, success);
		DataSend.RepairPartPacket(fromClient, info, isBody, success);
	}

	public static void ResyncPacket(int fromClient, Packet packet)
	{
		var resyncType = packet.Read<PacketTypes>();

		switch (resyncType)
		{
			case PacketTypes.loadCar:
				var carLoaderID = packet.ReadInt();
				ServerResyncs.ResyncCar(fromClient, carLoaderID);
				break;
			case PacketTypes.parkAdd:
				ServerResyncs.ResyncPark(fromClient);
				break;
			case PacketTypes.toolMove:
				ServerResyncs.ResyncTools(fromClient);
				break;
			case PacketTypes.garageUpgrade:
				ServerResyncs.ResyncUpgrade(fromClient);
				break;
			case PacketTypes.engineStandSetGroup:
				var alt = packet.Read<bool>();
				ServerResyncs.ResyncEngineStand(fromClient, alt);
				break;
		}
	}
}