using java.io;
using kairo.unity.ecs;

namespace ecs;

public class MapComponent : IComponent
{
	public int width;

	public int height;

	public int sizeW;

	public int sizeH;

	public int stepX;

	public int stepZ;

	public Entity[][] mapChips;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
