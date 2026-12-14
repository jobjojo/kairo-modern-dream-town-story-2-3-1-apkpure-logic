using kairo.unity.ecs;

namespace resource;

public static class AnimationSet
{
	public const int ANIMATION_TYPE_HUMAN = 0;

	public const int ANIMATION_TYPE_MONSTER = 1;

	public const int ANIMATION_BEHAVIOR_WAIT = 0;

	public const int ANIMATION_BEHAVIOR_WALK = 1;

	public const int ANIMATION_BEHAVIOR_EQUIP_WALK = 2;

	public const int ANIMATION_BEHAVIOR_EQUIP_WAIT = 3;

	public const int ANIMATION_BEHAVIOR_ATTACK = 4;

	public const int ANIMATION_BEHAVIOR_LIFT = 5;

	public static readonly int[][] ANIMATION_SET;

	public static void ChangeAnimation(Entity entity, int behavior)
	{
	}
}
