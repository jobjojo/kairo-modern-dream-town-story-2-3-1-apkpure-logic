using System.Collections.Generic;
using data;
using form;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class BuildingSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable, IDynamicDrawSystem, IDrawable
{
	public const int ICON_HINT_NO_OFFICE = 0;

	public const int ICON_HINT_NO_ACTIVE = 1;

	public const int ICON_HINT_WANT_TO_JOB_CHANGE = 2;

	public const int ICON_HINT_NO_MONEY = 3;

	public const int ICON_HINT_GIVE_ANIMAL_SOON = 4;

	public const int ICON_HINT_GIVE_VEHICLE_SOON = 5;

	public const int ICON_HINT_BUY_LARGE_AMOUNT_SOON = 6;

	public const int ICON_HINT_MOVIN_LOWER = 7;

	public const int ICON_HINT_NO_AREA_BUILDING = 8;

	public const int ICON_HINT_CONSTRUCTION_TYPE_PEOPLE = 9;

	public const int ICON_HINT_CONSTRUCTION_TYPE_SHOP = 10;

	public const int ICON_HINT_CONSTRUCTION_TYPE_NATURE = 11;

	public static readonly string[] ICON_HINT_TEXTS;

	[NotSerialized]
	private static Subset builing_;

	[NotSerialized]
	private static Subset natures_;

	[NotSerialized]
	private static Subset emptyMapchip_;

	[NotSerialized]
	private int frame_;

	[NotSerialized]
	private static Entity current_;

	[NotSerialized]
	private static int iconWait_;

	[NotSerialized]
	private int oldHour_;

	[NotSerialized]
	private SubForm dialog_;

	public List<int> moveInReserve_;

	private const int HISTORY_MAX = 15;

	public List<int> shopProfitHistory_;

	public List<long> townFundHistory_;

	[NotSerialized]
	public static int noWayCount_;

	[NotSerialized]
	public int[] townJobCount;

	[NotSerialized]
	private IFilter buildingFilter_;

	[NotSerialized]
	private static int buildingIndustryCount_;

	public const int DLG_TYPE_REMOVAL_CONF = 100;

	public const int DLG_TYPE_LEVEL_UP = 300;

	public const int DLG_TYPE_BIG_REMOVAL = 999;

	[NotSerialized]
	private HashSet<Entity> activeBuildings_;

	private const int REST_MONEY = 2;

	private const int REST_AREA = 4;

	[NotSerialized]
	private bool areaDisplay;

	[NotSerialized]
	private HashSet<int> areaDataList_;

	public List<Entity> ActiveBuildings { get; private set; }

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

	public static void UpdateProfit(bool year, bool month, bool dispProfit)
	{
	}

	public static void CreateHouse(Entity buil)
	{
	}

	public void OnBuildHouse(List<Entity> entities)
	{
	}

	private void OnDestructMapChips(List<Entity> entities)
	{
	}

	private bool IsActiveBuilding(Entity e)
	{
		return false;
	}

	public void InitActiveBuildingCache()
	{
	}

	public void UpdateActiveBuildingCache()
	{
	}

	public static void ActiveStartHuman(int xi, int yi)
	{
	}

	public static void ActiveStartHuman(Entity ent)
	{
	}

	public static void CheckCombiFlag()
	{
	}

	public static void HappenEventEnemy(int exeNum = 1, bool force = false, bool onRoad = false)
	{
	}

	private static void _HappenEventEnemyPrimitive(int exeNum = 1, bool force = false, bool onRoad = false)
	{
	}

	public static void MarriageExe(Entity man, Entity woman, bool houseMan, int nameChange)
	{
	}

	public int GetSumExpenses()
	{
		return 0;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public void DrawSameIcon(Graphics g, MapChipData placeChip)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}

	public void CreateArea()
	{
	}

	public void DrawArea(Graphics g)
	{
	}

	public void CheckBuildingEvent()
	{
	}

	public void MovinCheck(bool eventExe = false)
	{
	}

	public void CheckMoveCondLower()
	{
	}

	public static void SetInfometion(Entity ent)
	{
	}

	public static int GetIndustryCount()
	{
		return 0;
	}

	public static int CalcAddProductPrice(Entity chip)
	{
		return 0;
	}

	public static int GetBuildNum(int buildId)
	{
		return 0;
	}

	public static HashSet<Entity> GetBuildingList()
	{
		return null;
	}

	public static HashSet<Entity> GetNatureList()
	{
		return null;
	}

	public void CheckParkState()
	{
	}

	public void AddMoveInReserve(int dataId, bool insert = false)
	{
	}

	public int GetMoveInReserve(bool delete = true)
	{
		return 0;
	}

	public void DeleteMoveInReserve(int charaId)
	{
	}

	public static bool CheckRoadConnection(Entity buil)
	{
		return false;
	}

	public static void DrawNoWayFukidashi(Graphics g, int xi, int yi, int dir, int frame, MapChipData data)
	{
	}

	public bool PatchEmptyMapChip()
	{
		return false;
	}

	private string CrTag(int x, int y)
	{
		return null;
	}

	public static int GetCurrentConstructMax()
	{
		return 0;
	}

	public static int GetCurrentConstructCount()
	{
		return 0;
	}

	public static bool CheckEnableNewConstruction()
	{
		return false;
	}

	public void debuCheck()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
