using System;
using System.Collections.Generic;
using data;
using form;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class DestructSystem : BasePauseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	private MapComponent map_;

	private MapChipData mapChipData_;

	private readonly Vector2D<int> startLocation_;

	private readonly Vector2D<int> endLocation_;

	private readonly Vector2D<int> orzStartLocation_;

	private int frame_;

	private int dir_;

	private bool isRangeMode_;

	private SubForm dialog_;

	public const int DLG_TYPE_USE_DIA = 1;

	public const int DLG_TYPE_REMOVAL_CONF = 100;

	public const int DLG_TYPE_PORT_DESTRUCT = 200;

	public const int DLG_TYPE_BIG_REMOVAL = 999;

	public static List<Entity> tmpRemoveResident_;

	public bool isRangeMode => false;

	public void Init(World world)
	{
	}

	public void SetUp()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void ReserveRemoveResident(int xi, int yi)
	{
	}

	private bool DestructChip(int xi, int yi, bool isRangeMode = false)
	{
		return false;
	}

	public static bool DestructChip(int xi, int yi, int dir, MapChipData mapChipData, IEnumerable<Vector2D<int>> range, bool constructStart, bool constructEnd, int baseChip = 0, bool init = false, bool playSe = true, bool smoke = true, bool gradeUp = false, bool isRangeMode = false)
	{
		return false;
	}

	private bool CheckPlace(IEnumerable<Vector2D<int>> range)
	{
		return false;
	}

	private bool CheckPlace(Vector2D<int> loc)
	{
		return false;
	}

	public bool CheckPlace(int xi, int yi)
	{
		return false;
	}

	private static bool CheckPlace(Vector2D<int> loc, int dir, MapChipData mapChipData)
	{
		return false;
	}

	public static bool CheckPlace(int xi, int yi, int dir, MapChipData mapChipData)
	{
		return false;
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawButtons(Graphics g, bool destructable)
	{
	}

	private IEnumerable<Vector2D<int>> GetRange()
	{
		return null;
	}

	public void SetMapChipData(MapChipData mapChipData)
	{
	}

	private void OnCameraTouch(Vector2D<int> pos)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	public MapChipData GetMapChipData()
	{
		return null;
	}

	private void DrawInRange(Graphics g, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private void DrawInCells(Graphics g, IEnumerable<Vector2D<int>> cells, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	public static int CalcRestCost(int price)
	{
		return 0;
	}

	public static int GetDestructCost(MapChipData chipData)
	{
		return 0;
	}
}
