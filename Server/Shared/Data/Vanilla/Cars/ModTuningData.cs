using System;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public class ModTuningData
{
	public bool IsTuned;
	public short[] Values;
	public float TuningValue;
}