using ecs;

namespace kairo.unity.ecs;

public static class MonsterComponentExt
{
	public static void ChangeState(this MonsterComponent monster, int state)
	{
	}

	public static bool IsFollow(this MonsterComponent monster)
	{
		return false;
	}
}
