using System;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public class ModBodyPartData
{
	public ModColor Color;
	public float Condition;
	public float Dent;
	public float Dust;
	public string Id;
	public bool isTinted;
	public string Livery;
	public float LiveryStrength;
	public bool OutsaidRustEnabled;
	public ModPaintData PaintData;
	public int PaintType;
	public int Quality;
	public bool Switched;
	public ModColor TintColor;
	public string TunedID;
	public bool Unmounted;
	public float WashFactor;
}