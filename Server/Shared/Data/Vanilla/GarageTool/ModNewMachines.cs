using System;

namespace Server.Shared.Data.Vanilla.GarageTool;

[Serializable]
public class ModNewMachines
{
	public ModGroupItem GroupOnWheelBalancer;

	public bool WheelWasBalanced;

	public ModGroupItem GroupOnTireChanger;

	public bool GroupOnTireChangerIsMounting;

	public ModGroupItem GroupOnSpringClamp;

	public bool GroupOnSpringClampIsMounting;

	public ModGroupItem GroupOnEngineStand;

	public float EngineStandAngle;

	public ModItem ItemOnBatteryCharger;

	public ModItem ItemOnBrakeLathe;
}