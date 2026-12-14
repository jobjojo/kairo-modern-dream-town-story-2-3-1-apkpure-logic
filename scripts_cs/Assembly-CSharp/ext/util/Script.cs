namespace ext.util;

public class Script
{
	public enum Type
	{
		GameYear = 0,
		GameMonth = 1,
		GameTime = 2,
		RealYear = 3,
		RealMonth = 4,
		RealDay = 5,
		RealDayOfWeek = 6,
		PlayTime = 7,
		Money = 8,
		Daia = 9,
		Point = 10,
		EventExeced = 11,
		ResidentsNum = 12,
		Resident = 13,
		Map = 14,
		LostWayCount = 15,
		SetBuild = 16,
		BuildNum = 17,
		TownRank = 18,
		AreaOpenNum = 19,
		AreaOpen = 20,
		TrophiesNum = 21,
		Trophy = 22,
		MissionCompleteCount = 23,
		TownEventCount = 24,
		VehicleNum = 25,
		Vehicle = 26,
		AnimalNum = 27,
		Animal = 28,
		CombinationFindNum = 29,
		CombinationNum = 30,
		Combination = 31,
		JobsNum = 32,
		Job = 33,
		LandPriceRank = 34,
		ItemTypes = 35,
		Item = 36,
		FriendNum = 37,
		MultiMapCompleteCount = 38,
		Adjacent = 39,
		SavingMoneyMax = 40,
		LandPriceMax = 41,
		PopularityMax = 42,
		GoodLiveMax = 43,
		ProductPriceMax = 44,
		Talk = 45,
		Delay = 46,
		Event = 47,
		EventMsg = 48,
		Building = 49,
		MoveInReserve = 50,
		TownEvent = 51,
		CombinationInfo = 52,
		TouristPermit = 53,
		BuildingParameter = 54,
		CharaParameter = 55,
		RemovalCount = 56,
		BuildingLevel = 57,
		JobLevel = 58,
		CheckMovein = 59,
		JobChangeCount = 60,
		GetTreasureCount = 61,
		DreamComplete = 62,
		DreamClearCount = 63,
		Insudty = 64,
		PersonalNetPoint = 65,
		TotalNetPoint = 66,
		News = 67,
		MenuOpen = 68,
		NetTicket = 69,
		AreaFind = 70,
		ContestClear = 71,
		ContestWinCount = 72,
		CameraScroll = 73,
		TownBattleLose = 74,
		KairoPoint = 75,
		GetNetPoint = 76,
		InitEvent = 77,
		EmptyScript = 78,
		EventCheck = 79,
		MarriedCount = 80,
		EvolutionCount = 81,
		PassingTime = 82,
		FriendLandPriceRank = 83,
		degreeRank = 84,
		PvPTownBattleWin = 85,
		ResidentEvolution = 86,
		End = 87
	}

	public const int COMPARA_OVER_UP = 0;

	public const int COMPARA_OVER = 1;

	public const int COMPARA_UNDER = 2;

	public const int COMPARA_LESS = 3;

	public const int COMPARA_EQUAL = 4;

	public const int COMPARA_NOT_EQUAL = 5;
}
