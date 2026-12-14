using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class AreaGroupComponent : IComponent
{
	[Bytes(2, 4)]
	public int groupId;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
