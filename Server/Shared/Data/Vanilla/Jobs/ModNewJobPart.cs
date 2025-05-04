using System;

namespace Server.Shared.Data.Vanilla.Jobs;

[Serializable]
public class ModNewJobPart
{
	public string ID;
	public bool Done;
	public bool Found;
}