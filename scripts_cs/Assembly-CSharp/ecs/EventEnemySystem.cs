using System.Collections.Generic;
using kairo.unity.ai.pathfinding;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class EventEnemySystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	public struct BuildingInfo
	{
		public int Xi;

		public int Yi;

		public int MapChipDataId;
	}

	[NotSerialized]
	private static Subset subset_;

	[NotSerialized]
	private MapComponent map_;

	public const int SCR_MOVE = 0;

	public const int SCR_MOVE_ROUTE = 1;

	public const int SCR_ROTATE = 2;

	public const int SCR_STATE = 3;

	public const int SCR_REMOVE = 4;

	public const int SCR_WAIT = 5;

	public const int SCR_ACTION = 6;

	public const int SCR_FUKIDASHI = 7;

	public const int SCR_FLAG_ON = 8;

	public const int SCR_FLAG_OFF = 9;

	public const int SCR_RETURN = 10;

	public const int SCR_CLEAR = 11;

	public const int SCR_DIR = 12;

	public const int SCR_MOTION = 13;

	public const int STATE_NORMAL = 0;

	public const int STATE_WAIT = 1;

	public const int STATE_RETURN = 2;

	public const int STATE_GO_FIRST = 3;

	public const int STATE_TRAP = 4;

	public const int FLAG_INVISIBLE = 1;

	public const int FLAG_NOT_EXE_SCRIPT = 2;

	public const int FLAG_ENJOY = 4;

	public const int FLAG_STAND_CHATTING = 8;

	[NotSerialized]
	private int frame_;

	private static List<BuildingInfo> buildingPosList_;

	private static readonly int[][] WALKING_ROAD_WAY_OFFSETS;

	public void Init(World world)
	{
	}

	public void Reset()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private bool Script(Entity ent)
	{
		return false;
	}

	public bool eventEnemyUpdate(Entity ent)
	{
		return false;
	}

	public void tryMove(Entity ent)
	{
	}

	public void CtrlSebDrawData(Entity ent)
	{
	}

	public static List<BuildingInfo> GetActiveTargetList(Entity ent)
	{
		return null;
	}

	private bool ScrMoveRoute(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrMove(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrChangeState(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrRemove(Entity ent)
	{
		return false;
	}

	private bool ScrWait(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrFukidashi(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrFlagOn(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrFlagOff(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrReturn(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrAction(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrMotion(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrClear(Entity ent)
	{
		return false;
	}

	private bool ScrDirChange(Entity ent, int[] scr)
	{
		return false;
	}

	public static bool MoveStart(Entity ent, int toXi, int toYi, int rapid, int offset)
	{
		return false;
	}

	public static Pos[] _MoveStart(int startX, int startY, int goalX, int goalY, int dir, int offset, int chipOfX, int chipOfY)
	{
		return null;
	}

	public static Pos[] _MoveStart(NodeGraph graph, int startX, int startY, int goalX, int goalY, int dir, int offset, int chipOfX, int chipOfY)
	{
		return null;
	}

	public static void ClearQueue(Entity ent)
	{
	}

	public static void ClearScript(Entity ent)
	{
	}

	public static void ClearTarget(Entity ent)
	{
	}

	public static void ForceReturn(Entity ent)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public static int GeteventEnemyCount()
	{
		return 0;
	}

	public static HashSet<Entity> GeteventEnemyListAll()
	{
		return null;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public static Entity CreateEnemy(int charaId, int xi, int yi, bool onRoad)
	{
		return null;
	}

	public static int GetTotalMoveArea(Entity entHum)
	{
		return 0;
	}

	public static Entity GetMyHome(Entity ent)
	{
		return null;
	}

	public static void HouseStart(Entity ent, int toX, int toY, bool force = false)
	{
	}

	public static HashSet<Entity> MoveFirstGoRoad(int xi, int yi)
	{
		return null;
	}
}
