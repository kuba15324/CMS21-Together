using System;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public struct ModBonusPartsData
{
	public string[] IDs;
	public bool[] IsPainted;
	public ModCustomColor[] Color;
	public ModPaintType[] PaintType;
	public ModPaintData[] PaintData;
	public int[] IdFromConfig;
}

[Serializable]
public struct ModCustomColor
{
	private float[] Color;
}