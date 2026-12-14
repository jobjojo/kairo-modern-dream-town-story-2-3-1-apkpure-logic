using kairo.unity.ai.pathfinding;
using kairo.unity.ecs;

namespace ai.pathfinding;

public class MapChipNodeGraph : NodeGraph
{
	public const int TYPE_HUMAN = 0;

	public const int TYPE_VEHICLE = 1;

	private const int ROAD_WAY_CONNECTION_WITDH = 8;

	private static readonly int[][] ROAD_WAY_CONNECTIONS;

	private World world_;

	private int type_;

	public MapChipNodeGraph(int id, int width, int height, World world, int type)
		: base(0, 0, 0)
	{
	}

	protected override bool CanConnectNode(Node node, int dir = -1)
	{
		return false;
	}

	public override void UpdateNodeCost(int xi, int yi, bool updateConnection = true)
	{
	}

	private Entity GetMapChipEntity(int xi, int yi)
	{
		return null;
	}

	private int GetMapChipCost(int mapChipDataId)
	{
		return 0;
	}
}
