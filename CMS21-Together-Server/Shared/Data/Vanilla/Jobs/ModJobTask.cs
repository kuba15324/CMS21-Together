using System;
using System.Collections.Generic;

namespace Server.Shared.Data.Vanilla.Jobs;

[Serializable]
public class ModJobTask
{
	public string type;
	public string subtype;
	public int IncreaseTuneValue;
	public int partsCount;
	public string desc = "";
	public bool easyMode;
	public int moneySpent;
	public List<ModJobPart> Parts;
	public bool Done;
}