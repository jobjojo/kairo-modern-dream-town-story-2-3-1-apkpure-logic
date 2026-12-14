using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ModifyAnimationComponent : IComponent
{
	public enum Type
	{
		Non = 0,
		Pop = 1,
		Swing = 2,
		Fold = 3,
		Blink = 4,
		Shrink = 5,
		FadeShift = 6,
		SpinUpOut = 7,
		Bound = 8,
		FadeOut = 9,
		FadeIn = 10,
		Shake = 11
	}

	[Bytes(1, 4)]
	public Type type;

	public float x;

	public float y;

	public float z;

	public float scaleX;

	public float scaleY;

	[Bytes(2, 4)]
	public int angle;

	[Bytes(2, 4)]
	public int alpha;

	[Bytes(2, 4)]
	public int frame;

	[Bytes(2, 4)]
	public int maxFrame;

	[Bytes(1, 4)]
	public int anchor;

	public bool destroy;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
