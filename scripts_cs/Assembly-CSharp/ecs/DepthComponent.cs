using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class DepthComponent : IComponent
{
	[NotSerialized]
	public int depth;

	public int extra;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
