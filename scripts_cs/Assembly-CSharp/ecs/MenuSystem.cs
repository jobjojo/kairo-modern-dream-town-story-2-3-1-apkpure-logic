using form;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class MenuSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	public const int MENU_NET_TOWN = 0;

	public const int MENU_SHOP = 1;

	public const int MENU_RESIDENT = 2;

	public const int MENU_ACTION = 3;

	public const int MENU_BUILD = 4;

	public const int MENU_MENU = 5;

	public const int MENU_TROPHY = 6;

	public const int MENU_NET_BACK = 7;

	public const int MENU_FRIEND = 8;

	public const int MENU_SYSNC = 9;

	public const int MENU_REAWRD = 10;

	public static readonly int[] MENU_STATES;

	public static readonly int[][] MENU_LIST;

	public static readonly int[][] NET_MENU_LIST;

	private static Entity[] menuList;

	private static bool drawEnable;

	internal SubForm dialog_;

	private int frame_;

	private int buildIconNum;

	private int trophyIconNum;

	private int actionIconNum;

	private int shopIconNum;

	private int netTowonComp;

	public void Init(World world)
	{
	}

	private void InitMenuState()
	{
	}

	public void ResetMenu()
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

	public static void DrawMenuOff()
	{
	}

	public static void DrawMenuOn()
	{
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}

	private void OnScreenOrientate(int orientation)
	{
	}

	private void UpdateMenuPosition()
	{
	}

	public Pos GetMenuPos(int index)
	{
		return default;
	}

	public static void SetDialog(SubForm form)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	public static void TransitionNetTown()
	{
	}
}
