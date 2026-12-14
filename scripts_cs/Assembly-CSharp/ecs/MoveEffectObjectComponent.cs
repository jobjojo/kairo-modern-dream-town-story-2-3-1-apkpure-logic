using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class MoveEffectObjectComponent : IComponent
{
	public const int EFFECT_TYPE_CONSTRUCTION = 0;

	public const int MOVE_TYPE_PARABOLA = 0;

	[Bytes(2, 4)]
	public int startPosXi;

	[Bytes(2, 4)]
	public int startPosYi;

	[Bytes(2, 4)]
	public int endPosXi;

	[Bytes(2, 4)]
	public int endPosYi;

	[Bytes(2, 4)]
	public int nowFrame;

	[Bytes(2, 4)]
	public int endFrame;

	[Bytes(1, 4)]
	public int effectType;

	[Bytes(1, 4)]
	public int moveType;

	public Entity shadow;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
