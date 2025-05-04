using System;
using System.Collections.Generic;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public class ModCarPart
{
	public int carPartID;

	public string name = string.Empty;
	public bool switched;
	public bool inprogress;
	public float condition;
	public bool unmounted;
	public string tunedID = string.Empty;
	public bool isTinted;
	public ModColor TintColor;
	public ModColor colors;
	public int paintType;
	public ModPaintData paintData;
	public float conditionStructure;
	public float conditionPaint;
	public string livery;
	public float liveryStrength;
	public bool outsaidRustEnabled;
	public float dent;
	public string additionalString;
	public List<ModCarPart> connectedParts = new();
	public int quality;
	public float Dust;
	public float washFactor;
}