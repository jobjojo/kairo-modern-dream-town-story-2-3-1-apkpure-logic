using ext.util;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class RandomWalkComponent : IComponent
{
	[Bytes(2, 4)]
	public int intervalMax;

	public bool stop;

	public Rect area;

	[Bytes(2, 4)]
	public int frame;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
