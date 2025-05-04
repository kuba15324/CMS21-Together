using System;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public class ModPartData
{
	public ModColor Color;
	public float Condition;
	public float Dust;
	public bool Examined;
	public bool IsPainted;
	public ModMountObjectData MountObjectData;
	public ModPaintData PaintData;
	public ModPaintType PaintType;
	public string Path;
	public int Quality;
	public string TunedID;
	public ModTuningData TuningData;
	public bool Unmounted;
}