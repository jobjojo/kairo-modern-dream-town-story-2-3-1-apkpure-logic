using System.Collections.Generic;
using java.io;
using kairo.unity.ai.pathfinding;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

public class HumanSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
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
	private static Subset builing_;

	[NotSerialized]
	private MapComponent map_;

	[NotSerialized]
	private List<Entity> walkers_;

	public int[] parameterHighScore_;

	[NotSerialized]
	public static bool isNoTermUpgrade_;

	public const int SCR_MOVE = 0;

	public const int SCR_MOVE_ROUTE = 2;

	public const int SCR_ROTATE = 4;

	public const int SCR_STATE = 5;

	public const int SCR_REMOVE = 6;

	public const int SCR_WAIT = 7;

	public const int SCR_ACTION = 8;

	public const int SCR_FUKIDASHI = 9;

	public const int SCR_QUEUE = 10;

	public const int SCR_FLAG_ON = 11;

	public const int SCR_FLAG_OFF = 12;

	public const int SCR_RETURN = 13;

	public const int SCR_VISIT_ACITON = 14;

	public const int SCR_RETURN_QUEUE = 15;

	public const int SCR_ON_VEHICLE = 16;

	public const int SCR_OFF_VEHICLE = 17;

	public const int SCR_CLEAR = 18;

	public const int SCR_QUEUE_RM = 19;

	public const int SCR_DIR = 20;

	public const int SCR_MOTION = 21;

	public const int SCR_RETURN_ONE = 22;

	public const int SCR_STAND_CHATTING = 23;

	public const int SCR_ANIMATION = 24;

	public const int SCR_MEET = 25;

	public const int SCR_RENDEZVOUS = 26;

	public const int SCR_LEAVE = 27;

	public const int STATE_NORMAL = 0;

	public const int STATE_VISIT = 1;

	public const int STATE_HOME = 2;

	public const int STATE_NO_WAY = 5;

	public const int STATE_ON_OFF_VEHICLE = 6;

	public const int STATE_VEHICLE = 7;

	public const int STATE_SLLEP = 8;

	public const int STATE_FOLLOW = 9;

	public const int STATE_DAMAGE = 10;

	public static readonly string[] STATE_NAMES;

	public const int FLAG_STAIR = 1;

	public const int FLAG_EXIT = 2;

	public const int FLAG_RIDE_TO_TRAIN = 4;

	public const int FLAG_INVISIBLE = 8;

	public const int FLAG_ENTER = 16;

	public const int FLAG_TRAIN_RETURN = 32;

	public const int FLAG_EXIT_WICKET = 64;

	public const int FLAG_SATISFIED = 128;

	public const int FLAG_EXTRA = 256;

	public const int FLAG_SEASON_EVENT = 512;

	public const int FLAG_TIME_OUT = 1024;

	public const int FLAG_SLOW = 2048;

	public const int FLAG_STAIR_UP = 4096;

	public const int FLAG_STAIR_DOWN = 8192;

	public const int FLAG_ESCALATOR = 16384;

	public const int FLAG_DRAW_CUT = 32768;

	public const int FLAG_NOT_EXE_SCRIPT = 65536;

	public const int FLAG_FACE_ONLY = 131072;

	public const int FLAG_TOURISM = 262144;

	public const int FLAG_CARRY = 524288;

	public const int FLAG_ENJOY = 1048576;

	public const int FLAG_STAND_CHATTING = 2097152;

	public const int FLAG_NET_TOURISM_APPER = 4194304;

	public const int FLAG_SURPRISED = 8388608;

	public const int FLAG_ANIME_MOTION = 16777216;

	public const int FLAG_NO_APEEAR_BUILDING = 33554432;

	public const int RETURN_REASON_TIME_OUT = 0;

	public const int RETURN_REASON_HP = 1;

	public const int RETURN_REASON_MONEY = 2;

	public const int RETURN_REASON_FACILITY = 3;

	public const int RETURN_REASON_GO_HOME = 4;

	public const int RETURN_REASON_UNKNOWN = 5;

	public const int MOTION_TYPE_ENJOY = 0;

	public const int MOTION_TYPE_SAD = 1;

	public const int MOTION_TYPE_ATTACK = 2;

	public const int AURA_STEP_VALUE = 100;

	public const int AURA_MAX = 400;

	[NotSerialized]
	private int frame_;

	[NotSerialized]
	private int getPointConnect;

	[NotSerialized]
	private static int errLine_;

	[NotSerialized]
	private List<int> officeIndices_;

	[NotSerialized]
	private int checkingCanGoSomeWhereCount_;

	private static List<BuildingInfo> buildingPosList_;

	private const float VEHICLE_ON_SPEED = 0.4f;

	private static readonly int[][] WALKING_ROAD_WAY_OFFSETS;

	[NotSerialized]
	private static bool insufficiency_;

	private static List<int> anyVehicleList_;

	private static List<int> roadVehicleList_;

	public const int DEAR_KEY_HOUSE_X = 0;

	public const int DEAR_KEY_HOUSE_Y = 1;

	public const int DEAR_KEY_DATA_ID = 2;

	public List<Entity> walkers => null;

	public int maxCheckingCanGoSomeWhereCountPerFrame { get; set; }

	public void Init(World world)
	{
	}

	private void OnPlaceMapChips(List<Entity> e)
	{
	}

	private void OnReplaceMapChips(List<Entity> e)
	{
	}

	private void OnDestructMapChips(List<Entity> e)
	{
	}

	private void OnDestructedMapChips(IEnumerable<Vector2D<int>> e)
	{
	}

	private void ResetBuildingQueue()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void PatchUpdate(Entity e)
	{
	}

	private bool Script(Entity ent)
	{
		return false;
	}

	public bool HumanUpdate(Entity ent)
	{
		return false;
	}

	private void UpdateBuildingQueue(Entity ent)
	{
	}

	private void EnqueueBuildingsRandomly(HumanComponent human, IReadOnlyList<BuildingInfo> buildings)
	{
	}

	public void StartFromHouseIfCanGo(Entity ent)
	{
	}

	public void CtrlSebDrawData(Entity ent)
	{
	}

	public static void CorrectionVehiclePos(Entity ent, int vehicleId, int dir)
	{
	}

	public static void CreateActiveTargetListCache(Entity ent)
	{
	}

	public static List<BuildingInfo> GetActiveTargetList(Entity ent, int routCount, ref int cause)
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

	private bool ScrRotate(Entity ent, int[] scr)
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

	private bool ScrQueue(Entity ent, int[] scr)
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

	private bool ScrReturnOne(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrStandChatting(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrAnimation(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrMeet(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrReturnQueue(Entity ent)
	{
		return false;
	}

	private bool ScrClear(Entity ent)
	{
		return false;
	}

	private bool ScrQueueRemove(Entity ent)
	{
		return false;
	}

	private bool ScrDirChange(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrOnVehicle(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrOffVehicle(Entity ent, int[] scr)
	{
		return false;
	}

	private bool OnOffVehicle(Entity ent, int[] scr, int type)
	{
		return false;
	}

	private bool ScrRendezvous(Entity ent, int[] scr)
	{
		return false;
	}

	private bool ScrLeave(Entity ent, int[] scr)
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

	public static void ReturnQueue(Entity ent, bool timeout)
	{
	}

	public static void ForceReturn(Entity ent)
	{
	}

	private int GetReturnReason()
	{
		return 0;
	}

	public void Pause(bool pauseStatus)
	{
	}

	public static int GetHumanCount()
	{
		return 0;
	}

	public static List<Entity> GetHumanList()
	{
		return null;
	}

	public static IEnumerable<Entity> EnumerateHumans()
	{
		return null;
	}

	public static HashSet<Entity> GetHumanListAll()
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

	public static Entity CreateHuman(int charaId, int xi, int yi, bool init = false)
	{
		return null;
	}

	public static HashSet<int> LotteryHumanList(int goodLive, int LandPrice, HashSet<int> attendHuman = null)
	{
		return null;
	}

	public static bool IsLotteryInsufficiency()
	{
		return false;
	}

	public static int LotteryHuman(Entity eInviteChip)
	{
		return 0;
	}

	public static int[] GetTownJobCount()
	{
		return null;
	}

	public static void LotteryVehicle(Entity ent, int movelength)
	{
	}

	public static int GetTotalStatus(Entity entHum, bool jobOnly = false)
	{
		return 0;
	}

	public static int[] GetPrimaryStatusList(Entity entHum, bool jobOnly = false)
	{
		return null;
	}

	public static int GetStatus(Entity entHum, int status, int calcAdd = 0, bool calcTownEvent = true)
	{
		return 0;
	}

	public static int GetJobStatus(Entity entHum, int status, int calcAdd = 0)
	{
		return 0;
	}

	public static void UpdateStatus(Entity entHum, int status, int addVal)
	{
	}

	public static void UpdateParameterValue(Entity entHum, int status, int addVal)
	{
	}

	public static void SysncCharacterStatus(Entity entHum)
	{
	}

	public void RankUp(Entity human, int add)
	{
	}

	public static int CalcAuraHappen(Entity entHum)
	{
		return 0;
	}

	public static int GetTotalMoveArea(Entity entHum)
	{
		return 0;
	}

	public static Entity GetHouseOwner(int xi, int yi)
	{
		return null;
	}

	public static List<Entity> GetHouseOwnerList(int xi, int yi)
	{
		return null;
	}

	public static bool StayMyHome(Entity ent)
	{
		return false;
	}

	public static bool HaveMyHome(Entity ent)
	{
		return false;
	}

	public static Entity GetMyHome(Entity ent)
	{
		return null;
	}

	public static bool HouseStartEnable(Entity ent)
	{
		return false;
	}

	public static void HouseStart(Entity ent, int toX, int toY)
	{
	}

	public static void EvolutionHuman(Entity ent, int afterId)
	{
	}

	public static string CreateDearKey(Entity ent)
	{
		return null;
	}

	public static int[] AnalysisDearKey(string key)
	{
		return null;
	}

	public void ContestCheck()
	{
	}

	public void ContestChancel()
	{
	}

	public void MarriageCheck()
	{
	}

	public static void ClearGoneListAll()
	{
	}

	public static bool EnableMarriage(Entity human1, Entity human2)
	{
		return false;
	}

	public static long CreateTagPos(int id, int x, int y)
	{
		return 0L;
	}

	public static int CreateTag(Entity ent)
	{
		return 0;
	}

	public static int CreateTag(int id)
	{
		return 0;
	}

	private void SearchAndStandChatting()
	{
	}

	private void SearchAndCollision(Entity e)
	{
	}

	private void EventGoingArea(Entity e)
	{
	}

	private bool CheckStandChatting(Entity e1, Entity e2)
	{
		return false;
	}

	private bool CheckStandChattingRoadWay(Entity chip)
	{
		return false;
	}

	private void StartStandChatting(Entity e1, Entity e2)
	{
	}

	public static void RaiseDearPoint(Entity human1, Entity human2, int point)
	{
	}

	private void DrawResidentFaceGaugeBox(Graphics g, int x, int y, Entity e)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
