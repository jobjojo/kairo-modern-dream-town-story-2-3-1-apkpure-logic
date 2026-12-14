using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class ChipEdgeSystem : BaseSystem, IInitSystem, ISystem
{
	private MapComponent map_;

	private static readonly int[] WATER_EDGE_SIDE_LAYERS;

	private static readonly int[] WATER_EDGE_CORNER_LAYERS;

	public void Init(World world)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private int GetWaterEdgeIndex(int xi, int yi)
	{
		return 0;
	}

	private void OnDestructMapChips(List<Entity> entities)
	{
	}
}
