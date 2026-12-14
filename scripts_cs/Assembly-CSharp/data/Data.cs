using kairo.unity.util;

namespace data;

public class Data
{
	private static readonly Data instance_;

	public ManualData[] manualData_;

	public TutorialData[] tutorialData_;

	public EventData[] eventData_;

	public TalkData[] talkData_;

	public EventMsgData[] eventMsgData_;

	public TalkCharaData[] talkCharaData_;

	public HintsData[] hintsData_;

	public EventMapHintPopData[] eventMapHintPopData_;

	public NoticeBoardData[] noticeBoardData_;

	public JobBingoData[] jobBingoData_;

	public HeroChangeData[] heroChangeData_;

	public NewsData[] newsData_;

	public ContestData[] contestData_;

	public HouseCommentData[] houseCommentData_;

	public DefaultNameData[] defaultNameData_;

	public JobData[] jobData_;

	public CharaData[] charaData_;

	public CharaRankData[] charaRankData_;

	public MapChipData[] mapChipData_;

	public UpgradeBuildingData[] upgradeBuildingData_;

	public BuildingData[] buildingData_;

	public VehicleData[] vehicleData_;

	public CombinationData[] combinationData_;

	public TownRankData[] townRankData_;

	public ShopData[] shopData_;

	public ItemData[] itemData_;

	public LoginBonusData[] loginBonusData_;

	public GroupAreaData[] groupAreaData_;

	public TownEventData[] townEventData_;

	public MissionData[] missionData_;

	public TrophyData[] trophyData_;

	public FukidashiData[] fukidashiData_;

	public MailWordData[] mailWordData_;

	public EventMapData[] eventMapData_;

	public EventMapSettingData[] eventMapSettingData_;

	public EventMapBuildingData[] eventMapBuildingData_;

	public EventMapObstructData[] eventMapObstructData_;

	public EventMapClothesData[] eventMapClothesData_;

	public DegreeData[] degreeData_;

	public TreasureData[] treasureData_;

	public HappeningSlotData[] happeningSlotData_;

	public AnimalData[] animalData_;

	public LandPriceRankingData[] landPriceRankingData_;

	public PvPTownBattleData[] pvPTownBattleData_;

	public LevelUpTableData[] levelUpTableData_;

	public static Data instance => null;

	public static int num => 0;

	public static ManualData[] manualData => null;

	public static TutorialData[] tutorialData => null;

	public static EventData[] eventData => null;

	public static TalkData[] talkData => null;

	public static EventMsgData[] eventMsgData => null;

	public static TalkCharaData[] talkCharaData => null;

	public static HintsData[] hintsData => null;

	public static EventMapHintPopData[] eventMapHintPopData => null;

	public static NoticeBoardData[] noticeBoardData => null;

	public static JobBingoData[] jobBingoData => null;

	public static HeroChangeData[] heroChangeData => null;

	public static NewsData[] newsData => null;

	public static ContestData[] contestData => null;

	public static HouseCommentData[] houseCommentData => null;

	public static DefaultNameData[] defaultNameData => null;

	public static JobData[] jobData => null;

	public static CharaData[] charaData => null;

	public static CharaRankData[] charaRankData => null;

	public static MapChipData[] mapChipData => null;

	public static UpgradeBuildingData[] upgradeBuildingData => null;

	public static BuildingData[] buildingData => null;

	public static VehicleData[] vehicleData => null;

	public static CombinationData[] combinationData => null;

	public static TownRankData[] townRankData => null;

	public static ShopData[] shopData => null;

	public static ItemData[] itemData => null;

	public static LoginBonusData[] loginBonusData => null;

	public static GroupAreaData[] groupAreaData => null;

	public static TownEventData[] townEventData => null;

	public static MissionData[] missionData => null;

	public static TrophyData[] trophyData => null;

	public static FukidashiData[] fukidashiData => null;

	public static MailWordData[] mailWordData => null;

	public static EventMapData[] eventMapData => null;

	public static EventMapSettingData[] eventMapSettingData => null;

	public static EventMapBuildingData[] eventMapBuildingData => null;

	public static EventMapObstructData[] eventMapObstructData => null;

	public static EventMapClothesData[] eventMapClothesData => null;

	public static DegreeData[] degreeData => null;

	public static TreasureData[] treasureData => null;

	public static HappeningSlotData[] happeningSlotData => null;

	public static AnimalData[] animalData => null;

	public static LandPriceRankingData[] landPriceRankingData => null;

	public static PvPTownBattleData[] pvPTownBattleData => null;

	public static LevelUpTableData[] levelUpTableData => null;

	static Data()
	{
	}

	private Data()
	{
	}

	public static Data GetInstance()
	{
		return null;
	}

	public void Load(byte[] data, ref int count)
	{
	}

	public void Load(JarInflater jar, ref int count)
	{
	}

	public void Load(string[][] data, ref int count)
	{
	}

	public T[] LoadData<T>(string[] data) where T : BaseData, new()
	{
		return null;
	}

	public Type[] AdjustData<Type>(Type[] dats) where Type : BaseData
	{
		return null;
	}

	public void InitAllData()
	{
	}

	public static BaseData[] GetData(int type)
	{
		return null;
	}
}
