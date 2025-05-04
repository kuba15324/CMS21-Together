using System;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public class ModMountObjectData
{
	public string ParentPath;

	public float[] Condition;

	public bool[] IsStuck;
}