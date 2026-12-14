using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class SebComponent : IComponent
{
	[Bytes(1, 4)]
	public int res;

	[Bytes(2, 4)]
	public int id;

	[Bytes(2, 4)]
	public int frame;

	[Bytes(4, 4)]
	public int totalFrame;

	[Bytes(2, 4)]
	public int maxFrame;

	[Bytes(4, 1)]
	public int[] layers;

	public int layer
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
