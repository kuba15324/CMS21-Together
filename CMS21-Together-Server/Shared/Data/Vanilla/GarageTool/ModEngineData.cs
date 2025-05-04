using System;

namespace Server.Shared.Data.Vanilla.GarageTool;

[Serializable]
public struct ModEngineData
{
	public bool isElectric;
	public float idleRpm;
	public float idleRpmTorque;
	public float idleRpmCurveBias;
	public float peakRpm;
	public float peakRpmTorque;
	public float peakRpmCurveBias;
	public float maxRpm;
	public float inertia;
	public float engineFrictionTorque;
	public float engineFrictionRotational;
	public float engineFrictionViscous;
	public float limiterTriggerRpm;
	public float tuningValue;
	public bool measured;
}