using System;
using System.Collections.Generic;

namespace Server.Shared.Data.Vanilla.Jobs;

[Serializable]
public class ModNewJobsData
{
	public List<ModNewJobWrapper> jobs = new();
	public List<ModNewJobWrapper> selectedJobs = new();
	public float nextOrderTime;
	public float orderTimer;
	public int LastUId;
	public bool CurrentMissionDone = true;
}