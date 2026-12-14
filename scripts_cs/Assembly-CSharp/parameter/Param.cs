namespace parameter;

public static class Param
{
	public const int PocketMoney = 0;

	public const int Rank = 1;

	public const int Energy = 2;

	public const int ActArea = 3;

	public const int Level = 4;

	public const int Animal = 5;

	public const int Vehicle = 6;

	public const int LandPrices = 7;

	public const int GoodLive = 8;

	public const int CombiNum = 9;

	public const int BuyPrice = 10;

	public const int Job = 11;

	public const int IQ = 12;

	public const int Lean = 13;

	public const int Charm = 14;

	public const int Talent = 15;

	public const int MoveSpeed = 16;

	public const int VehicleKeep = 17;

	public const int Aura = 18;

	public const int ShoppingSpree = 19;

	public const int OfficeBonus = 20;

	public const int EnergyMax = 21;

	public const int VisitYear = 22;

	public const int MonthlyProfit = 23;

	public const int YearlyProfit = 24;

	public const int VisitTotal = 25;

	public const int DiscoverCount = 26;

	public const int Prime = 27;

	public const int Popularity = 28;

	public const int ExplosiveShopping = 29;

	public const int DataId = 30;

	public static readonly string[] Names;

	public static ParamSet CreateHumanParamSet(int charaId, bool isResident)
	{
		return null;
	}

	public static ParamSet CreateBuildingParamSet(int MapChipDataId)
	{
		return null;
	}

	public static ParamSet CreateTresureParamSet(int dataId)
	{
		return null;
	}
}
