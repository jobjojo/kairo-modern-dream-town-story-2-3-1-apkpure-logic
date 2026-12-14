using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class SpecialItemSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	public const int SP_EFFECT_TOEN_RANK = 0;

	public const int SP_EFFECT_RESIDENT_STAMINA = 1;

	public const int SP_EFFECT_RESIDENT_IQ = 2;

	public const int SP_EFFECT_RESIDENT_LEAN = 3;

	public const int SP_EFFECT_RESIDENT_CHARM = 4;

	public const int SP_EFFECT_RESIDENT_TALENT = 5;

	public const int SP_EFFECT_RESTAURANT_PRICE = 6;

	public const int SP_EFFECT_RECREATION_PRICE = 7;

	public const int SP_EFFECT_VEHICLE_PRICE = 8;

	public const int SP_EFFECT_SHOP_PRICE = 9;

	public const int SP_EFFECT_TOURISM_PRICE = 10;

	public const int SP_EFFECT_SLARY = 11;

	public const int SP_EFFECT_NET_TOWN_BUILD = 12;

	public const int SP_EFFECT_RESIDENT_RANK = 13;

	public const int SP_EFFECT_MOVE_SPEED = 14;

	public const int SP_EFFECT_BUILDING_COST = 15;

	public const int SP_EFFECT_BUILDING_TIME = 16;

	public const int SP_EFFECT_KEEP_COST = 17;

	public const int SP_EFFECT_ITEM_MAX = 18;

	public const int SP_EFFECT_JOB_LEVEL = 19;

	public const int SP_EFFECT_BUILDING_LEVEL = 20;

	public const int SP_EFFECT_SAME_BUILDING = 21;

	public const int SP_EFFECT_DISEASE = 22;

	public const int SP_EFFECT_REPAIR_TIME = 23;

	public const int SP_EFFECT_BUILDING_EQUIP = 24;

	public const int SP_EFFECT_TOURISM_MAX = 25;

	public const int SP_EFFECT_DAYLY_REPLACE = 26;

	public const int SP_EFFECT_CURRENT_CONSTRUCT = 27;

	private static int[] effectList_;

	private int loopCounter_;

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public static int GetSpEffect(int type)
	{
		return 0;
	}

	public static int GetSpEffectParam(int status)
	{
		return 0;
	}

	public static int GetSpEffectPrice(int facilityType)
	{
		return 0;
	}

	public static void ResetEffectList(int itemType)
	{
	}

	private static int GetItemCategory(int type)
	{
		return 0;
	}

	private static int GetSpecialEffect(int type)
	{
		return 0;
	}
}
