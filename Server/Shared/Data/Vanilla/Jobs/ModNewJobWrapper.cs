using System;

namespace Server.Shared.Data.Vanilla.Jobs;

[Serializable]
public class ModNewJobWrapper
{
	public int id;
	public int carLoaderID;
	public int forXP;
	public string carFile;
	public int configVersion;
	public float[] carColor;
	public ModPaintType PaintType;
	public float timeToEnd;
	public bool[] jobType;
	public ModNewJobTaskWrapper[] jobTasks;
	public int jobPartsCount;
	public int Mileage;
	public float globalCondition;
	public float otherPartsCondition;
	public bool BonusToExp;
	public bool BonusToMoney;
	public string LocalizationID;
	public bool IsMission;
	public int MissionID;
	public bool IconTypeEngine;
	public bool IconTypeTiming;
	public bool IconTypeSuspension;
	public bool IconTypeBrakes;
	public bool IconTypeExhaust;
	public bool IconTypeGearbox;
	public bool IconTypeOil;
	public bool IconTypeBody;
	public bool IconTypeTuning;
}