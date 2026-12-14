using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class RailRemoveSystem : BaseSystem, IInitSystem, ISystem
{
	private const int MODE_PLACE = 0;

	private const int MODE_REPLACE = 1;

	private const int MODE_DESTRUCT = 2;

	private static readonly int[] REMOVABLE_MAP_CHIP_TYPES;

	private MapComponent map_;

	public void Init(World world)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnReplaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities)
	{
	}

	public void RemoveInvalidRails()
	{
	}

	private void PlaceMapChips(List<Entity> entities, int mode)
	{
	}

	private void RemoveRail(Entity e, int dir)
	{
	}
}
