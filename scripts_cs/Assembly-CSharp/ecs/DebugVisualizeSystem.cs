using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class DebugVisualizeSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable
{
	public const int DEBUG_DISP_ASTAR = 1;

	public const int DEBUG_DISP_NODE_COST = 2;

	public const int DEBUG_DISP_NODE_CONNECT = 4;

	public const int DEBUG_DISP_HUMAN_INFO = 8;

	public const int DEBUG_DISP_SERVER_TIME = 16;

	public const int DEBUG_DISP_NONE_BACK_BG = 32;

	public const int DEBUG_DISP_BULDING_ALPHA = 64;

	public const int DEBUG_DISP_CHIP_RECT = 128;

	public const int DEBUG_DISP_STAMINA_GAUGE = 256;

	public const int DEBUG_DISP_VEHICLE_NODE_CONNECT = 512;

	public const int DEBUG_DISP_MAP_CHIP = 1024;

	public const int DEBUG_DISP_ENTITY_INFO = 2048;

	private int mngValue_;

	private Subset humanSubset_;

	private Entity focusedEntity_;

	public void Init(World world)
	{
	}

	public void EnableDebug(int flag)
	{
	}

	public void DisableDebug(int flag)
	{
	}

	public void SwitchDebug(int flag)
	{
	}

	public bool CheckDebug(int flag)
	{
		return false;
	}

	public void Reset()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void UpdateEntityInfo()
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawHumanInfo(Graphics g)
	{
	}

	private void DrawRoute(Graphics g, Pos[] route)
	{
	}

	public void DrawNodeConnect(Graphics g)
	{
	}

	public void DrawVehicleNodeConnect(Graphics g)
	{
	}

	public void DrawNodeCost(Graphics g)
	{
	}

	private void DrawNodeInfo(Graphics g, int mode)
	{
	}

	public void DrawVisualizeSystem(Graphics g)
	{
	}

	public void DrawMapChip(Graphics g)
	{
	}

	private void DrawServerTime(Graphics g)
	{
	}

	private void DrawChipRect(Graphics g)
	{
	}

	private void DrawStaminaGauge(Graphics g)
	{
	}

	private void DrawEntityInfo(Graphics g)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	public void OnCameraClick(Vector2D<int> pos)
	{
	}
}
