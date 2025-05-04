using System;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public class ModCarFluid
{
	public ModCarFluidType FluidType;
	public int ID;
	public bool HasReservoir;
}