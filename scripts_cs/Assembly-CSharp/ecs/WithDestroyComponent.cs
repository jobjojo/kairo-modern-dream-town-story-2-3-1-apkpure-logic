using java.io;
using kairo.unity.ecs;

namespace ecs;

public class WithDestroyComponent : IComponent
{
	public Entity parent;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
