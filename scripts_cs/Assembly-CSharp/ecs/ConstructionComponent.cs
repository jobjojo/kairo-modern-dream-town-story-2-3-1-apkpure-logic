using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class ConstructionComponent : IComponent
{
	public const int CONSTRUCTION_BUILD_TYPE_TIME = 0;

	public const int CONSTRUCTION_BUILD_TYPE_POINT = 1;

	[Bytes(2, 4)]
	public int mapChipDataId;

	[Bytes(1, 4)]
	public int dir;

	public List<Vector2D<int>> range;

	public List<int> oldMapChipDataIds;

	[Bytes(1, 4)]
	public int buildType;

	public int prodctionFrame;

	public long passingValue;

	public long startValue;

	public long endValue;

	[Bytes(2, 4)]
	public int sebId;

	[Bytes(1, 4)]
	public int sebRes;

	[Bytes(2, 4)]
	public int sebFrame;

	[Bytes(1, 4)]
	public int sebLayer;

	[Bytes(1, 4)]
	public int overrideUnitWidth;

	[Bytes(1, 4)]
	public int overrideUnitHeight;

	public bool gradeUp;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
