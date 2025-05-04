using System;

namespace Server.Shared.Data.Vanilla.Cars;

[Serializable]
public struct ModCarInfoData
{
	public int BuyPrice;
	public int Mileage;
	public ModCarFrom CarFrom;
}

[Serializable]
public enum ModCarFrom
{
	Auction,
	Barn,
	Junkyard,
	Mission,
	None,
	Order,
	Salon
}