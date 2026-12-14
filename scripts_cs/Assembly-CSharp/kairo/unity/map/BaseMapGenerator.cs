namespace kairo.unity.map;

public abstract class BaseMapGenerator : IMapGenerator
{
	protected const int TYPE_WATER = 0;

	protected const int TYPE_GROUND = 1;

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

	protected static readonly int[][] DIRECT;

	public abstract Map Generate(int width, int height, bool skipSavedData);
}
