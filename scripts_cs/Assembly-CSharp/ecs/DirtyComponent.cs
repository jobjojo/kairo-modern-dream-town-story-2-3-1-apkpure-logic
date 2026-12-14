using java.io;
using kairo.unity.ecs;

namespace ecs;

public class DirtyComponent : IComponent
{
	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
