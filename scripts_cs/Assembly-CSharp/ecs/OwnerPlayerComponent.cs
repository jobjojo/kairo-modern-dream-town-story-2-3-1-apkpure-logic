using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.util;

namespace ecs;

public class OwnerPlayerComponent : IComponent
{
	[NotSerialized]
	public SecureString friendId;

	[NotSerialized]
	public SecureString name;

	[NotSerialized]
	public SecureInt areaNum;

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
