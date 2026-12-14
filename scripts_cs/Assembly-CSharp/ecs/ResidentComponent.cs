using java.io;
using kairo.unity.ecs;

namespace ecs;

public class ResidentComponent : IComponent
{
	public Entity town;

	public Entity land;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
