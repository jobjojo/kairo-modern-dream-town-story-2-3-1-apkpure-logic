using System.Collections.Generic;
using game.townBattle;
using java.util;
using kairo.unity.ecs;
using kairo.unity.secure;
using kairo.unity.util;
using main;
using system.friend.ui;

namespace system;

public class GameNetwork
{
	public struct eventSchedule_t
	{
		public SecureInt eventId;

		public SecureInt dataId;

		public SecureLong startDate;

		public SecureLong endDate;
	}

	public struct eventData_t
	{
		public SecureInt eventId;

		public SecureInt mapId;

		public SecureInt personArea;

		public SecureInt point;

		public SecureInt useTicket;

		public SecureInt supplyTicket;
	}

	public struct evMapData_t
	{
		public SecureInt mapId;

		public SecureInt ownerId;

		public SecureInt ownerCharaId;

		public SecureInt ownerCharaRank;

		public SecureInt ownerGoldPass;

		public SecureInt ownerDegree;

		public SecureInt joinFriendid;

		public SecureString ownerName;

		public SecureInt helper;

		public SecureInt maximum;

		public SecureInt commentid;

		public SecureInt recruitid;

		public SecureInt recruitAmount;

		public SecureInt point;

		public SecureInt difficult;

		public SecureInt helpTarget;

		public List<evUser_t> member;

		public List<int> deletedFriendsAreas;
	}

	public struct evUser_t
	{
		public SecureInt friendId;

		public SecureInt personArea;

		public SecureInt point;

		public SecureLong upload;

		public Friend user;
	}

	public struct recruit_t
	{
		public int friendId;

		public string friendName;

		public int learderId;

		public int mapId;

		public int maxnum;
	}

	public struct activeChara_t
	{
		public string friendId;

		public string userId;

		public string name;

		public int area;

		public int charaId;

		public int rank;

		public int job;

		public int energyMax;

		public int iQ;

		public int lean;

		public int charm;

		public int talent;

		public int moveSpeed;

		public int moveArea;

		public int pocketMoney;

		public int animalId;

		public List<int> vehicleList;
	}

	private static AppData apdat_;

	private static GameNetwork selfInstance;

	private static KairoService ks;

	public const string EVENT_TABLE_NAME = "t_gamedata_event";

	public const string EVENT_COL_NAME_PID = "pid";

	public const string EVENT_COL_NAME_USER_ID = "userid";

	public const string EVENT_COL_NAME_FRIEND_ID = "friendid";

	public const string EVENT_COL_NAME_NUMBER = "number";

	public const string EVENT_COL_NAME_EVENT_ID = "eventid";

	public const string EVENT_COL_NAME_STATE = "state";

	public const string EVENT_COL_NAME_MAP_ID = "mapid";

	public const string EVENT_COL_NAME_PERSON_AREA = "person_area";

	public const string EVENT_COL_NAME_USE_TICKET = "use_ticket";

	public const string EVENT_COL_NAME_COUNTRY = "country";

	public const string EVENT_COL_NAME_PKGID = "pkgid";

	public const string EVENT_COL_NAME_INS_DATE = "ins_date";

	public const string EVENT_COL_NAME_LOGIN = "login";

	public const string EVENT_COL_NAME_UPDATE = "update";

	public const string EVENT_COL_NAME_REG_FRIEND = "reg_friend";

	public const string EVENT_COL_NAME_BAN = "ban";

	public const string GAME_COL_NAME_FRIEND_ID = "friendid";

	public const string GAME_COL_NAME_TOWN_NAME = "s0";

	public const string GAME_COL_NAME_TOWN_RANK = "v0";

	public const string GAME_COL_NAME_LEADER_ID = "v1";

	public const string GAME_COL_NAME_GOLD_PASS = "v2";

	public const string GAME_COL_NAME_DEGREE = "v3";

	public const string GAME_COL_NAME_LAND_PRICE_VAL = "v4";

	public const string GAME_COL_NAME_LAND_PRICE_ID = "v5";

	public const string GAME_COL_NAME_FRIEND_LAND_PRICE = "v6";

	public const string GAME_COL_NAME_PURCHASE_COUNT = "v7";

	public const string GAME_COL_NAME_NET_TOWN_BAN = "v8";

	public const string GAME_COL_NAME_MAX_CHARA_RANK = "v9";

	public const string GAME_COL_NAME_NET_CHARAS = "d1";

	public const string GAME_COL_NAME_CONTEST_CHARA = "d2";

	public const string GAME_COL_NAME_TOWN_BATTLE_DATA = "d3";

	public const string GAME_COL_NAME_ALIVE = "is_alive";

	public const string GAME_COL_NAME_REG_FRIEND = "reg_friend";

	private eventSchedule_t eventSchedleData_;

	private eventData_t eventData_;

	private evMapData_t evMapData_;

	public recruit_t recruitData_;

	public const int GET_MAP_ALL = 0;

	public const int GET_MAP_OTHER = 1;

	private static readonly long base_time;

	private static readonly int weekSec;

	public static eventSchedule_t eventSchedleData
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public static eventData_t eventData
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public static evMapData_t evMapData
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private GameNetwork()
	{
	}

	public static GameNetwork GetInstance()
	{
		return null;
	}

	public void LandPriceGameData(int landPrice, int chipId, int friendScore)
	{
	}

	public void UserGameData(Entity contestChara)
	{
	}

	public bool GetEventBatchingData()
	{
		return false;
	}

	public bool GetEventScheduleData()
	{
		return false;
	}

	private void _GetEventScheduleData(string[] datas)
	{
	}

	public int GetNextEventId()
	{
		return 0;
	}

	public bool GetEventData()
	{
		return false;
	}

	private void _GetEventData(string[] datas)
	{
	}

	public bool AddEventData(int mapId, int personArea, int maxNum, int mapComment, int mapDifficult, int helpTarget)
	{
		return false;
	}

	public bool SetEventMapSettingData(int eventid, int mapid, int mapComment, int helpTarget)
	{
		return false;
	}

	public bool UpdateEventPoint(int eventid, int mapid, int addPoint, int addTicket)
	{
		return false;
	}

	public void GetMapInfo(int mapid)
	{
	}

	public evMapData_t[] GetJoinEnableData(int statureNum)
	{
		return null;
	}

	public evMapData_t[] GetJoinEnableDataFriend()
	{
		return null;
	}

	public void GetMapPersonData(int mapId)
	{
	}

	private void _GetMapPersonData(string[] datas, bool forceReset = false)
	{
	}

	public bool SetMapBuildingData(int mapId)
	{
		return false;
	}

	public bool GetMapBuildingData(int mapId, int loadType, long lastGetTime)
	{
		return false;
	}

	public bool SendNetTownCharaData(List<Entity> humans)
	{
		return false;
	}

	public List<activeChara_t> RecvNetTownCharaData()
	{
		return null;
	}

	public bool SetEventSupplyTicket(int eventid, int mapid, int amount)
	{
		return false;
	}

	public int recieveEventSupplyTicket(int eventid)
	{
		return 0;
	}

	public bool SendMessageData(string to_friendid, string comment_id, string arg_value)
	{
		return false;
	}

	public int GetNewMessageCount()
	{
		return 0;
	}

	public List<Message> GetBothMessage()
	{
		return null;
	}

	public bool DoneMessageData(Vector id_list)
	{
		return false;
	}

	public bool DoneSystemMessageData(Vector id_list)
	{
		return false;
	}

	public int SendRankingData(int score, string friid = null, string uid = null)
	{
		return 0;
	}

	public List<int[]> RecvRankingData(int weekNum, ref int allRanking)
	{
		return null;
	}

	public List<object[]> GetWeekScoreList(int weekNum, int mode)
	{
		return null;
	}

	public List<object[]> GetFriendLandPriceRankList(ref int rank)
	{
		return null;
	}

	public List<object[]> GetEventScoreList(int weekNum, int mapId, int mode)
	{
		return null;
	}

	public List<int[]> RecieveDegreePoint(int eventid, int eventid2 = -1)
	{
		return null;
	}

	public int GetLatestRankingWeekNum()
	{
		return 0;
	}

	public static int GetWeekNumber()
	{
		return 0;
	}

	public static long GetWeekDateTimeStamp(int weeknum)
	{
		return 0L;
	}

	public List<activeChara_t> SearchContestPlayer()
	{
		return null;
	}

	public bool SetRecurutEventData(int mapid, int amount = 20)
	{
		return false;
	}

	public void GetRecurutEventData()
	{
	}

	public bool SendPvPTownBattleData(int stageLevel, int townRank, Building[] playersBuildings)
	{
		return false;
	}

	public List<AppData.PvPTown_t> SearchPvPTown(int stagelevel, int max)
	{
		return null;
	}

	public bool SendBattleStart(int vsFriendid, int stage, int rate)
	{
		return false;
	}

	public bool SendBattleResult(int vsFriendid, int stage, int result, int rate, AppData.PvPTown_t vsData)
	{
		return false;
	}

	public static string CreateVsInfo(int stage, int vsRate)
	{
		return null;
	}

	public bool GetBattleLog(long lastRecieveTime, int stage, ref int rate, ref int win, ref int lose)
	{
		return false;
	}

	public List<object[]> GeBattleRankingList()
	{
		return null;
	}

	public object[] GetUserBattleData(int friendId)
	{
		return null;
	}

	private string[][] GetServerData(byte[] recv)
	{
		return null;
	}

	private string[][] GetServerData(string[] datas)
	{
		return null;
	}

	public void SetEventStructData(eventData_t data)
	{
	}

	public void SetMapStructData(evMapData_t data)
	{
	}

	private bool connectCheck()
	{
		return false;
	}

	private bool BanCheck()
	{
		return false;
	}

	public static XInt FetchNetTownBanValue()
	{
		return default;
	}

	public bool DebugBecomeFriend(string targetId)
	{
		return false;
	}

	public List<string[]> DebugGetFriendList()
	{
		return null;
	}
}
