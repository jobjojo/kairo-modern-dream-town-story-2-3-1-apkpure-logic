using data;
using ecs;

namespace kairo.unity.ecs;

public static class BuildingComponentExt
{
	public static int GetEquipValue(this BuildingComponent building, int type, bool fix = true)
	{
		return 0;
	}

	public static bool EnableEquip(this BuildingComponent building, BuildingData builData)
	{
		return false;
	}

	public static bool AddEquip(this BuildingComponent building, int itemId)
	{
		return false;
	}

	public static bool RemoveEquip(this BuildingComponent building, int itemId)
	{
		return false;
	}

	public static void AddBounusParameter(this BuildingComponent building, int effectId, int effectVal)
	{
	}

	public static int GetBonusValue(this BuildingComponent building, int type)
	{
		return 0;
	}

	public static void DoneNetCalc(this BuildingComponent building)
	{
	}
}
