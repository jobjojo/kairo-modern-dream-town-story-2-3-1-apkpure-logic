using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

[NotSerialized]
public class EventEnemyComponent : IComponent
{
	public const int ACTION_COUNT_MAX = 11;

	[Bytes(2, 4)]
	public int dataId;

	[Bytes(1, 4)]
	public int state;

	public int flag;

	public List<int[]> scripts;

	[Bytes(1, 4)]
	public int targetType_;

	[Bytes(2, 4)]
	public int targetXi_;

	[Bytes(2, 4)]
	public int targetYi_;

	[Bytes(2, 4)]
	public int targetModelId_;

	[NotSerialized]
	public Vector2D<int> myHouse;

	[Bytes(2, 4)]
	public int actionCount_;

	[Bytes(2, 4)]
	public int collisionCount_;

	[Bytes(2, 4)]
	public int noneRoute;

	public void On(int bit)
	{
	}

	public void Off(int bit)
	{
	}

	public bool Check(int bit)
	{
		return false;
	}
}
