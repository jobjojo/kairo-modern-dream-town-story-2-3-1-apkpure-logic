using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class AnimationComponent : IComponent
{
	public bool animeStop;

	public bool loopStop;

	[Bytes(2, 4)]
	public int startSebFrame;

	[Bytes(2, 4)]
	public int endSebFrame;

	[Bytes(2, 4)]
	public int animeSpeed;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
