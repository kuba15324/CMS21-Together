using System;
using System.Collections.Generic;
using Server.Shared.Data.Vanilla.Cars;

namespace Server.Shared.Data.Vanilla.GarageTool;

[Serializable]
public class ModEngineStand
{
	public ModGroupItem engineGroupItem;
	public Vector3Serializable position;
	public QuaternionSerializable rotation;
	public Dictionary<int, ModPartScript> parts = new();
}