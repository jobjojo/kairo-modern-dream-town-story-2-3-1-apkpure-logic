using java.io;
using kairo.unity.ecs;

namespace ecs;

public class ScaleRectComponent : IComponent
{
	public int width;

	public int height;

	public int angle;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
