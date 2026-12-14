using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class MonsterComponent : IComponent
{
	public const int STATE_FOLLOW = 0;

	public const int STATE_STAY_HOME = 1;

	[Bytes(2, 4)]
	public int dataId;

	[Bytes(1, 4)]
	public int state;

	public Entity parent;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
