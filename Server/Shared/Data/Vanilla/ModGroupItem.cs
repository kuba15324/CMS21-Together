using System;
using System.Collections.Generic;

namespace Server.Shared.Data.Vanilla;

[Serializable]
public class ModGroupItem
{
	public int Index;

	public bool IsNormalGroup;
	public List<ModItem> ItemList = new();
	public float Size;
	public string ID;
	public long UID;
}