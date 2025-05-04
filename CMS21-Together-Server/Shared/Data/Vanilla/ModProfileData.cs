using System;
using Server.Shared.Data.Vanilla.Cars;
using Server.Shared.Data.Vanilla.GarageTool;
using Server.Shared.Data.Vanilla.Jobs;

namespace Server.Shared.Data.Vanilla;

[Serializable]
public class ModProfileData
{
	public string Name;
	public long LastSave;
	public uint PlayTime;
	public long BestRaceTime;
	public int TopSpeed;
	public long LastUID;
	public string BuildVersion;
	public bool FinishedTutorial;
	public ModDifficultyLevel Difficulty;
	public ModNewCarData[] carsInGarage;

	public ModNewCarData[] carsOnParking;

	//public RadioData jukeboxData;
	//  public GarageCustomizationData garageCustomizationData;
	// public NewWarehouseData warehouseData;
	public ModNewCarLifterData[] carLiftersData;
	public ModNewCarLoaderData carLoaderData;
	public ModNewUnlockedPosition unlockedPosition;
	public ModNewUpgradeSystemData upgradeForPointsData;
	public ModNewUpgradeSystemData upgradeForMoneyData;
	public ModNewMachines machines;
	public ModNewJobsData jobsData;

	public ModNewGlobalDataWrapper globalDataWrapper;
	//   public PlayerData PlayerData;
	//public ShopListItemData[] ShopListItemsData;
	// public PaintshopData PaintshopData;
	// public WindowTintData WindowTintData;
}