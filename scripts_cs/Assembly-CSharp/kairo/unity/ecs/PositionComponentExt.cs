using ecs;

namespace kairo.unity.ecs;

public static class PositionComponentExt
{
	public static void SetParent(this PositionComponent pos, Entity parent)
	{
	}

	public static void CopyPosition(this PositionComponent pos, PositionComponent componet)
	{
	}

	public static void SetOffset(this PositionComponent pos, float x = 0f, float y = 0f, float z = 0f)
	{
	}

	public static float[] GetOffset(this PositionComponent pos)
	{
		return null;
	}
}
