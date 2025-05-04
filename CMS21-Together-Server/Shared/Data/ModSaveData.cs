using System;
using System.Collections.Generic;

namespace Server.Shared.Data;

[Serializable]
public class ModSaveData
{
	public string Name;
	public int saveIndex;
	public Gamemode selectedGamemode = Gamemode.Sandbox;
	public bool alreadyLoaded;
	public List<PlayerInfo> playerInfos = new();
	public long[] inventoryItemUID;
	public bool storyMissionInProgress;
	public int missionFinished;
	public int money;

	public ModSaveData(string saveName, int index, bool loaded)
	{
		Name = saveName;
		saveIndex = index;
		selectedGamemode = Gamemode.Sandbox;
		alreadyLoaded = loaded;
		inventoryItemUID = new long[]
		{
			1000,
			10000000,
			20000000,
			30000000
		};
		storyMissionInProgress = false;
		missionFinished = 0;
		money = 0;
	}

	public ModSaveData()
	{
	}
}