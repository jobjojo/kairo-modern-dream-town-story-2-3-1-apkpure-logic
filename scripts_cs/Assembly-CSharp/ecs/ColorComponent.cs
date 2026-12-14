using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ColorComponent : IComponent
{
	[Bytes(2, 4)]
	public int r;

	[Bytes(2, 4)]
	public int g;

	[Bytes(2, 4)]
	public int b;

	[Bytes(2, 4)]
	public int a;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
