using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class RailPlaceSystem : BaseSystem, IInitSystem, ISystem
{
	private static readonly int[] WALL_PLACE_MAP_CHIP_TYPES;

	private MapComponent map_;

	public void Init(World world)
	{
	}

	public override void OnEnabled()
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities)
	{
	}

	private void OnReplaceMapChips(List<Entity> entities)
	{
	}

	public static bool DestroyRail(Entity entity, int dir)
	{
		return false;
	}

	public static bool DestroyRail(Entity entity)
	{
		return false;
	}

	public static bool CheckChildHasRail(Entity entity, int dir)
	{
		return false;
	}

	public static Entity GetRail(Entity entity, int dir)
	{
		return null;
	}

	private bool CheckPlaceRail(Entity entity)
	{
		return false;
	}

	private void PlaceRails(Entity e, int directions, int texId, int sebId)
	{
	}

	private void PlaceRail(Entity e, int dir, int texId, int sebId)
	{
	}

	public static bool CheckRail(Entity e)
	{
		return false;
	}

	public static bool CheckRailSeb(SebComponent seb)
	{
		return false;
	}

	public static void VisualizeFences()
	{
	}

	public static void HideFences()
	{
	}
}
