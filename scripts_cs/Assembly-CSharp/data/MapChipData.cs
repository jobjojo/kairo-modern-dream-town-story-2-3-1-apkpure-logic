using java.io;
using kairo.unity.ecs;

namespace data;

public class MapChipData : BaseData
{
	private static int uniqueId_;

	public const int TYPE_GROUND = 0;

	public const int TYPE_WATER = 1;

	public const int TYPE_PLANT = 2;

	public const int TYPE_ORE = 3;

	public const int TYPE_LAND = 4;

	public const int TYPE_ENTRANCE = 5;

	public const int TYPE_FLOOR = 6;

	public const int TYPE_FURNITURE = 7;

	public const int TYPE_MATERIAL = 8;

	public const int TYPE_BRIDGE = 9;

	public const int TYPE_GRASS = 10;

	public const int TYPE_SAND = 11;

	public const int TYPE_ROCK = 12;

	public const int TYPE_SNOW = 13;

	public const int TYPE_VOLCANO = 14;

	public const int TYPE_SWAMP = 15;

	public const int TYPE_LAND_BORDER = 16;

	public const int TYPE_BUILDING = 17;

	public const int TYPE_FARM = 18;

	public const int TYPE_WAREHOUSE = 19;

	public const int TYPE_ROAD = 20;

	public const int TYPE_DOOR = 21;

	public const int TYPE_BARRIER = 22;

	public const int TYPE_RESERVOIR = 23;

	public const int TYPE_DANGEON = 24;

	public const int TYPE_FLAG = 25;

	public const int TYPE_VAULT = 26;

	public const int TYPE_PASTURE = 27;

	public const int TYPE_BARRIER_ENTRANCE = 28;

	public const int TYPE_TOWN_HALL = 29;

	public const int TYPE_CONSTRUCTION = 30;

	public const int TYPE_HIDE = 31;

	public const int TYPE_ROAD_WAY = 32;

	public const int TYPE_HOUSE = 33;

	public const int TYPE_OFFICE = 34;

	public const int TYPE_OBSTACLE = 35;

	public const int TYPE_INVITE = 36;

	public const int TYPE_TOURISM_PORTS = 37;

	public const int TYPE_DESTRUCT = 38;

	public const int TYPE_REPLACE = 39;

	public const int TYPE_RAILROAD = 40;

	public const int CATEGORY_ENVIRONMENT = 0;

	public const int CATEGORY_LIVING = 1;

	public const int CATEGORY_BUILDING = 2;

	public const int CATEGORY_ETC = 3;

	public const int CATEGORY_END = 4;

	public const int LISTGROUP_ENVIRONMENT = 0;

	public const int LISTGROUP_BUILDING_S = 1;

	public const int LISTGROUP_BUILDING_L = 2;

	public const int LISTGROUP_ETC = 3;

	public const int LISTGROUP_END = 4;

	public const int LAYER_BOTTOM = 0;

	public const int LAYER_MIDDLE = 1;

	public const int LAYER_TOP = 2;

	public const int ROTATION_NONE = 0;

	public const int ROTATION_2_WAY = 1;

	public const int ROTATION_4_WAY = 2;

	public const int ROTATION_ENTRANCE = 3;

	public const int CONSTRUCTION_TYPE_BUILD = 0;

	public const int CONSTRUCTION_TYPE_TREE = 1;

	public const int CONSTRUCTION_TYPE_POINT_PEOPLE = 2;

	public const int CONSTRUCTION_TYPE_POINT_NATURE = 3;

	public const int CONSTRUCTION_TYPE_POINT_SHOP = 4;

	public const int FACILITY_TYPE_RESTAURANT = 0;

	public const int FACILITY_TYPE_RECREATION = 1;

	public const int FACILITY_TYPE_VEHICLE = 2;

	public const int FACILITY_TYPE_SHOP = 3;

	public const int FACILITY_TYPE_TOURISM = 4;

	public const int FACILITY_TYPE_LANDSCAPE = 5;

	public const int FACILITY_TYPE_HOUSE = 6;

	public const int FACILITY_TYPE_OFFICE = 7;

	public const int FACILITY_TYPE_PUBLIC = 8;

	public const int FACILITY_TYPE_OTHER = 9;

	public static readonly string[] FACILITY_TEXT;

	public const int FLAG_PLACABLE = 1;

	public const int FLAG_LAND_ONLY = 2;

	public const int FLAG_WATER_ONLY = 4;

	public const int FLAG_FLOOR_ONLY = 8;

	public const int FLAG_OVERRIDABLE = 16;

	public const int FLAG_STRAIGHT_SELECT = 32;

	public const int FLAG_RANGE_SELECT = 64;

	public const int FLAG_SOIL_ONLY = 128;

	public const int FLAG_SYNC_ANIMATION = 256;

	public const int FLAG_AMBIENT_NO_EFFECT = 512;

	public const int FLAG_NO_CONSTRUCTION = 1024;

	public const int FLAG_INIT_FLOOR = 2048;

	public const int FLAG_NO_TRAFFIC = 4096;

	public const int FLAG_NO_BULING = 8192;

	public const int FLAG_AUTO_INVITE = 16384;

	public const int FLAG_HAVE_NO_LIMIT = 32768;

	public const int FLAG_DETAIL_INFO = 65536;

	public const int FLAG_ESCALATE_PRICE = 131072;

	public const int FLAG_FIRST_OPEN = 262144;

	public const int FLAG_EXSIT_NIGHT = 524288;

	public const int FLAG_NOT_DESTRUCT = 1048576;

	public const int FLAG_NET_TOWN_DISABLE = 2097152;

	public const int FLAG_GOLD_PASS = 4194304;

	public const int FLAG_EX_NET_TOWN_CHIP = 8388608;

	private static readonly int[] RESOURCES;

	public int level_;

	public int exp_;

	private int stock_;

	public const int ID_SUBWAY = 160;

	private static int maxArea_;

	public const int CHIP_MAX_LEVEL = 99;

	public int type { get; private set; }

	public int category { get; private set; }

	public int listGroup { get; private set; }

	public int facilityType { get; private set; }

	public int orderNum { get; private set; }

	public string name { get; private set; }

	public string res { get; private set; }

	public int img { get; private set; }

	public int seb { get; private set; }

	public int dataId { get; private set; }

	public int netExDataId { get; private set; }

	public int frame { get; private set; }

	public int height { get; private set; }

	public int movementCost { get; private set; }

	public int moveSpeed { get; private set; }

	public int useStamina { get; private set; }

	public int defaultHave { get; private set; }

	public int rotation { get; private set; }

	public int revImage { get; private set; }

	public int randomChip { get; private set; }

	public int constructionType { get; private set; }

	public int setCost { get; private set; }

	public int layer { get; private set; }

	public int sizeWidth { get; private set; }

	public int sizeHeight { get; private set; }

	public int unitWidth { get; private set; }

	public int unitHeight { get; private set; }

	public string text { get; private set; }

	public bool IsRoad => false;

	public bool IsRoadWay => false;

	public int maxQueue_
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public new bool Check(int bit)
	{
		return false;
	}

	public void AddExp(int add)
	{
	}

	public void LevelUp()
	{
	}

	public bool IsIndustry()
	{
		return false;
	}

	public bool IsBuildObject()
	{
		return false;
	}

	public int GetMaxDir()
	{
		return 0;
	}

	public int GetSizeW(int dir)
	{
		return 0;
	}

	public int GetSizeH(int dir)
	{
		return 0;
	}

	public bool ExsitNightImage()
	{
		return false;
	}

	public bool IsLockShopLevel()
	{
		return false;
	}

	public int CheckLockShopLevel()
	{
		return 0;
	}

	public int UnLockShopLevel()
	{
		return 0;
	}

	public int CalcShopLevelUnlockCost()
	{
		return 0;
	}

	public bool hasBuildingData()
	{
		return false;
	}

	public BuildingData getBuildingData()
	{
		return null;
	}

	public bool hasEventMapBuilData()
	{
		return false;
	}

	public EventMapBuildingData getEventMapBuilData()
	{
		return null;
	}

	public static int GetMonthlyCost(Entity entity)
	{
		return 0;
	}

	public static int GetMonthlyCost(int chipId, int level)
	{
		return 0;
	}

	public int GetProductPrice()
	{
		return 0;
	}

	public static int GetProductPrice(int chipId, int level)
	{
		return 0;
	}

	public int GetLandPrice()
	{
		return 0;
	}

	public static int GetLandPrice(int chipId, int level)
	{
		return 0;
	}

	public int GetPopValue()
	{
		return 0;
	}

	public static int GetPopValue(int chipId, int level)
	{
		return 0;
	}

	public static int GetSetCost(int chipId, int level, int count)
	{
		return 0;
	}

	public static int GetVisitTime(int chipId, int level)
	{
		return 0;
	}

	public static int GetVisitTimeOffice(int chipId, int leanVal)
	{
		return 0;
	}

	public static int GetPopularity(int chipId, int level)
	{
		return 0;
	}

	public static int GetNetTownPoint(Entity build)
	{
		return 0;
	}

	public static int CalcConstructEndMoney(int daiyaCost)
	{
		return 0;
	}

	public static int CalcLevelUpEndMoney(int daiyaCost)
	{
		return 0;
	}

	public void AddStock(int num = 1, bool destructBack = false)
	{
	}

	public void SubStock(int num = 1)
	{
	}

	public int GetStock()
	{
		return 0;
	}

	public static int GetMaxEffectArea()
	{
		return 0;
	}

	public static int GetMaxChipLevel()
	{
		return 0;
	}

	public bool IsEnableSamBuilding(int samNum)
	{
		return false;
	}

	public int GetResource()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
