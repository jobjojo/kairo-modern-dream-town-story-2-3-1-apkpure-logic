using data;
using ecs;

namespace kairo.unity.ecs;

public static class ConstructionComponentExtension
{
	public static MapChipData GetData(this ConstructionComponent source)
	{
		return null;
	}

	public static void CreateConstructionProduction(this ConstructionComponent source, Entity e)
	{
	}

	public static long GetRestTime(this ConstructionComponent source)
	{
		return 0L;
	}

	public static long GetRestPoint(this ConstructionComponent source)
	{
		return 0L;
	}
}
