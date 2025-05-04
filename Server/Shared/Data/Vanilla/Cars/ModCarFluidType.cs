using System;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public enum ModCarFluidType
{
	None,
	All,
	Brake,
	EngineOil,
	EngineCoolant,
	WindscreenWash,
	PowerSteering
}