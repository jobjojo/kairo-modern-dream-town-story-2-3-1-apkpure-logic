using System.Collections.Generic;
using data;
using ext.util;
using form;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.secure;
using kairo.unity.surface;
using kairo.unity.ui;
using system;

namespace ecs;

[NotSerialized]
public class NetTownSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	public enum BanLevel
	{
		None = 0,
		Low = 1,
		High = 2
	}

	public struct ShiftData_t(bool v, byte[] p)
	{
		public bool saved = false;

		public byte[] residents_ = null;
	}

	private static BaseSystem instance_;

	private static Rect[] splitRect;

	private int mode;

	public const int MODE_NORMAL = 0;

	public const int MODE_AREA_SELECT = 1;

	private int frame_;

	public int selectPersonArea_;

	internal SubForm dialog_;

	public List<Entity> NetResidents_;

	public List<Entity> MainTownResidents_;

	private int swichTextFrame_;

	private int swichTextId_;

	public List<GameNetwork.activeChara_t> activeCharacterList_;

	public const int CONNECT_TIME = 3600;

	public int connectEnableTime_;

	private int netPoint_;

	private int useTicket_;

	private int netBuilPoint_;

	private int netAddBonusPoint_;

	private int netAddBonusCount_;

	public static int[] haveBuilding_;

	private bool eventRestNetTicket_;

	public const int DLG_ID_AREA_SELECT = 99;

	public const int DLG_ID_COMMENT_DECIDE = 199;

	public const int DLG_ID_RECRUIT_MEMBER = 299;

	public const int CONNECT_BUILD_COUNT = 5;

	public int connectBuildingCount_;

	public const int LIMIT_BATTLE_MAP_HUMAN = 100;

	public int oldHumaNum_;

	private static ShiftData_t shiftData_;

	public int tapFrame_;

	private Dictionary<int, int> treasureParamTypeTable_;

	private TreasureData[] treasureDataList_;

	private Dictionary<int, List<Entity>> treasureMap_;

	private static XInt banLevel_;

	private bool buttonPush_;

	public static EventMapData nowEvent
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public void Init(World world)
	{
	}

	public static void NetStartInit(int eventid)
	{
	}

	public static void NetTownSetUp()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public void AddEventData(int mapid)
	{
	}

	public void SendRecruitData(int mapid)
	{
	}

	public static void SetAreaRect()
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawLine(Graphics g, int number, int seb, bool self)
	{
	}

	private void OnCameraTouchClick(Vector2D<int> pos)
	{
	}

	public static byte[] GetPersonalMapData()
	{
		return null;
	}

	public static void SetPersonalMapData(byte[] datas)
	{
	}

	public static void SetPlaceChip(int id, int x, int y, Entity ent, int dir)
	{
	}

	public static void AddNetPoint(int pt)
	{
	}

	public static void ResetNetPoint()
	{
	}

	public static int GetNetPoint()
	{
		return 0;
	}

	public static void AddUseTicket(int ticket)
	{
	}

	public static void ResetUseTicket()
	{
	}

	public static int GetUseTicket()
	{
		return 0;
	}

	public static void AddNetBuilPoint(int point)
	{
	}

	public static void ResetNetBuilPoint()
	{
	}

	public static int GetNetBuilPoint()
	{
		return 0;
	}

	public static void AddNetBonusPoint(int point)
	{
	}

	public static void ResetNetBonusPoint()
	{
	}

	public static int GetNetBonusPoint()
	{
		return 0;
	}

	public static void AddNetBonusCount(int point)
	{
	}

	public static void ResetNetBonusCount()
	{
	}

	public static int GetNetBonusCount()
	{
		return 0;
	}

	public void GetActiveCharacterData()
	{
	}

	public static bool IsSelfArea(int xi, int yi)
	{
		return false;
	}

	public static int GetPersonalArea(int xi, int yi)
	{
		return 0;
	}

	public static Rect GetSplitArea(int personalArea)
	{
		return null;
	}

	public static int GetSplitAreaNum()
	{
		return 0;
	}

	public static int GetNetTownBuildingNum(int id, int netBuils = -99)
	{
		return 0;
	}

	public static int GetNetTownAddBuildingPrice(int id)
	{
		return 0;
	}

	public static int GetNetTownBuildingCost(int id, int price)
	{
		return 0;
	}

	public void ChangeMode(int state)
	{
	}

	public static List<Entity> GetHumanList()
	{
		return null;
	}

	public static List<GameNetwork.activeChara_t> GetActiveCharacterList()
	{
		return null;
	}

	public static int GetConnectRestTime()
	{
		return 0;
	}

	public static void ResetConnectRestTime()
	{
	}

	public static void ResetConnectBuildingCount()
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	private void OnChangeChips(List<Entity> entities)
	{
	}

	private void OnCellChange(Entity e, int oldCellIndex)
	{
	}

	private int CalcKey(int xi, int yi)
	{
		return 0;
	}

	private void DrawDebugInfo(Graphics g)
	{
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}

	public Entity CreateTreasure(int xi, int yi, int imgId, int dataid)
	{
		return null;
	}

	public Entity CreateTreasure(int xi, int yi)
	{
		return null;
	}

	public void DropTreasure(Entity treasureEntity)
	{
	}

	private List<Entity> PickupTreasures(Entity humanEntity)
	{
		return null;
	}

	private Entity PickupTreasure(Entity humanEntity)
	{
		return null;
	}

	public void getTreasure(Entity humanEntity, Entity treasure)
	{
	}

	public void deleteTreasure(Entity humanEntity)
	{
	}

	private List<Entity> GetTreasureList(int xi, int yi)
	{
		return null;
	}

	public static void UpdateBanState()
	{
	}

	public static BanLevel GetBanLevel()
	{
		return BanLevel.None;
	}
}
