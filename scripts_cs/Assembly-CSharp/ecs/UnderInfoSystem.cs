using form;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class UnderInfoSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable
{
	public const int STATUS_BAR_WIDTH = 240;

	public const int STATUS_BAR_HEIGHT = 38;

	public const int DISP_TIME_LIMIT = 90;

	private static int blinkWait_;

	private static int oldTime_;

	private static int type_;

	private static Entity currentBuilding_;

	private static Entity currentHuman_;

	public const int TYPE_NONE = 0;

	public const int TYPE_HUMAN = 1;

	public const int TYPE_BUILDING = 2;

	internal SubForm dialog_;

	private static int frame_;

	private static int industySelect_;

	private static int charaInfoPage_;

	private Entity buttons;

	private static int infoTopY_;

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public static int GetInfoTopY()
	{
		return 0;
	}

	public static void SetInfometion(Entity target, int type)
	{
	}

	public static Entity GetCurrentBuilding()
	{
		return null;
	}

	public static Entity GetCurrentHuman()
	{
		return null;
	}

	private static void DrawPram(Graphics g, int x, int y)
	{
	}

	private static void DrawIndustry(Graphics g, int x, int y)
	{
	}

	private static void DrawNetTownGoalInfo(Graphics g, int x, int y)
	{
	}

	private static void DrawHiSpeedTime(Graphics g)
	{
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}
}
