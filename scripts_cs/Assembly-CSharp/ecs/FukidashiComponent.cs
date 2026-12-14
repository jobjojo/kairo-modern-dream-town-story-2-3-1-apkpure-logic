using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class FukidashiComponent : IComponent
{
	public const int TYPE_HUMAN = 0;

	public const int TYPE_MAPCHIP = 1;

	public const int FUKIDASHI_BACK_WIDTH = 72;

	public const int FUKIDASHI_BACK_HEIGHT = 21;

	public static readonly int[][] DEFUALT_OFFSET;

	public const int TYPE_ICON_TREASURE = 0;

	[Bytes(2, 4)]
	public int imageId;

	public string text;

	[Bytes(1, 4)]
	public int type;

	[Bytes(2, 4)]
	public int frame;

	[Bytes(2, 4)]
	public int frameMax;

	[Bytes(2, 4)]
	public int offX;

	[Bytes(2, 4)]
	public int offY;

	public int textColor;

	[Bytes(2, 4)]
	public int textOffX;

	[Bytes(2, 4)]
	public int textOffY;

	[Bytes(1, 4)]
	public int iconType;

	[Bytes(2, 4)]
	public int iconValue;

	public Entity parent;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
