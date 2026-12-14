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
public class ChipPlaceSystem : BasePauseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	private MapComponent map_;

	private MapChipData mapChipData_;

	private readonly Vector2D<int> startLocation_;

	private readonly Vector2D<int> endLocation_;

	private int frame_;

	private Vector2D<int> orzStartLocation_;

	private int dir_;

	private static bool isRangeMode_;

	private bool isConfirmMode_;

	private static Subset construction_;

	private static int[] cacheLandPrice;

	private static BaseSystem currentSystem_;

	private Dictionary<Vector2D, int> combiNavi_;

	public const int COMBI_VALUE_ONE_REACH = 0;

	public const int COMBI_VALUE_TWO_REACH = 1;

	private SubForm dialog_;

	public const int DLG_TYPE_NON_ROAD = 100;

	public const int DLG_TYPE_DIA_USE = 200;

	public const int DLG_TYPE_SALE_KAIRO_PT = 300;

	public const int CONSUME_TYPE_NORMAL = 0;

	public const int CONSUME_TYPE_NONE = 1;

	public const int CONSUME_TYPE_DAIA = 2;

	public const int CONSUME_TYPE_INIT = 3;

	private const int RANGE_SELECT_NUM_MAX = 100;

	private static Dictionary<int, bool> checkPlaceCache_;

	public void Init(World world)
	{
	}

	public void SetUp()
	{
	}

	private int GetLastCombiId(CombinationData data, int cmb1, int cmb2)
	{
		return 0;
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void DecidePlace()
	{
	}

	private bool ConnectRoad(int x, int y, int dir)
	{
		return false;
	}

	private bool PlaceChip(int xi, int yi, int consumeCostType = 0)
	{
		return false;
	}

	public static bool PlaceChip(int xi, int yi, int dir, MapChipData mapChipData, IEnumerable<Vector2D<int>> range, bool constructStart, bool constructEnd, bool animation = true, int overrideUnitWidth = -1, int overrideUnitHeight = -1, bool gradeUp = false, int consumeCostType = 1)
	{
		return false;
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	public void CheckRoad(List<Entity> entities)
	{
	}

	private int getConnectDir(int xi, int yi)
	{
		return 0;
	}

	private void ChangePlaceDir(Entity mapChip, int dir)
	{
	}

	private bool IsNextToRoadWay(Entity chip, params int[] roadWayFrames)
	{
		return false;
	}

	private bool bitCheck(int dir, int v)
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

	public static bool CheckPlace(int xi, int yi, int dir, MapChipData mapChipData, bool constructionEnd = false, bool replace = false)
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

	private void DrawButtons(Graphics g, bool placable, bool rotatable, bool detail)
	{
	}

	private void DrawInRange(Graphics g, Action<Graphics, int, int, Entity> drawFunc)
	{
	}

	private void DrawInCells(Graphics g, IEnumerable<Vector2D<int>> cells, Action<Graphics, int, int, Entity> drawFunc)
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

	public static int[] GetMapBottomRight(MapChipData chip, int xi, int yi, int dir)
	{
		return null;
	}

	public static int GetSetCost(MapChipData chip, bool calcLandPrice = true)
	{
		return 0;
	}

	public static int GetRoadWayValidQty(MapChipData chip, List<Vector2D<int>> range)
	{
		return 0;
	}

	public void OnSystemEnabled(BaseSystem system)
	{
	}

	public void OnSystemDisabled(BaseSystem system)
	{
	}

	public Dictionary<Vector2D, int> GetCombiNaviList(MapChipData mapChipData)
	{
		return null;
	}

	public static int CalcRestCost(int price)
	{
		return 0;
	}

	public static List<Vector2D> GetRhombusArea(MapChipData chip, int dir, int effArea = -1)
	{
		return null;
	}

	private bool CanSellBuilding(MapChipData mapChipData)
	{
		return false;
	}
}
