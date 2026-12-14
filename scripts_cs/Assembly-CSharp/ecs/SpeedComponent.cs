using java.io;
using kairo.unity.ecs;

namespace ecs;

public class SpeedComponent : IComponent
{
	public float vx;

	public float vy;

	public float vz;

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
