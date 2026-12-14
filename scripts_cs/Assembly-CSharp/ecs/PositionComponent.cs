using java.io;
using kairo.unity.ecs;

namespace ecs;

public class PositionComponent : IComponent
{
	public float x;

	public float y;

	public float z;

	public float drawOffsetX;

	public float drawOffsetY;

	public float drawOffsetZ;

	public Entity parent;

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
