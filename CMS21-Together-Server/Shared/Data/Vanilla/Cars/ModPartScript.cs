using System;
using System.Collections.Generic;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public class ModPartScript
{
	public string id;
	public string tunedID;
	public bool isExamined;
	public bool isPainted;
	public ModPaintData paintData;
	public int paintType;
	public ModColor color;
	public int quality;
	public float condition;
	public float dust;
	public List<string> bolts;
	public bool unmounted;
	public List<ModPartScript> unmountWith;

	public int partID;
	public int partIdNumber;
	public ModPartType type;
}