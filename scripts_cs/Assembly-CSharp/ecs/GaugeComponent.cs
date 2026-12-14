using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class GaugeComponent : IComponent
{
	public const int TYPE_SATISFACTIOM = 0;

	public const int TYPE_TIME = 1;

	public const int TYPE_INVEST = 2;

	public const int TYPE_HAPPENIG_CHARA_TIME = 3;

	public const int DISP_TIME_BUFF = 15;

	public static readonly int[][] DEFUALT_OFFSET;

	[Bytes(1, 4)]
	public int gaugeType;

	public int fromPt;

	public int toPt;

	public int maxPt;

	[Bytes(2, 4)]
	public int frame;

	[Bytes(2, 4)]
	public int frameMax;

	[Bytes(2, 4)]
	public int offX;

	[Bytes(2, 4)]
	public int offY;

	public Entity parent;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
