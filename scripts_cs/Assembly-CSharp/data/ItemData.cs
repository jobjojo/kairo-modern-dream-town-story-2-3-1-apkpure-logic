using java.io;

namespace data;

public class ItemData : BaseData
{
	private static int uniqueId_;

	public const int CATEGORY_ITEM = 1;

	public const int CATEGORY_EQUIP = 2;

	public const int CATEGORY_GAME = 3;

	public const int CATEGORY_MONEY = 4;

	public const int CATEGORY_SPECIAL = 5;

	public const int CATEGORY_FOOD = 6;

	public const int CATEGORY_SERVICE = 7;

	public const int CATEGORY_RECREATION = 8;

	public const int CATEGORY_CULTURE = 9;

	public const int CATEGORY_NET_TICKET = 10;

	public const int CATEGORY_KAIRO_POINT = 11;

	public const int CATEGORY_LEGEND = 12;

	public const int EFFECT_TYPE_NONE = 0;

	public const int EFFECT_TYPE_STAMINA_UP = 1;

	public const int EFFECT_TYPE_IQ_UP = 2;

	public const int EFFECT_TYPE_LEAN_UP = 3;

	public const int EFFECT_TYPE_CHARM_UP = 4;

	public const int EFFECT_TYPE_TALENT_UP = 5;

	public const int EFFECT_TYPE_EQP_LAND_UP = 6;

	public const int EFFECT_TYPE_EQP_POP_UP = 7;

	public const int EFFECT_TYPE_LOT_MONEY = 8;

	public const int EFFECT_TYPE_LOT_DAIA = 9;

	public const int EFFECT_TYPE_LOT_FOOD = 10;

	public const int EFFECT_TYPE_LOT_SERVICE = 11;

	public const int EFFECT_TYPE_LOT_RECREATION = 12;

	public const int EFFECT_TYPE_LOT_CULTURE = 13;

	public const int EFFECT_TYPE_EQP_PRICE_UP = 14;

	public const int EFFECT_TYPE_EQP_USE_STAMINA_UP = 15;

	public const int EFFECT_TYPE_EQP_LIVE_UP = 16;

	public const int EFFECT_TYPE_EQP_EXP_UP = 17;

	public const int EFFECT_TYPE_EQP_PET_UP = 18;

	public const int EFFECT_TYPE_HI_SPEED = 19;

	public const int EFFECT_TYPE_POKECT_MONEY_UP = 20;

	public const int EFFECT_TYPE_DEAR_UP = 21;

	public const int EFFECT_TYPE_CHARA_RANK_UP = 22;

	public const int EFFECT_TYPE_PET_LEAVE = 23;

	public const int EFFECT_TYPE_JOB_CHANGE = 24;

	public const int EFFECT_TYPE_TOEN_RANK = 25;

	public const int EFFECT_TYPE_RESIDENT_STAMINA = 26;

	public const int EFFECT_TYPE_RESIDENT_IQ = 27;

	public const int EFFECT_TYPE_RESIDENT_LEAN = 28;

	public const int EFFECT_TYPE_RESIDENT_CHARM = 29;

	public const int EFFECT_TYPE_RESIDENT_TALENT = 30;

	public const int EFFECT_TYPE_RESTAURANT_PRICE = 31;

	public const int EFFECT_TYPE_RECREATION_PRICE = 32;

	public const int EFFECT_TYPE_VEHICLE_PRICE = 33;

	public const int EFFECT_TYPE_SHOP_PRICE = 34;

	public const int EFFECT_TYPE_TOURISM_PRICE = 35;

	public const int EFFECT_TYPE_SLARY = 36;

	public const int EFFECT_TYPE_NET_TOWN_BUILD = 37;

	public const int EFFECT_TYPE_RESIDENT_RANK = 38;

	public const int EFFECT_TYPE_MOVE_SPEED = 39;

	public const int EFFECT_TYPE_BUILDING_COST = 40;

	public const int EFFECT_TYPE_BUILDING_TIME = 41;

	public const int EFFECT_TYPE_KEEP_COST = 42;

	public const int EFFECT_TYPE_ITEM_MAX = 43;

	public const int EFFECT_TYPE_JOB_LEVEL = 44;

	public const int EFFECT_TYPE_BUILDING_LEVEL = 45;

	public const int EFFECT_TYPE_SAME_BUILDING = 46;

	public const int EFFECT_TYPE_DISEASE = 47;

	public const int EFFECT_TYPE_REPAIR_TIME = 48;

	public const int EFFECT_TYPE_BUILDING_EQUIP = 49;

	public const int EFFECT_TYPE_TOURISM_MAX = 50;

	public const int EFFECT_TYPE_DAYLY_REPLACE = 51;

	public const int EFFECT_TYPE_BUILDING_LVUP = 52;

	public const int EFFECT_TYPE_CURRENT_CONSTRUCT = 53;

	public const int EFFECT_TYPE_MOVE_SPEED_UP = 54;

	public const int POINT_STUDY_FOOD = 0;

	public const int POINT_STUDY_SERVICE = 1;

	public const int POINT_STUDY_RECREATION = 2;

	public const int POINT_STUDY_CULTURE = 3;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_LOTTERISH_IN_TOWN_BATTLE = 2;

	public const int FLAG_MULTI_SELECT = 4;

	public const int FLAG_ITEM_CREATE = 8;

	public const int FLAG_LOT_LEVEL_UP = 1;

	public const int FLAG_LOT_NEW_OPEN = 2;

	private int stock_;

	public const int MONEY_ITEM_ID = 0;

	public const int SPECIAL_ITEM_ID = 1;

	public const int FOOD_POINT_ITEM_ID = 2;

	public const int SERVICE_POINT_ITEM_ID = 3;

	public const int RECREATION_POINT_ITEM_ID = 4;

	public const int CULTURE_POINT_ITEM_ID = 5;

	public const int NET_TICKET_ITEM_ID = 6;

	public const int KAIRO_POINT_ITEM_ID = 7;

	public const int JOB_TICKET_ITEM_ID = 9;

	public const int RANK_UP_ITEM_ID = 30;

	public const int LV_UP_ITEM_ID = 33;

	public const int KAIRO_POINT_SEB_FRAME = 4;

	public const int TYPE_EQUIP = 0;

	public const int TYPE_STOCK_RECOVERY = 1;

	public const int TYPE_STOCK_RECOVERY_ALL = 2;

	public const int TYPE_RECOMMENDED = 3;

	public const int TYPE_STOCK_INFINITY = 4;

	public const int TYPE_SATISFACTION_UP = 5;

	public const int TYPE_CHIP_MODEL_LEVEL_UP = 6;

	public const int TYPE_CUSTOMER_LEVEL_UP = 7;

	public const int TYPE_TRAIN_GET = 8;

	public const int TYPE_CHIP_MODEL_GET = 9;

	public const int TYPE_COIN_GET = 10;

	public const int TYPE_MONEY_GET = 11;

	public const int TYPE_COIN = 12;

	public const int TYPE_AD_ON = 13;

	public const int TYPE_REVIEW = 14;

	public const int TYPE_POINT_GET = 15;

	public const int TYPE_SHARE = 16;

	public const int TYPE_TWITTER = 17;

	public const int TYPE_FEVER = 18;

	public string name { get; private set; }

	public int category { get; private set; }

	public int resNum { get; private set; }

	public int itemRank { get; private set; }

	public int effectType { get; private set; }

	public int effectValue { get; private set; }

	public int effectValueMax { get; private set; }

	public int createRank { get; private set; }

	public int createTime { get; private set; }

	public int[] createPoint { get; private set; }

	public int lotFlag { get; private set; }

	public string text { get; private set; }

	public string exeText { get; private set; }

	public string name_ => null;

	public int category_ => 0;

	public int type_ => 0;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public override void Find(bool isNew = true)
	{
	}

	public bool AddStock(int num)
	{
		return false;
	}

	public void SubStock(int num)
	{
	}

	public int GetStock()
	{
		return 0;
	}

	public int GetPrice()
	{
		return 0;
	}

	public bool IsStudyPoint()
	{
		return false;
	}

	public int GetStudyPointNum()
	{
		return 0;
	}

	public static int GetStudyPointId(int num)
	{
		return 0;
	}

	public static int CalcSubstituteAmount(int value)
	{
		return 0;
	}

	public string GetUnitName()
	{
		return null;
	}

	public int GetParamUpCharaStatusKey()
	{
		return 0;
	}

	public static int GetMaxHaveCount()
	{
		return 0;
	}

	public string GetItemText()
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
