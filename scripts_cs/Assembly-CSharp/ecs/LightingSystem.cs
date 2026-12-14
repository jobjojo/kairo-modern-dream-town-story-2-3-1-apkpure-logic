using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class LightingSystem : BaseSystem, IInitSystem, ISystem, IDrawSystem, IDrawable
{
	public const int TIME_ZONE_COLOR_MAP = 0;

	public const int TIME_ZONE_COLOR_BG = 1;

	public const int TIME_ZONE_COLOR_END = 2;

	private static readonly int[][][] TIME_ZONE_COLORS;

	public int[] timeZoneColors_;

	private int[] colors_;

	static LightingSystem()
	{
	}

	public void Init(World world)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private int[] GetTimeZoneColors()
	{
		return null;
	}

	public bool IsColorChanging()
	{
		return false;
	}

	public static int GetTimeZoneMapColor(int timeZone)
	{
		return 0;
	}

	private static int[] GetTimeZoneMapColors(int timeZone)
	{
		return null;
	}
}
