using System;

namespace Server.Shared.Data.Vanilla;

[Serializable]
public class ModNewGlobalDataWrapper
{
	public int PlayerMoney;
	public int PlayerLevel;
	public int PlayerExp;
	public int PlayerScraps;
	public int BarnsAmount;
	public int MissionsFinished;
	public bool CurrentMissionDone = true;
	public int UnlockedParkingLevels = 1;
	public bool StoryMissionInProgress;
}