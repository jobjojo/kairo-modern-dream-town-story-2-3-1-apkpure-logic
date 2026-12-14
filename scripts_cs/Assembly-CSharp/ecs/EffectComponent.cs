using System.Collections.Generic;
using game;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class EffectComponent : IComponent
{
	public const int TYPE_NORMAL = 0;

	public const int TYPE_DAMAGE_NUM = 1;

	public const int TYPE_TIME = 2;

	public const int TYPE_NUMBER = 3;

	public const int TYPE_YEN_NUMBER = 4;

	public const int TYPE_POINT_GET = 5;

	public const int TYPE_STATUS_UP = 6;

	public const int TYPE_JOB_POINT_UP = 7;

	public const int TYPE_FAVORABILITY = 8;

	public const int TYPE_EVO_POINT_UP = 9;

	public const int TYPE_WORKING = 10;

	public const int TYPE_TICKET_GAUGE = 11;

	public const int TYPE_STUDYING = 12;

	public const int TYPE_NET_TICKET = 13;

	[Bytes(1, 4)]
	public int type;

	public int value;

	public bool depth;

	[Bytes(2, 4)]
	public int frame;

	[Bytes(2, 4)]
	public int maxFrame;

	[Bytes(1, 4)]
	public int valueType;

	[Bytes(2, 4)]
	public int wait;

	public int value2;

	public Entity parent;

	[NotSerialized]
	public List<TownEffectPoint> townEffectPoint;

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
