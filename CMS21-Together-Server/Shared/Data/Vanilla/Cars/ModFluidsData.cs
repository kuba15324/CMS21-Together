using System;
using System.Collections.Generic;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public struct ModFluidsData
{
	public ModFluidData Oil;
	public List<ModFluidData> Brake;
	public List<ModFluidData> EngineCoolant;
	public List<ModFluidData> PowerSteering;
	public List<ModFluidData> WindscreenWash;
}