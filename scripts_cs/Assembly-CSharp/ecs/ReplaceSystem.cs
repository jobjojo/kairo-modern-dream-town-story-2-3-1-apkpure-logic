using System;
using System.Collections.Generic;
using data;
using form;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;
using util;

namespace ecs;

[NotSerialized]
public class ReplaceSystem : BasePauseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	private MapComponent map_;

	private MapChipData mapChipData_;

	private readonly Vector2D<int> startLocation_;

	private readonly Vector2D<int> endLocation_;

	private MapChipData mapChipData2_;

	private readonly Vector2D<int> startLocation2_;

	private readonly Vector2D<int> endLocation2_;

	private int dir_;

	private int dir2_;

	private int srcDir_;

	private int frame_;

	private int state_;

	public const int STATE_FIRST_SELECT = 0;

	public const int STATE_SECOND_SELECT = 1;

	private SubForm dialog_;

	private static int[][] cacheLandPrice;

	private Dictionary<Vector2D, int> combiNavi_;

	public int state => 0;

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

	private bool ReplaceChip()
	{
		return false;
	}

	public bool ReplaceChip(IEnumerable<Vector2D<int>> range, bool constructStart, bool constructEnd)
	{
		return false;
	}

	private void LevelTheLand(int xi, int yi, List<Vector2D<int>> range)
	{
	}

	private void ReplaceChip(Entity srcChip, int xi, int yi, float y, int dir, Entity owner = null)
	{
	}

	public bool CheckPlace(int xi, int yi)
	{
		return false;
	}

	public bool CheckPlace(int xi, int yi, int dir, MapChipData mapChipData, bool firstSelect = false)
	{
		return false;
	}

	public bool CheckReplaceSource(int xi, int yi, MapChipData srcMapChipData)
	{
		return false;
	}

	public bool CheckReplaceDestination(int xi, int yi, int dir, MapChipData srcMapChipData)
	{
		return false;
	}

	private bool CheckReplace()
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

	private void DrawButtons(Graphics g, bool placable, bool rotatable)
	{
	}

	private IEnumerable<Vector2D<int>> GetRange(Vector2D<int> location, MapChipData chip, int dir)
	{
		return null;
	}

	private IEnumerable<Vector2D<int>> GetRange()
	{
		return null;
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

	private void DrawInRange(Graphics g, Action<Graphics, int, int, Entity, int, int> drawFunc)
	{
	}

	private void DrawInRange(Graphics g, int xi, int yi, int dir, MapChipData mapchip, Action<Graphics, int, int, Entity, int, int> drawFunc)
	{
	}

	private void DrawInCells(Graphics g, IEnumerable<Vector2D<int>> cells, Action<Graphics, int, int, Entity, int, int> drawFunc)
	{
	}

	private Vector2D<int> GetEndLocation()
	{
		return null;
	}

	private void SetMapChipData(MapChipData data)
	{
	}

	private MapChipData GetMapChipData()
	{
		return null;
	}

	private int GetMapChipDir()
	{
		return 0;
	}

	private static bool EnableReplaceObjectFrom(MapChipData chip)
	{
		return false;
	}

	private static bool EnableReplaceObjectTo(MapChipData chip)
	{
		return false;
	}

	public int GetReplaceCost(MapChipData chipData)
	{
		return 0;
	}

	public static int CalcRestCost(int price)
	{
		return 0;
	}
}
