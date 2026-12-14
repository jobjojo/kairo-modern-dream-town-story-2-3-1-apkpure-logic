using System.Collections.Generic;
using ext.util;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.map;
using kairo.unity.math;

namespace ecs;

[NotSerialized]
public class MapSystem : BaseSystem, IInitSystem, ISystem
{
	public const int STEP_X = 24;

	public const int STEP_Y = 24;

	public const int SIZE_W = 48;

	public const int SIZE_H = 23;

	protected const int TYPE_GROUND = 0;

	protected const int TYPE_WATER = 1;

	protected const int TYPE_GRASS = 2;

	protected const int TYPE_ROAD = 3;

	protected const int TYPE_SAND = 4;

	protected const int TYPE_ROCK = 5;

	protected const int TYPE_VOLCANO = 6;

	protected const int TYPE_SNOW = 7;

	protected const int TYPE_SWAMP = 8;

	protected const int TYPE_SNOW_SOIL = 9;

	protected const int TYPE_DESERT_SOIL = 10;

	protected const int TYPE_VOLCANO_SOIL = 11;

	protected const int TYPE_ROCKY_SOIL = 12;

	protected const int TYPE_SWAMP_SOIL = 13;

	protected const int TYPE_GRASSLAND_SOIL = 14;

	protected static readonly int[][][] TEXTURES;

	private static readonly int[] SIDE_IMGS;

	private static readonly int[] WATER_EDGE_SIDE_LAYERS;

	private static readonly int[] WATER_EDGE_CORNER_LAYERS;

	public static readonly int[][] DIRECT;

	private Subset subset_;

	private MapComponent map_;

	private static int[] isometricToCellLocation_tmp;

	private static int[] cellLocation_tmp;

	private int width => 0;

	private int height => 0;

	public static bool ChangeMapChip(MapComponent map, int xi, int yi, int dataId)
	{
		return false;
	}

	public static void DestroyChildren(MapComponent map, int xi, int yi)
	{
	}

	public static void DestroyChildren(Entity parent)
	{
	}

	public static void RemoveChildren(IEnumerable<Vector2D<int>> range)
	{
	}

	public static void RemoveChild(MapComponent map, Entity parent, Entity child)
	{
	}

	public static Entity GetMapChip(int xi, int yi, bool getBuilding = true)
	{
		return null;
	}

	public static Entity GetMapChip(Vector2D<int> loc, bool getBuilding = true)
	{
		return null;
	}

	public static Entity GetMapChipBuild(int xi, int yi)
	{
		return null;
	}

	public static Entity GetMapChipBuild(Vector2D<int> loc)
	{
		return null;
	}

	public static Entity GetMapChipBuild(MapComponent map, int xi, int yi)
	{
		return null;
	}

	public static Entity GetMapChipTypeOf(int xi, int yi, int type)
	{
		return null;
	}

	public static Entity GetMapChipConstruction(MapComponent map, int xi, int yi)
	{
		return null;
	}

	public static Entity GetMapChip(int xi, int yi)
	{
		return null;
	}

	public static Entity GetMapChip(MapComponent map, int xi, int yi, bool getBuild = true)
	{
		return null;
	}

	public static Vector2D<int> GetRandomLocation(MapComponent map, int xi, int yi, int radius)
	{
		return null;
	}

	public static Vector2D<int> GetRandomLocation(MapComponent map, Rect rect)
	{
		return null;
	}

	public static Vector2D<int> GetRandomLocation(MapComponent map, int xi, int yi, int width, int height)
	{
		return null;
	}

	public static Vector2D<int> GetRandomLocationInRadius(MapComponent map, int xi, int yi, int radius)
	{
		return null;
	}

	public static Entity SearchMapChip(int xi, int yi, int width, int height, int dataId)
	{
		return null;
	}

	public static void SetMapChip(MapComponent map, int xi, int yi, Entity mapChip)
	{
	}

	public static Entity GetNeighborMapChip(MapComponent map, int xi, int yi, int dir)
	{
		return null;
	}

	public static bool CheckLocationInRange(MapComponent map, int xi, int yi, int width = 1, int height = 1)
	{
		return false;
	}

	public static int[] IsometricToCellLocation(MapComponent map, float x, float y)
	{
		return null;
	}

	public static int[] GetCellLocation(MapComponent map, float x, float z)
	{
		return null;
	}

	public static int GetHeight(Entity mapChip)
	{
		return 0;
	}

	public static bool HasMaterial(Vector2D<int> loc)
	{
		return false;
	}

	public static bool IsTerritory(Vector2D<int> loc)
	{
		return false;
	}

	public void Init(World world)
	{
	}

	private void CreateMap(CellularAutomatonMapGenerator mg)
	{
	}

	public void ResetMap(World world, bool litingBuilding)
	{
	}

	private int GetWaterEdgeIndex(int xi, int yi, int[][][] chips)
	{
		return 0;
	}

	public static int[] GetEntrancePos(Entity e, bool random = false, bool tourism = false)
	{
		return null;
	}

	public static int GetEntranceDir(Entity e)
	{
		return 0;
	}

	private static int GetEntranceDir(int seblayer)
	{
		return 0;
	}

	public static int GetDirSebLayer(int dir)
	{
		return 0;
	}

	public static int GetDirImgId(int dataId, int dir)
	{
		return 0;
	}

	public override void OnBeforeDeserialize()
	{
	}
}
