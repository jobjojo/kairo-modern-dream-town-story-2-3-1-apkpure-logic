using java.io;

namespace data;

public class BuildingData : BaseData
{
	public const int EFFECT_TYPE_NONE = 0;

	public const int EFFECT_TYPE_LAND = 1;

	public const int EFFECT_TYPE_LIVE = 2;

	public const int EFFECT_TYPE_BUY = 3;

	public const int EFFECT_TYPE_POP = 4;

	public const int POINT_STUDY_FOOD = 0;

	public const int POINT_STUDY_SERVICE = 1;

	public const int POINT_STUDY_RECREATION = 2;

	public const int POINT_STUDY_CULTURE = 3;

	public const int TREASURE_TYPE_IQ = 0;

	public const int TREASURE_TYPE_LEAN = 1;

	public const int TREASURE_TYPE_CHARM = 2;

	public const int TREASURE_TYPE_TALENT = 3;

	public const int TREASURE_TYPE_MONEY = 4;

	public const int TREASURE_TYPE_MARRIAGE = 5;

	public const int TREASURE_TYPE_HOUSE_PRICE = 6;

	public const int ACTION_TYPE_NONE = 0;

	public const int ACTION_TYPE_NORMAL = 1;

	public const int ACTION_TYPE_CHAT = 2;

	public const int PRODUCTION_TYPE_IN_DOOR = 0;

	public const int PRODUCTION_TYPE_OUT_DOOR = 1;

	public const int TARGET_GENDER_MALE = 0;

	public const int TARGET_GENDER_FEMALE = 1;

	public const int TARGET_GENDER_ALL = 2;

	public const int TARGET_AGE_CHILDREN = 0;

	public const int TARGET_AGE_ADULT = 1;

	public const int TARGET_AGE_ELDERLY = 2;

	public const int TARGET_AGE_ALL = 3;

	public const int DISCOVER_TYPE_VEHICLE = 0;

	public const int DISCOVER_TYPE_ANIMAL = 1;

	public const int DISCOVER_TYPE_SHOPPING = 2;

	public const int DISCOVER_TYPE_NET_TICKET = 3;

	public const int DISCOVER_TYPE_VAL_BIG_BUY = 0;

	public const int FLAG_EVOLUTION_POINT = 1;

	public const int FLAG_JOB_POINT = 2;

	public const int FLAG_BIG_DESTRUCT = 4;

	public const int SKILL_TYPE_NONE = 0;

	public const int SKILL_TYPE_RECOVERY = 1;

	public const int SKILL_TYPE_RECOVERY_ALL = 2;

	public const int SKILL_TYPE_ATTACK_UP = 3;

	public const int SKILL_TYPE_SPEED_UP = 4;

	public const int SKILL_TYPE_ATTACK_ALL = 5;

	public const int SKILL_TYPE_STOP = 6;

	public static readonly string[] SKILL_USE_TEXTS;

	public static readonly int[] SKILL_COLORS;

	public bool newOpen_;

	public bool[] equipSlotOpen_;

	public int levelLock_;

	private static int uniqueId_;

	public bool isBigDestruct
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public int[][] effects
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public int rank { get; private set; }

	public int buyPrice { get; private set; }

	public int buyPriceMax { get; private set; }

	public int buildTerm { get; private set; }

	public int buildTermMax { get; private set; }

	public int buildCost { get; private set; }

	public int buildCostMax { get; private set; }

	public int expenses { get; private set; }

	public int expensesMax { get; private set; }

	public int landPrice { get; private set; }

	public int landPriceMax { get; private set; }

	public int popValue { get; private set; }

	public int popValueMax { get; private set; }

	public int useTime { get; private set; }

	public int useTimeMax { get; private set; }

	public int goodLive { get; private set; }

	public int partTimePrice { get; private set; }

	public int levelupVisit { get; private set; }

	public int targetGender { get; private set; }

	public int targetAge { get; private set; }

	public int itemSlotTerm { get; private set; }

	public int addPointRate { get; private set; }

	public int[] addPointStudy { get; private set; }

	public int addParamRate { get; private set; }

	public int[] addPointParam { get; private set; }

	public int treasureId { get; private set; }

	public int treasureCondType { get; private set; }

	public int treasureCondValue { get; private set; }

	public int discoverType { get; private set; }

	public int discoverId { get; private set; }

	public int discoverId2 { get; private set; }

	public int visitMax { get; private set; }

	public int visitMaxRand { get; private set; }

	public int effectArea { get; private set; }

	public int effectType1 { get; private set; }

	public int effectValue1 { get; private set; }

	public int effectType2 { get; private set; }

	public int effectValue2 { get; private set; }

	public int[] comment { get; private set; }

	public int actionType { get; private set; }

	public int productionType { get; private set; }

	public int skillType { get; private set; }

	public int skillPointType { get; private set; }

	public int skillUsePoint { get; private set; }

	public override void NewGame()
	{
	}

	public int GetNextExp(int level)
	{
		return 0;
	}

	public int GetSlotOpenCostValue(int num)
	{
		return 0;
	}

	public int GetSlotOpenCostType(int num)
	{
		return 0;
	}

	public int GetNextSlotNumber()
	{
		return 0;
	}

	public bool OpenSlot()
	{
		return false;
	}

	public int CalcSubstituteOpenCost(int num)
	{
		return 0;
	}

	public bool EnableEffect()
	{
		return false;
	}

	public static string GetTreasureCondText(int type, int value)
	{
		return null;
	}

	public int GetTreasureId()
	{
		return 0;
	}

	public int GetDestructCost(int xi, int yi)
	{
		return 0;
	}

	public int GetDestructCostType()
	{
		return 0;
	}

	public int GetDestructCostItemId()
	{
		return 0;
	}

	public int GetDestructClearType()
	{
		return 0;
	}

	public int GetDestructClearBorder(int xi, int yi)
	{
		return 0;
	}

	public int GetDestructSubstituteAmount(int xi, int yi)
	{
		return 0;
	}

	private int GetDestructBigClearBorder(int xi, int yi)
	{
		return 0;
	}

	private int GetDestructBigCost(int xi, int yi)
	{
		return 0;
	}

	public int GetBuildTerm(int level)
	{
		return 0;
	}

	public int TuorismPortArea()
	{
		return 0;
	}

	public static int GetMaxSamBuilding()
	{
		return 0;
	}

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
