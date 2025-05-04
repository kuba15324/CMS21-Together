using System;
using System.Collections.Generic;

namespace Server.Shared.Data.Vanilla;

[Serializable]
public class ModNewInventoryData
{
	public List<ModItem> Items = new();
	public List<ModGroupItem> GroupItems = new();
	public int lastUID;
}