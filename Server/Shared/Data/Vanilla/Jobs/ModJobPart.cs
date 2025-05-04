using System;

namespace Server.Shared.Data.Vanilla.Jobs;

[Serializable]
public class ModJobPart
{
	public string ID;
	public string Name;
	public bool Done;
	public bool Found;
}