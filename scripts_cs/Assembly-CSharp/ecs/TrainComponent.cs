using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class TrainComponent : IComponent
{
	public const int STATE_RUN = 0;

	public const int STATE_SPEED_DOWN = 1;

	public const int STATE_STOP = 2;

	public const int STATE_SPEED_UP = 3;

	[NotSerialized]
	public int index;

	[NotSerialized]
	public int state;

	[NotSerialized]
	public int frame;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
