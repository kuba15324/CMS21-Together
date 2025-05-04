using System;
using System.Collections.Generic;

namespace Server.Shared.Data.Vanilla;

[Serializable]
public struct ModNewUpgradeSystemData
{
	public string[] id;

	public List<ModBoolArrayWrapper> unlocked;

	public int points;
}

[Serializable]
public struct ModBoolArrayWrapper
{
	public bool[] element;
}