using System;

namespace Server.Shared.Data.Vanilla.Jobs;

[Serializable]
public class ModJob
{
	public int id;
	public int carLoaderID;
	public int forXP;
	public string carFile = "";
	public int configVersion;
	public float timeToEnd;
	public ModPaintType PaintType;
	public ModColor carColor;
	public ModColor carFactoryColor;
	public ModPaintType carFactoryPaintType;
	public int Mileage;
	public float oilLevel;
	public bool[] jobType = new bool[6];
	public ModJobTask[] jobTasks;
	public int jobPartsCount;
	public float globalCondition = 1f;
	public float otherPartsCondition = 1f;
	public bool BonusToExp;
	public bool BonusToMoney;
	public string LocalizationID;
	public bool IsMission;
	public int MissionID;
	public bool CanDelete = true;
	public int TaskBonus;
	public int JobBonus;
	public int TotalPayout;
	public int MoneySpent;
	public int MoneySpentWithDifficultyMod;
	public int XP;
	public bool IsCompleted;
	public bool IconTypeEngine;
	public bool IconTypeTiming;
	public bool IconTypeSuspension;
	public bool IconTypeBrakes;
	public bool IconTypeExhaust;
	public bool IconTypeGearbox;
	public bool IconTypeOil;
	public bool IconTypeBody;
	public bool IconTypeTuning;
	private bool haveToStopTimer;
}