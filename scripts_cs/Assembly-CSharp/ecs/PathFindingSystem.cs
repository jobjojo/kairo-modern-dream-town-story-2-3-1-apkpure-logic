using System.Collections.Generic;
using kairo.unity.ai.pathfinding;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

[NotSerialized]
public class PathFindingSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private static NodeGraph graph_;

	private static NodeGraph vehicleGraph_;

	private Queue<Entity> entityQueue_;

	private static Dictionary<long, Node[]> pathCacheTable_;

	public static Node[] FindPath(int startXi, int startYi, int goalXi, int goalYi, bool through = false)
	{
		return null;
	}

	public static Node[] FindPath(NodeGraph graph, int startXi, int startYi, int goalXi, int goalYi, bool through = false)
	{
		return null;
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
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

	private void OnDestructedMapChips(IEnumerable<Vector2D<int>> range)
	{
	}

	public static NodeGraph GetNodeGraph()
	{
		return null;
	}

	public static NodeGraph GetVehicleNodeGraph()
	{
		return null;
	}

	private static void ClearPathCache()
	{
	}
}
