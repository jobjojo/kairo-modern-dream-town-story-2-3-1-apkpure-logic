using System;
using System.Collections.Generic;
using data;
using ecs;
using form;
using game;
using game.townBattle;
using java.io;
using java.util;
using kairo.unity.ecs;
using kairo.unity.form;
using kairo.unity.math;
using kairo.unity.ui;
using kairo.unity.util;
using surface;
using system;
using system.billing.ui;
using system.friend.ui;

namespace main;

public class AppData : SaveRecorder
{
	public struct PvPTown_t(int _friendId, string _name, int _rank, int _charaId, int _state, Building[] _builds)
	{
		public int friendId = 0;

		public string name = null;

		public int rank = 0;

		public int charaId = 0;

		public int state = 0;

		public Building[] builds = null;
	}

	public struct PvPTownHistory_t(long _seqId, int _friendId, string _name, int _rank, int _charaId, int _state, int _changeRate, long _date, bool _attack)
	{
		public long seqId = 0L;

		public int friendId = 0;

		public string name = null;

		public int rank = 0;

		public int charaId = 0;

		public int state = 0;

		public int changeRate = 0;

		public long date = 0L;

		public bool activeAtk = false;
	}

	private static AppData apdat_;

	private static Canvas canvas_;

	private static FormManager formMan_;

	public const sbyte YES = 0;

	public const sbyte NO = 1;

	public const sbyte CANCEL = 2;

	public const int APPLI_VERSION = 231;

	public const int REGIST_WAIT = 1;

	public const int BUILD_TIMESTAMP_ALLOW = 3600;

	public const int ERR_NUM = int.MinValue;

	public BootForm frmBoot_;

	public TitleForm frmTitle_;

	public GameForm frmGame_;

	public const int FORMID_BOOT = 0;

	public const int FORMID_TITLE = 1;

	public const int FORMID_GAME = 2;

	public const int FORMID_RANK = 3;

	public const int FORMID_SUB = 4;

	public const int FORMID_DEBUG = 5;

	public const int FORMID_TRANS = 6;

	public const int FORMID_STAGE_SELECT = 7;

	public const int FORMID_TOWN_BATTLE = 8;

	public const int RS_SYSTEM = 0;

	public const int RS_RESOURCE = 1;

	public const int RSSYS_SYSSAVE = 0;

	public const int RSSYS_SAVE1 = 1;

	public const int RSSYS_SYSSAVE_BACKUP = 2;

	public const int RSSYS_SAVE1_BACKUP = 3;

	public const int RSSYS_SYSSAVE_MIRROR = 4;

	public const int RSSYS_SAVE1_MIRROR = 5;

	public const int RSSYS_SYSSAVE_BROKEN = 6;

	public const int RSRES_XLS = 0;

	public const int RSRES_EVENT = 1;

	public const int RSRES_SOUND = 2;

	public const int RSRES_TITLE = 3;

	public const int RSRES_COM = 4;

	public const int RSRES_COM2 = 5;

	public const int RSRES_GAME = 6;

	public const int RSRES_GAME2 = 7;

	public const int RSRES_FUKIDASHI = 8;

	public const int RSRES_CHIP = 9;

	public const int RSRES_CHARA = 10;

	public const int RSRES_SHADOW = 11;

	public const int RSRES_NATURE = 12;

	public const int RSRES_WALL = 13;

	public const int RSRES_MAP = 14;

	public const int RSRES_NUM = 15;

	public const int RSRES_GAUGE = 16;

	public const int RSRES_ANIMAL = 17;

	public const int RSRES_MATERIAL = 18;

	public const int RSRES_BUILDING = 19;

	public const int RSRES_BUILD_NIGHT = 20;

	public const int RSRES_CHIP_NIGHT = 21;

	public const int RSRES_VEHICLE = 22;

	public const int RSRES_GADGET = 23;

	public const int RSRES_TREASURE = 24;

	public const int RSRES_STAGE_SELECT = 25;

	public const int RSRES_TOWN_BATTLE = 26;

	public const int RSRES_EFFECT = 27;

	public const int RSRES_CHARA2 = 28;

	public const int RSRES_END = 29;

	public const int RSRES_BUILDING_SUMMAR = 29;

	public const int RSRES_BUILDING_FALL = 30;

	public const int RSRES_BUILDING_WINTWER = 31;

	public const int RSRES_NATURE_SUMMAR = 32;

	public const int RSRES_NATURE_FALL = 33;

	public const int RSRES_NATURE_WINTWER = 34;

	public const int RSRES_CHIP_SUMMAR = 35;

	public const int RSRES_CHIP_FALL = 36;

	public const int RSRES_CHIP_WINTWER = 37;

	public const int RSRES_EV_MAP_EDO = 38;

	public const int RSRES_EV_MAP_OFFICE = 39;

	public const int RSRES_EV_MAP_SCHOOL = 40;

	public const int RSRES_EV_MAP_FANTASY = 41;

	public const int RSRES_EV_MAP_PRIMITIVE = 42;

	public const int RSRES_ALL_END = 43;

	public static readonly string[][] RSFILENAMESS;

	public ResourceManager resCom_;

	public ResourceManager resGame_;

	public ResourceManager resFukidashi_;

	public ResourceManager resChip_;

	public ResourceManager resChara_;

	public ResourceManager resChara2_;

	public ResourceManager resShadow_;

	public ResourceManager resNature_;

	public ResourceManager resWall_;

	public ResourceManager resTrain_;

	public ResourceManager resGadget_;

	public ResourceManager resBuilding_;

	public ResourceManager resNum_;

	public ResourceManager resGauge_;

	public ResourceManager resMaterial_;

	public ResourceManager resAnimal_;

	public ResourceManager resBuildNight_;

	public ResourceManager resChipNight_;

	public ResourceManager resVehicle_;

	public ResourceManager resSound_;

	public ResourceManager resTreasure_;

	public ResourceManager resStageSelect_;

	public ResourceManager resTownBattle_;

	public ResourceManager resEffect_;

	public ResourceManager resEvMap_;

	public Dictionary<ResourceManager, int[][]> imageAnimationInfos_;

	private object imageAnimationLock_;

	public const int SOFT_NONE = 0;

	public const int SOFT_KETTEI = 1;

	public const int SOFT_SYURYOU = 2;

	public const int SOFT_MODORU = 3;

	public const int SOFT_HAI = 4;

	public const int SOFT_IIE = 5;

	public const int SOFT_KAKUNIN = 6;

	public const int SOFT_SAVE = 7;

	public const int SOFT_MENU = 8;

	public const int SOFT_MY = 9;

	public const int SOFT_HIGH_RANK = 10;

	public const int SOFT_SITE = 11;

	public const int SOFT_FLOOR = 12;

	public const int SOFT_PASSWORD = 13;

	public const int SOFT_RENAME = 14;

	public const int SOFT_ROTATE = 15;

	public const int SOFT_REMOVE = 16;

	public const int SOFT_SWITCH = 17;

	public const int SOFT_CANCEL = 18;

	public const int SOFT_NEXT = 19;

	public const int SOFT_CLOSE = 20;

	public const int SOFT_SUPPORT = 21;

	public const int SOFT_INFO = 22;

	public const int SOFT_TRACE = 23;

	public const int SOFT_DREAM = 24;

	public const int SOFT_TREASURE = 25;

	public const int SOFT_ALL = 26;

	public const int SOFT_RANDOM = 27;

	public const int SOFT_HISTORY = 28;

	public const int SOFT_UNLOCK = 29;

	public const int SOFT_ANNUL = 30;

	public const int SOFT_SORT = 31;

	public const int SOFT_DEBUG_CLEAR = 32;

	public const int SOFT_SKIP = 33;

	public const int SOFT_RESTORE = 34;

	public const int SOFT_RANKING = 35;

	public const int SOFT_GIVEUP = 36;

	public static readonly string[] softLabels_;

	public const int SYSSAVEP_END = 0;

	public static readonly Property[] defSysSaveP_;

	public const int SYSSAVEI_VER = 0;

	public const int SYSSAVEI_FLAG = 1;

	public const int SYSSAVEI_DLCNT = 2;

	public const int SYSSAVEI_BGM_LEVEL = 3;

	public const int SYSSAVEI_SE_LEVEL = 4;

	public const int SYSSAVEI_REGIST_WAIT = 5;

	public const int SYSSAVEI_CURRENT_SAVE = 6;

	private const int SYSSAVEI_HIGHSPEED_RENT = 7;

	public const int SYSSAVEI_TROPHY = 8;

	public const int SYSSAVEI_SCREEN_ORIENTATION = 9;

	public const int SYSSAVEI_CURRENCY = 10;

	public const int SYSSAVEI_PADMODE = 11;

	public const int SYSSAVEI_FIRST_VERSION = 12;

	public const int SYSSAVEI_FIRST_BOOT = 13;

	public const int SYSSAVEI_BOOT_COUNT = 14;

	public const int SYSSAVEI_SAVE_DATA_VERSION = 15;

	[Obsolete("Please use MyCoin class.", true)]
	public const int SYSSAVEI_COIN = 16;

	public const int SYSSAVEI_LAST_SAVE_SLOT = 17;

	public const int SYSSAVEI_REVIEWED = 18;

	public const int SYSSAVEI_REVIEWED_COIN_GET = 19;

	public const int SYSSAVEI_24H_AD_ENABLED = 20;

	public const int SYSSAVEI_YEAR = 21;

	public const int SYSSAVEI_GAME_SPEED = 22;

	public const int SYSSAVEI_HIGHSCORE_NEW_RECORD = 23;

	public const int SYSSAVEI_IMAGE_ATLAS_ENABLE = 24;

	public const int SYSSAVEI_HUMAN_DRAW_CUT_RATE = 25;

	public const int SYSSAVEI_INTERSTITIAL_AD_ENABLE_2 = 26;

	public const int SYSSAVEI_DRAW_LEVEL = 27;

	public const int SYSSAVEI_AUTO_SAVE = 28;

	public const int SYSSAVEI_KAIROKUN_TWITTED = 29;

	public const int SYSSAVEI_TWITTER_COIN_GET = 30;

	public const int SYSSAVEI_IOS_HIGHSPEED_MODE_BOUGHT_COIN = 31;

	public const int SYSSAVEI_BOUGHT_COIN_NUM = 32;

	public const int SYSSAVEI_EVENT_CUT = 33;

	private const int SYSSAVEI_STUDY_POINT1 = 34;

	private const int SYSSAVEI_STUDY_POINT2 = 35;

	private const int SYSSAVEI_STUDY_POINT3 = 36;

	private const int SYSSAVEI_STUDY_POINT4 = 37;

	private const int SYSSAVEI_STUDY_POINT1_MAX = 38;

	private const int SYSSAVEI_STUDY_POINT2_MAX = 39;

	private const int SYSSAVEI_STUDY_POINT3_MAX = 40;

	private const int SYSSAVEI_STUDY_POINT4_MAX = 41;

	public const int SYSSAVEI_AGREE_KIYAKU = 42;

	public const int SYSSAVEI_NET_TICKET = 43;

	public const int SYSSAVEI_NET_TICKET_MAX = 44;

	public const int SYSSAVEI_HI_SPEED_TIME = 45;

	public const int SYSSAVEI_NET_TOWN_CLEAR = 46;

	public const int SYSSAVEI_YEAR_STAMINA_CHECK = 47;

	public const int SYSSAVEI_BAN_CHECK = 48;

	public const int SYSSAVEI_DRAW_NIGHT = 49;

	public const int SYSSAVEI_GOOGLE_DISP = 50;

	public const int SYSSAVEI_KAIRO_CLUB_DISP = 51;

	public const int SYSSAVEI_TAP_JOY_DISP = 52;

	public const int SYSSAVEI_SAVE_DATE = 53;

	public const int SYSSAVEI_MIGRATION_STATE = 54;

	public const int SYSSAVEI_SCREEN = 55;

	public const int SYSSAVEI_SEASON_IMG = 56;

	public const int SYSSAVEI_HI_SPEED_MODE_PLAYING = 57;

	public const int SYSSAVEI_ZOOM_OUT = 58;

	public const int SYSSAVEI_DEGREE_POINT = 59;

	public const int SYSSAVEI_DEGREE_LEVEL = 60;

	public const int SYSSAVEI_DEGREE_LAST_CHECK_EVID = 61;

	public const int SYSSAVEI_FREE_REPLACE_REST_COUNT = 62;

	public const int SYSSAVEI_OLD_REAL_DAY = 63;

	public const int SYSSAVEI_FORCE_MIGRATION = 64;

	public const int SYSSAVEI_ANGEL_EVENT = 65;

	public const int SYSSAVEI_END = 66;

	public static readonly int[] defSysSaveI_;

	public const int SYSSAVEL_HIGHSCORE = 0;

	public const int SYSSAVEL_NET_HIGHSCORE = 1;

	public const int SYSSAVEL_MONEY_HIGHSCORE = 2;

	public const int SYSSAVEL_AD_START_PLAY_TIME_MILLIS = 3;

	public const int SYSSAVEL_BEGIN_TIME_MILLIS = 4;

	public const int SYSSAVEL_PLAY_TIME_MILLIS = 5;

	private const int SYSSAVEL_MONEY = 6;

	private const int SYSSAVEL_MONEY_MAX = 7;

	public const int SYSSAVEL_MANU_FLAG = 8;

	public const int SYSSAVEL_YEAR_HART = 9;

	public const int SYSSAVEL_YEAR_HART_TIME = 10;

	public const int SYSSAVEL_YEAR_HART_ELAPSE_TIME = 11;

	public const int SYSSAVEL_LAST_LOGIN_DATE = 12;

	public const int SYSSAVEL_LOGIN_DAILY_COUNT = 13;

	public const int SYSSAVEL_FIRST_BOOT_TIME_MILLIS = 14;

	public const int SYSSAVEL_PLAY_TIME_FRAME = 15;

	public const int SYSSAVEL_MANU_NEW_STATE = 16;

	private const int SYSSAVEL_KAIRO_POINT = 17;

	public const int SYSSAVEL_PATCH_FLAG = 18;

	public const int SYSSAVEL_NET_TOWN_CAPTURE_BONUS = 19;

	public const int SYSSAVEL_END = 20;

	public static readonly long[] defSysSaveL_;

	public const int SYSSAVE_FLAG_RES_DOWNLOADED = 1;

	public const int SYSSAVES_HIGHSCORE_NAME = 0;

	public const int SYSSAVES_MONEY_HIGHSCORE_NAME = 1;

	public const int SYSSAVES_ERROR = 2;

	public const int SYSSAVES_TIME_ZONE = 3;

	public const int SYSSAVES_SAVE_ERROR = 4;

	public const int SYSSAVES_SAVE_MONEY = 5;

	public const int SYSSAVES_SAVE_NAME = 6;

	public const int SYSSAVES_MIGRATION_CODE = 7;

	public const int SYSSAVES_END = 8;

	public static readonly string[] defSysSaveS_;

	public const int SYSSAVEB_KAIRO_SERVICE = 0;

	public const int SYSSAVEB_MAIL = 1;

	public const int SYSSAVEB_IMAGE_ATLAS = 2;

	public const int SYSSAVEB_NET_TOWN = 3;

	public const int SYSSAVEB_GET_TIME_LOG = 4;

	public const int SYSSAVEB_BAN_LOG = 5;

	public const int SYSSAVEB_END = 6;

	public static readonly byte[][] defSysSaveB_;

	public Property sysSave_;

	public const int SAVEP_EVENT_NUM = 0;

	public const int SAVEP_END = 1;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_INIT = 0;

	public const int SAVEI_CURSOR_X = 1;

	public const int SAVEI_CURSOR_Y = 2;

	public const int SAVEI_QUALITY = 3;

	public const int SAVEI_ENDING = 4;

	public const int SAVEI_SAVEDATA_VERSION = 5;

	public const int SAVEI_SCALE = 6;

	public const int SAVEI_MONTH = 7;

	public const int SAVEI_WEEK = 8;

	public const int SAVEI_DAY = 9;

	public const int SAVEI_TIME = 10;

	public const int SAVEI_TICKET = 11;

	public const int SAVEI_DRAW_WALL = 12;

	public const int SAVEI_DRAW_FUKIDASHI_HUMAN = 13;

	public const int SAVEI_DRAW_FUKIDASHI_BUILD = 14;

	public const int SAVEI_DRAW_INFO = 15;

	public const int SAVEI_RESOLUTION = 16;

	public const int SAVEI_TOWN_RANK = 17;

	public const int SAVEI_TOWN_RANK_POINT = 18;

	public const int SAVEI_TOWN_CAPACITY = 19;

	public const int SAVEI_RANKING_PREV_MONEY = 20;

	public const int SAVEI_RANKING_PREV_ORDER = 21;

	public const int SAVEI_NET_TOWN_TIME = 22;

	public const int SAVEI_NET_TOWN_MONTH = 23;

	public const int SAVEI_WEEK_RANKING_REWARD = 24;

	public const int SAVEI_WEEK_RANKING_SCORE = 25;

	public const int SAVEI_CAMERA_X = 26;

	public const int SAVEI_CAMERA_Y = 27;

	public const int SAVEI_HAPPENING_CHARA = 28;

	public const int SAVEI_HAPPENING_CHARA_TIME = 29;

	public const int SAVEI_LAND_PRICE_RANKING = 30;

	public const int SAVEI_HERO_FACE_CHARA_ID = 31;

	public const int SAVEI_GIVE_UP_PRODUCTION = 32;

	public const int SAVEI_CHALLENGE_MISSION_ID = 33;

	public const int SAVEI_MISSION_CLEAR_COUNT = 34;

	public const int SAVEI_RANK_UP_CHALLENGE_OPEN_FLAG = 35;

	public const int SAVEI_CONTEST_CHARA_MAX_PARAM = 36;

	public const int SAVEI_TOWN_BATTLE_DEFEATED_COUNT = 37;

	public const int SAVEI_SAVEDATA_APPLI_VERSION = 38;

	public const int SAVEI_ALL_WEEK_RANKING = 39;

	public const int SAVEI_WEEK_RANKING_NUMBER = 40;

	public const int SAVEI_LOGIN_BONUS_DATA_NUM = 41;

	public const int SAVEI_MARRIAGE_COUNT = 42;

	public const int SAVEI_EVOLUTION_COUNT = 43;

	public const int SAVEI_KAIRO_BLAST_COUNT = 44;

	public const int SAVEI_KAIRO_REVIEW_READ = 45;

	public const int SAVEI_FREE_HERO_CHANGE_SLOT = 46;

	public const int SAVEI_HERO_FACE_COSTUME_ID = 47;

	public const int SAVEI_SPECIAL_STATUE_COUNT = 48;

	public const int SAVEI_FRIEND_LAND_PRICE_PREV_MONEY = 49;

	public const int SAVEI_FRIEND_LAND_PRICE_PREV_ORDER = 50;

	public const int SAVEI_PVP_TOWN_BATTLE_EXP = 51;

	public const int SAVEI_PVP_TOWN_BATTLE_LEVEL = 52;

	public const int SAVEI_PVP_ATK_WIN_COUNT = 53;

	public const int SAVEI_PVP_ATK_LOSE_COUNT = 54;

	public const int SAVEI_PVP_DEF_WIN_COUNT = 55;

	public const int SAVEI_PVP_DEF_LOSE_COUNT = 56;

	public const int SAVEI_TOP_PVP_POWER = 57;

	public const int SAVEI_CPE_COMPLETE = 58;

	public const int SAVEI_PVP_TOWN_BATTLE_LAST_BONUS_RECEIVED = 59;

	public const int SAVEI_END = 60;

	public static readonly int[] defSaveI_;

	public const int SAVEL_HAPPENING_CHARA_ENT_ID = 0;

	public const int SAVEL_MISSION_DATE = 1;

	public const int SAVEL_SAVEDATA_DATE = 2;

	public const int SAVEL_LOGIN_BONUS_SET_TIME = 3;

	public const int SAVEL_END = 4;

	public static readonly long[] defSaveL_;

	public static int SAVES_NAME;

	public static int SAVES_NOTIFY_BONUS;

	public static int SAVES_END;

	public static readonly string[] defSaveS_;

	public const int SAVEB_KAIRO_SERVICE = 0;

	public const int SAVEB_WORLD = 1;

	public const int SAVEB_CHIP = 2;

	public const int SAVEB_JOB = 3;

	public const int SAVEB_EVENT = 4;

	public const int SAVEB_BUILDING = 5;

	public const int SAVEB_AREA_GROUP = 6;

	public const int SAVEB_ITEM_DATA = 7;

	public const int SAVEB_CHARA = 8;

	public const int SAVEB_TOWN_EVENT = 9;

	public const int SAVEB_TROPHY_DATA = 10;

	public const int SAVEB_TUTORIAL_DATA = 11;

	public const int SAVEB_NEWS_DATA = 12;

	public const int SAVEB_COMBINATION = 13;

	public const int SAVEB_HERO_CHARA = 14;

	public const int SAVEB_DELAY_EVENTS = 15;

	public const int SAVEB_MISSION = 16;

	public const int SAVEB_SHOP = 17;

	public const int SAVEB_NOTICE_BOARD = 18;

	public const int SAVEB_ANIMAL = 19;

	public const int SAVEB_VEHICLE = 20;

	public const int SAVEB_TREASURE = 21;

	public const int SAVEB_TOWN_RANK = 22;

	public const int SAVEB_CONTEST = 23;

	public const int SAVEB_LOGIN_BONUS = 24;

	public const int SAVEB_HERO_CHANGE = 25;

	public const int SAVEB_PVP_TOWN_BATTLE = 26;

	public const int SAVEB_END = 27;

	public static readonly byte[][] defSaveB_;

	public Property save_;

	public string platform_;

	public int challengeEventId_;

	public bool endTalkFlag_;

	public int[] netEventAddBuilding_;

	public Vector<int[]> netMapPersonInfo_;

	public int netEventRewardAlert_;

	public long sendSupplyTicketDate_;

	public bool[] getEventRewardComplete_;

	public HashSet<int[]> getEventRewardReceive_;

	public const int EVENT_REWARD_RECIEVE_ID = 0;

	public const int EVENT_REWARD_RECIEVE_NUMBER = 1;

	public int lastGetBonusKairoPoint_;

	public int[] mainMemberSelect_;

	public Vector<Message> messageList_;

	public const int NET_MAP_INFO_KEY_PERSON = 0;

	public const int NET_MAP_INFO_KEY_POINT = 1;

	private static JRandom random_;

	public const int PRIORITY_DRAW = 0;

	public const int PRIORITY_PERFORMANCE = 1;

	public const int RESOLUTION_HIGH = 0;

	public const int RESOLUTION_MIDDLE = 1;

	public const int RESOLUTION_LOW = 2;

	public const int DRAW_FUKIDASHI_ALL = 0;

	public const int DRAW_FUKIDASHI_HUMAN = 1;

	public const int DRAW_FUKIDASHI_BUILD = 2;

	public const int DRAW_FUKIDASHI_NONE = 3;

	public const int SEASON_IMG_STOP_LOAD = 0;

	public const int SEASON_IMG_MULTI_LOAD = 1;

	public const int SEASON_IMG_FIXED = 2;

	private int autoSave_;

	public static int currentSaveSlot_;

	public static long updateTime_;

	public static long drawTime_;

	public List<long[]> getTimeLogList_;

	public const int TIME_LOG_LIST_TYPE = 0;

	public const int TIME_LOG_LIST_EXE = 1;

	public const int TIME_LOG_LIST_GET = 2;

	public EventData[] eventData_;

	public Vector<DelayEvent> delayEvents_;

	private int eventParam_;

	public const string NEWS_NAME = "ハコニワタイムズ";

	public const int WINDOW_NONE = 0;

	public const int WINDOW_BASE = 1;

	public const int WINDOW_DIALOG = 2;

	public const int WINDOW_TALK = 3;

	public const int WINDOW_FULL = 4;

	public const int WINDOW_BASE_EX = 5;

	public static readonly int[][] WINDOW_SIZES;

	private static readonly int[] WINDOW_SEBS;

	public const int WINDOW_FLAG_CANCEL_BUTTON = 1;

	public const int WINDOW_FLAG_NO_EFFECT = 2;

	public const int COM_CHARA_SOFKO = 39;

	public const int COM_CHARA_ASSIST = 28;

	public const int COM_CHARA_KOUJI = 34;

	public const int COM_CHARA_STAFF_M = 37;

	public const int COM_CHARA_STAFF_F = 38;

	public const int COM_CHARA_PUMPKIN = 41;

	public const int COM_CHARA_WAIRO = 199;

	public const int COM_CHARA_KUMAX = 200;

	public const int COM_CHARA_CHIMPAN = 201;

	public const int COM_CHARA_ABUFARA = 202;

	public const int TIME_ZONE_EARLY_MORNING = 0;

	public const int TIME_ZONE_MORNING = 1;

	public const int TIME_ZONE_DAYTIME = 2;

	public const int TIME_ZONE_EVENING = 3;

	public const int TIME_ZONE_NIGHT = 4;

	public const int TIME_ZONE_MIDNIGHT = 5;

	public const int HOUR_EARLY_MORNING = 1;

	public const int HOUR_MORNING = 4;

	public const int HOUR_DAYTIME = 10;

	public const int HOUR_EVENING = 16;

	public const int HOUR_NIGHT = 19;

	public const int HOUR_MIDNIGHT = 23;

	public const int BuildButtonOk = 0;

	public const int BuildButtonInfo = 1;

	public const int BuildButtonBack = 2;

	public const int BuildButtonRotate = 3;

	public const int BuildButtonReplace = 4;

	public const int BuildButtonDestruct = 5;

	public const int BuildButtonSpeedUp = 6;

	public const int GAME_SPEED_NORMAL = 0;

	public const int GAME_SPEED_HIGH_SPEED = 1;

	public const int EVERYDAY = 0;

	public const int SUNDAY = 1;

	public const int MONDAY = 2;

	public const int TUESDAY = 3;

	public const int WEDNESDAY = 4;

	public const int THURSDAY = 5;

	public const int FRIDAY = 6;

	public const int SATURDAY = 7;

	public static readonly string[] WEEK_NAME;

	public static readonly long AD_TIME_MILLIS;

	public const int DRAW_HIGH = 0;

	public const int DRAW_LOW = 1;

	public const int AUTO_SAVE_HIGH = 0;

	public const int AUTO_SAVE_LOW = 1;

	public const int EVENT_CUT_OFF = 0;

	public const int EVENT_CUT_ON = 1;

	public static readonly string PRODUCT_GOLD_PASS_ID;

	public static readonly string PRODUCT_BEGINNER_CAMPAIGN_ID_AND;

	public static readonly string PRODUCT_MONTH_FIRST_ID_AND;

	public static readonly string PRODUCT_FIVE_DAY_ID_AND;

	public static readonly string NOT_ENOUGH_SHOP_ITEM_AND;

	public static readonly string PRODUCT_BEGINNER_CAMPAIGN_ID_IOS;

	public static readonly string PRODUCT_MONTH_FIRST_ID_IOS;

	public static readonly string PRODUCT_FIVE_DAY_ID_IOS;

	public static readonly string NOT_ENOUGH_SHOP_ITEM_IOS;

	public const int CURRENCY_POINT = 0;

	public const int CURRENCY_MONEY = 1;

	public const int CURRENCY_COIN = 2;

	public const string PointName = "ポイント";

	public const string MoneyName = "お金";

	public static readonly string[] CURRENCY_NAMES;

	public const int PointMax = 9999;

	public const int CoinMax = 19999;

	public const int CoinPaymentBorder = 9999;

	public bool reservedAllInit_;

	public int saveLine_;

	public const int STUDY_POINT1 = 0;

	public const int STUDY_POINT2 = 1;

	public const int STUDY_POINT3 = 2;

	public const int STUDY_POINT4 = 3;

	public const int FAMILY_NAME_MAX_LENGTH = 6;

	public const int FIRST_NAME_MAX_LENGTH = 6;

	public const int TOWN_NAME_MAX_LENGTH = 14;

	public static readonly int[] STUDY_POINT_LIST;

	public static readonly string[] STUDY_POINT_NAME;

	public const int RECALC_LIMIT_TIME = 1209600;

	public const int PVP_STATE_YET = 0;

	public const int PVP_STATE_WIN = 1;

	public const int PVP_STATE_LOSE = 2;

	public List<PvPTown_t> pvpTownBattleList_;

	public long pvpTownBattleUpdateTime_;

	public long pvpTownBattleLogCheckTime_;

	public const int BATTLE_LIST_MAX = 9;

	public List<PvPTownHistory_t> pvpTownBattleHistory_;

	public const int BATTLE_HISTORY_MAX = 30;

	public int autoSaveType;

	public const int AUTO_SAVE_TYPE_SYNC = 0;

	public const int AUTO_SAVE_TYPE_ASYNC = 1;

	public int pvpTownBattleBeforeExp_;

	public int pvpTownBattleVsIndex_;

	public int pvpTownBattleVsRate_;

	public List<int> netTownExeEvent_;

	public int createMapComment_;

	public int createMapDifficult_;

	public int createMapHelpTarget_;

	public int stackSupplyTicket_;

	public bool getSupplyTicketFlag_;

	public const int MAP_HELP_TARGET_ALL = 0;

	public const int MAP_HELP_TARGET_FRIEND = 1;

	public List<object> netTownChainList_;

	public int mailAlertCount_;

	public int netTownRanking_;

	public bool mainMemberChange_;

	public int chipPlaceAlphaMode_;

	public const int PLACE_ALPHA_NORMAL = 0;

	public const int PLACE_ALPHA_HARF = 1;

	public const int PLACE_ALPHA_CUT = 2;

	public bool eventCheckTownChange_;

	public const int WEEK_RANKING_BORDER = 4;

	public bool isLoadData_;

	public bool debugEngagement;

	public bool debugEvolution;

	public bool debugHouseHpRecover;

	public int debugForceHappeningChara;

	public int debugRealTimeChange;

	public bool debuginvitePresent;

	public bool debugHumanAlwayIcon;

	public bool debugNolimitVisit;

	public bool debugShopAllOpen;

	public bool debugAutoSaveInvalid;

	public bool debugPetVehicleOn;

	public bool debugTownPtConsole;

	public bool debugGoldPass;

	public bool debugNoBanCheck;

	public int buildingLevel_;

	public bool debugEnemyOff;

	public bool debugResetworld_;

	public int debugTutorial_;

	private object resSoundLock_;

	private int[] keyList;

	public int[] playSeTable_;

	public long[] playSeTime_;

	public List<int> stackPlaySe_;

	public int playSeCount_;

	private int[] playSeFinal_table;

	private object SaveSystemLockObj_;

	public static int COMP_OVER_UP;

	public static int COMP_OVER;

	public static int COMP_UNDER;

	public static int COMP_LESS;

	public static int COMP_EQUAL;

	public static int COMP_NOT_EQUAL;

	private int[] getEvenlyDivisionArea_tmp_;

	public int windowFrame_;

	private int[] transormTopView_tmp;

	private int[] getIsometricView_tmp;

	private int[] getCellCenter_tmp;

	private int[] getCellLocation_tmp;

	public const int ZSOP_TYPE_DYNAMIC = 0;

	public const int ZSOP_TYPE_STATIC = 1;

	public const int ZSOP_TYPE_END = 2;

	public const int ZSOP_ID = 0;

	public const int ZSOP_RES = 1;

	public const int ZSOP_DEPTH = 2;

	public const int ZSOP_SEB = 3;

	public const int ZSOP_FRAME = 4;

	public const int ZSOP_X = 5;

	public const int ZSOP_Y = 6;

	public const int ZSOP_W = 7;

	public const int ZSOP_H = 8;

	public const int ZSOP_SX = 9;

	public const int ZSOP_SY = 10;

	public const int ZSOP_SW = 11;

	public const int ZSOP_SH = 12;

	public const int ZSOP_LAYER = 13;

	public const int ZSOP_ALPHA = 14;

	public const int ZSOP_COLOR = 15;

	public const int ZSOP_ANGLE = 16;

	public const int ZSOP_IMG_RES = 17;

	public const int ZSOP_END = 18;

	private int[] zsortObjectSizes_;

	private int[][][] zsortObjects_;

	public int depthLayerMax_;

	private int frame_;

	public const int GOBJTYPE_CHIP = 0;

	public const int GOBJTYPE_BUILD = 1;

	public const int GOBJTYPE_NIGHT = 2;

	public static int GOBJTYPEBITS_ALL;

	private Matrix matrix_;

	public int maxDepthLayer_;

	private int[] getBRectSeb_tmp;

	private int[] crossPointTmp_;

	private int[] drawCommand_tmp;

	private static int[][] fukidashiSprites_;

	public const int EMOTION_TYPE_NORMAL = 0;

	public const int EMOTION_TYPE_ENJOY = 1;

	public const int EMOTION_TYPE_SURPRISE = 2;

	public const int EMOTION_TYPE_NORMAL2 = 3;

	private HashSet<Entity> buildingList_;

	private int EventExeLoop_;

	private static DateTime dtNow;

	public string[] tmpNameStr_;

	public const int HERO_CHARA_KEY_ID = 0;

	public const int HERO_CHARA_KEY_FAMILY_NAME = 1;

	public const int HERO_CHARA_KEY_FIRST_NAME = 2;

	public const int HERO_CHARA_KEY_STAMINA = 3;

	public const int HERO_CHARA_KEY_IQ = 4;

	public const int HERO_CHARA_KEY_LEAN = 5;

	public const int HERO_CHARA_KEY_CHARM = 6;

	public const int HERO_CHARA_KEY_TALENT = 7;

	private object[] heroData_;

	private int SpecialStatureCount_;

	private const long BASE_TIME = 1473033600L;

	private const int helfSec = 43200;

	public const int VERSION_UPDATE_EVENT_MAP_DIFFICULT = 12;

	public const int VERSION_UPDATE_EVENT_MAP_HELP_TARGET = 19;

	private static readonly DateTime UNIX_EPOCH;

	public int blurFrame_;

	public bool debugMode;

	public const int BUTTON_ACCOUNTDELETE_VALUE = 20220808;

	private const int INITIAL_COIN_NUM = 0;

	public const int RESEARCH_SPEED_UP_PRICE = 5;

	[Obsolete("未使用", true)]
	public const int EXPAND_SPEED_UP_PRICE = 10;

	public const int IOS_HIGHSPEED_MODE_BUY_PRICE = 500;

	public const int TOWN_LEVEL_UP_COIN_NUM = 5;

	public const int EVENT_FIRST_GAME_START = 0;

	public const int EVENT_MOVE_IN_ANNOUNCE_FIRST = 1;

	public const int EVENT_MOVE_IN_ANNOUNCE = 2;

	public const int EVENT_INVAITE_PRESENT = 3;

	public const int EVENT_INVAITE_CONSTRUCTION_FIRST = 4;

	public const int EVENT_DREAM_ANNOUNCE = 5;

	public const int EVENT_FIRST_GET_RENT_BEFORE = 6;

	public const int EVENT_FIRST_GET_RENT_AFTER = 7;

	public const int EVENT_GET_RENT_BEFORE = 8;

	public const int EVENT_GET_RENT_AFTER = 9;

	public const int EVENT_GET_RENT_NO_HOUSE = 10;

	public const int EVENT_FIRST_LAND_PRICE_BEFORE = 11;

	public const int EVENT_FIRST_LAND_PRICE_AFTER = 12;

	public const int EVENT_LAND_PRICE_BEFORE = 13;

	public const int EVENT_LAND_PRICE_AFTER = 14;

	public const int EVENT_OUT_OF_RANKING_TALK = 15;

	public const int EVENT_TOWN_LOCK_TALK = 16;

	public const int EVENT_TOUCH_MINI_ANGEL = 17;

	public const int EVENT_MINI_ANGEL_SLOT_BEFORE = 18;

	public const int EVENT_MINI_ANGEL_SLOT_AFTER = 19;

	public const int EVENT_TOUCH_ANGEL = 20;

	public const int EVENT_ANGEL_SLOT_BEFORE = 21;

	public const int EVENT_ANGEL_SLOT_AFTER = 22;

	public const int EVENT_TOUCH_DEVIL = 23;

	public const int EVENT_DEVIL_SLOT_BEFORE = 24;

	public const int EVENT_DEVIL_SLOT_AFTER = 25;

	public const int EVENT_NOT_JOB_CHANGE = 26;

	public const int EVENT_HISCORE_BEFORE = 27;

	public const int EVENT_HISCORE_AFTER = 28;

	public const int EVENT_MISSION_SUCCESS = 29;

	public const int EVENT_MISSION_FAIURE = 30;

	public const int EVENT_TOWN_PROJ_BEFORE = 31;

	public const int EVENT_TOWN_PROJ_AFTER = 32;

	public const int EVENT_NET_TOWN_NO_PORT = 33;

	public const int EVENT_SHOP_LEVEL_UNLOCK = 34;

	public const int EVENT_MOVIN_HUMAN = 35;

	public const int EVENT_SAD_EVENT = 36;

	public const int EVENT_LOT_ITEM = 37;

	public const int EVENT_USE_ITEM = 38;

	public const int EVENT_DREAM_COMP = 39;

	public const int EVEN_OUT_OF_RANKING = 40;

	public const int EVEN_MAPCHIP_GET = 41;

	public const int EVEN_GENERAL_GET = 42;

	public const int EVENT_DAIA_GET = 43;

	public const int EVENT_MARRIAGE_BONUS = 44;

	public const int EVENT_DAIA_PAYMENT_WARNING = 45;

	public const int EVENT_FIRST_INVITE_SELECT_BUILD_START = 46;

	public const int EVENT_FIRST_INVITE_SELECT_BUILD_END = 47;

	public const int EVENT_FIRST_OFFICE_BUILD = 48;

	public const int EVENT_FIRST_NATURE_POINT_BUILD = 49;

	public const int EVENT_FIRST_HOUSE_POINT_BUILD = 50;

	public const int EVENT_FIRST_SHOP_POINT_BUILD = 51;

	public const int EVENT_FIRST_MOVE_IN_STUDENT = 52;

	public const int EVENT_FIRST_MOVE_IN_ELDERLY = 53;

	public const int EVENT_FIRST_ACCESS_TROPHY_MENU = 54;

	public const int EVENT_FIRST_ACCESS_NET_TOWN_MODE = 55;

	public const int EVENT_FIRST_ACCESS_SHOP = 56;

	public const int EVENT_FIRST_BUY_INDUSTRY = 57;

	public const int EVENT_FIRST_OPEN_INDUSTRY = 58;

	public const int EVENT_FIRST_HAPPEN_ANGEL = 59;

	public const int EVENT_FIRST_HAPPEN_MINI_ANGEL = 60;

	public const int EVENT_FIRST_HAPPEN_DEVIL = 61;

	public const int EVENT_FIRST_ACCESS_MISSION = 62;

	public const int EVENT_FIRST_ACCESS_ITEM_CREATE = 63;

	public const int EVENT_FIRST_ACCESS_ITEM_LIST = 64;

	public const int EVENT_FIRST_NET_TOWN_BUILD = 65;

	public const int EVENT_FIRST_NET_TOWN_CALL = 66;

	public const int EVENT_FIRST_NET_TOWN_UPDATE = 67;

	public const int EVENT_FIRST_NET_TOWN_MEMBER = 68;

	public const int EVENT_FIRST_NET_TOWN_BACK = 69;

	public const int EVENT_FIRST_NET_TOWN_REWARD = 70;

	public const int EVENT_OPEN_ITEM_CREATE = 71;

	public const int EVENT_RECEIVE_TROPHY = 72;

	public const int EVENT_REST_NET_TICKET = 73;

	public const int EVENT_NET_TOWN_FIRST_EVENT_START = 74;

	public const int EVENT_NET_TOWN_SECOND_EVENT_START = 75;

	public const int EVENT_NET_TOWN_THIRD_EVENT_START = 76;

	public const int EVENT_FIRST_RANKUP_CHALLENGE = 77;

	public const int EVENT_FIRST_HOUSE_GRADE_UP = 78;

	public const int EVENT_FIRST_VIHEICLE = 79;

	public const int EVENT_FIRST_VIHEICLE_ROAD_WAY = 80;

	public const int EVENT_FIRST_GET_ANIMAL = 81;

	public const int EVENT_FIRST_USED_PARK = 82;

	public const int EVENT_FIRST_USED_OFFICE = 83;

	public const int EVENT_FIRST_ALREADY_SHOPS = 84;

	public const int EVENT_FIRST_REST_NO_OFFICE = 85;

	public const int EVENT_FIRST_TOURISM_PORTS = 86;

	public const int EVENT_FIRST_LEARNING = 87;

	public const int EVENT_FIRST_HOPE_JOB_CHANGE = 88;

	public const int EVENT_FIRST_ACTION_PROPOSE = 89;

	public const int EVENT_FIRST_ACTION_DREAM = 90;

	public const int EVENT_FIRST_ACTION_CONTEST = 91;

	public const int EVENT_OPEN_AREA_CHALLENGE_START = 92;

	public const int EVENT_OPEN_AREA_CHALLENGE_FAILURE = 93;

	public const int EVENT_OPEN_AREA_CHALLENGE_SUCCESS = 94;

	public const int EVENT_OPEN_AREA_CHALLENGE_24_LIMIT = 95;

	public const int EVENT_NET_TOWN_CHANGE_END = 96;

	public const int EVENT_NET_TOWN_CHANGE_START = 97;

	public const int EVENT_FIRST_TOURISM_APPEAR = 98;

	public const int EVENT_FIRST_SHARE_BONUS = 99;

	public const int EVENT_SHARE_BONUS = 100;

	public const int EVENT_FIRST_REVIEW_BONUS = 101;

	public const int EVENT_FIRST_TOWN_BATTLE = 102;

	public const int EVENT_FIRST_TOWN_BATTLE_VICTOR = 103;

	public const int EVENT_FIRST_TOWN_BATTLE_DEFEAT = 104;

	public const int EVENT_FIRST_TOWN_BATTLE_BUILDING_SHUTDOWN = 105;

	public const int EVENT_FIRST_INVITE_AUTO_BUILD_START = 106;

	public const int EVENT_FIRST_INVITE_AUTO_BUILD_END = 107;

	public const int EVENT_TOWN_BATTLE_NO_BUILDING = 108;

	public const int EVENT_LACK_TICKET_GO_NET_TOWN = 109;

	public const int EVENT_CONTEST_LOSE = 110;

	public const int EVENT_GET_ITEM = 111;

	public const int EVENT_NET_TOWN_NONE_TOURISM_PORTS = 112;

	public const int EVENT_FIRST_COMBI_REARCH = 113;

	public const int EVENT_WEEK_RANKING_RESULT = 114;

	public const int EVENT_WEEK_RANKING_PASSED_MISS = 115;

	public const int EVENT_FIRST_VEHICLE_GET_BUILDING = 116;

	public const int EVENT_FIRST_EVOLUTION_TALK = 117;

	public const int EVENT_RESIDENTS_FULL = 118;

	public const int EVENT_CAN_NOT_CALLENGE_LAND_TODAY = 119;

	public const int EVENT_TOWN_RANK_MAX = 120;

	public const int EVENT_LOST_MY_HOUSE = 121;

	public const int EVENT_FIRST_BUYED_GOLD_PASS = 122;

	public const int EVENT_FRIEND_LAND_PRICE_BEFORE = 123;

	public const int EVENT_FRIEND_LAND_PRICE_AFTER = 124;

	public const int EVENT_FIRST_PVP_TOWN_BATTLE = 125;

	public const int EVENT_FIRST_PVP_TOWN_BATTLE_START = 126;

	public const int EVENT_FIRST_PVP_TOWN_BATTLE_END = 127;

	public const int EVENT_GAME_START_FIRST = 150;

	public const int EVENT_FIRST_MOVEIN_HUMAN = 152;

	public const int EVENT_FIRST_HAPPEN_MINI_ANGEL2 = 156;

	public const int EVENT_TOUCH_MINI_ANGEL2 = 157;

	public const int EVENT_MINI_ANGEL2_SLOT_BEFORE = 158;

	public const int EVENT_MINI_ANGEL2_SLOT_AFTER = 159;

	public static readonly int DEF_COLOR_BLACK;

	public static readonly int DEF_COLOR_WHITE;

	public static readonly int DEF_COLOR_BROWN;

	public static readonly int DEF_COLOR_BROWN2;

	public static readonly int DEF_COLOR_LIGHT_BROWN;

	public static readonly int DEF_COLOR_DARK_AQUA;

	public static readonly int DEF_COLOR_AQUA;

	public static readonly int DEF_COLOR_LIGHT_AQUA;

	public static readonly int DEF_COLOR_DEEP_BLUE;

	public static readonly int DEF_COLOR_GRAY;

	public static readonly int DEF_COLOR_GRAY2;

	public static readonly int DEF_COLOR_GRAY3;

	public static readonly int DEF_COLOR_GRAY4;

	public static readonly int DEF_COLOR_GRAY5;

	public static readonly int DEF_COLOR_GRAY6;

	public static readonly int DEF_COLOR_LIGHT_GRAY;

	public static readonly int DEF_COLOR_DARK_GRAY;

	public static readonly int DEF_COLOR_DARK_BLUE;

	public static readonly int DEF_COLOR_ORANGE;

	public static readonly int DEF_COLOR_LIGHT_BEIGE;

	public static readonly int DEF_COLOR_GREEN;

	public static readonly int DEF_COLOR_YELLOW_GREEN;

	public static readonly int DEF_COLOR_BLUE;

	public static readonly int DEF_COLOR_BLUE2;

	public static readonly int DEF_COLOR_BLUE3;

	public static readonly int DEF_COLOR_BLUE4;

	public static readonly int DEF_COLOR_PALE_BLUE;

	public static readonly int DEF_COLOR_PALE_BLUE2;

	public static readonly int DEF_COLOR_PALE_BLUE3;

	public static readonly int DEF_COLOR_INDIGO;

	public static readonly int DEF_COLOR_INDIGO2;

	public static readonly int DEF_DEEP_GREEN;

	public static readonly int DEF_COLOR_RED;

	public static readonly int DEF_COLOR_RED2;

	public static readonly int DEF_COLOR_DARK_RED;

	public static readonly int DEF_COLOR_YELLOW;

	public static readonly int DEF_COLOR_YELLOW2;

	public static readonly int DEF_COLOR_YELLOW3;

	public static readonly int DEF_COLOR_DARK_YELLOW;

	public static readonly int DEF_CURSOR_COLOR;

	public static readonly int DEF_CHARA_SHADOW_COLOR;

	public static readonly int DEF_CHARA_LIGHT_SHADOW_COLOR;

	public static readonly int DEF_SCROLL_BAR_BORDER_COLOR;

	public static readonly int DEF_SCROLL_BAR_BG_COLOR;

	public static readonly int DEF_SCROLL_BAR_KNOB_BORDER_COLOR;

	public static readonly int DEF_SCROLL_BAR_KNOB_BG_COLOR;

	public static readonly int DEF_WINDOW_TITLE_BOLD_COLOR;

	public static readonly int COLOR_COMMAND_BG;

	public static readonly int COLOR_COMMAND_TEXT;

	public static readonly int ColorBlack;

	public static readonly int ColorDarkGray;

	public static readonly int ColorGray;

	public static readonly int ColorLightGray;

	public static readonly int ColorWhite;

	public static readonly int ColorRed;

	public static readonly int ColorBlue;

	public static readonly int ColorBrown;

	public static readonly int ColorYellow;

	public static readonly int ColorOrange;

	public static readonly int COLOR_SELECT_BG;

	public static readonly int COLOR_SELECT_TEXT;

	public const int RESCOM_IMG_ICON_ITEM = 45;

	public const int RESCOM_IMG_TRAIN_ICON = 96;

	public const int RESCOM_IMG_TEST = 111;

	public const int RESCOM_IMG_EFFECT_00 = 126;

	public const int RESCOM_SEB_CURSOR = 0;

	public const int RESCOM_SEB_CURSOR_NO = 1;

	public const int RESCOM_SEB_FINGER = 2;

	public const int RESCOM_SEB_FINGER_L = 3;

	public const int RESCOM_SEB_FINGER_R = 4;

	public const int RESCOM_SEB_TOP_BAR = 5;

	public const int RESCOM_SEB_NUM_BLUE_X2 = 6;

	public const int RESCOM_SEB_LINE = 7;

	public const int RESCOM_SEB_SCROLL_ARW = 8;

	public const int RESCOM_SEB_FUKIDASHI_BACK = 10;

	public const int RESCOM_SEB_MENU_FRAME = 11;

	public const int RESCOM_SEB_MENU_BUTTON = 12;

	public const int RESCOM_SEB_MENU_MINI = 13;

	public const int RESCOM_SEB_MENU_SIDE = 14;

	public const int RESCOM_SEB_MENU_SIDE_SELECT = 15;

	public const int RESCOM_SEB_WIDNOW_BASE = 16;

	public const int RESCOM_SEB_BUILD_MENU_BUTTON = 17;

	public const int RESCOM_SEB_BUILD_MENU_BACK_00 = 18;

	public const int RESCOM_SEB_TALK_WINDOW_BASE = 19;

	public const int RESCOM_SEB_DIALOG_BASE = 20;

	public const int RESCOM_SEB_ROLLMONEY = 21;

	public const int RESCOM_SEB_NUM_L_00_X2 = 22;

	public const int RESCOM_SEB_NUM_S_02_X2 = 23;

	public const int RESCOM_SEB_DAY = 24;

	public const int RESCOM_SEB_NUM_M_02_X2 = 25;

	public const int RESCOM_SEB_NUM_BLUE = 26;

	public const int RESCOM_SEB_EXPAND_TYPE_SELECT = 27;

	public const int RESCOM_SEB_FUKIDASHI_BACK_01 = 28;

	public const int RESCOM_SEB_NUMBER_CIRCLE = 29;

	public const int RESCOM_SEB_WALLPAPER_00 = 30;

	public const int RESCOM_SEB_BUTTON_BASE = 32;

	public const int RESCOM_SEB_CANCEL_BUTTON = 33;

	public const int RESCOM_SEB_ROLLMONEY_MINI = 34;

	public const int RESCOM_SEB_EXPAND_MATERIAL = 35;

	public const int RESCOM_SEB_PLUS_BUTTON = 36;

	public const int RESCOM_SEB_CHARA_WAIT_UP = 38;

	public const int RESCOM_SEB_CHARA_WAIT_DOWN = 39;

	public const int RESCOM_SEB_ARW_L = 40;

	public const int RESCOM_SEB_CHARA_JUMP = 41;

	public const int RESCOM_SEB_CHARA_CLAP_UP = 43;

	public const int RESCOM_SEB_COIN = 46;

	public const int RESCOM_SEB_PUSH = 47;

	public const int RESCOM_SEB_NEWS_TITLE = 48;

	public const int RESCOM_SEB_ARW_UD = 49;

	public const int RESCOM_SEB_LAMP_MINI = 50;

	public const int RESCOM_SEB_COIN_SHOP_STAND = 51;

	public const int RESCOM_SEB_NUM_YELLOW = 52;

	public const int RESCOM_SEB_MAI = 53;

	public const int RESCOM_SEB_COIN_FLASH = 54;

	public const int RESCOM_SEB_COIN_MINI = 55;

	public const int RESCOM_SEB_ICON_ATTRIBUTE = 56;

	public const int RESCOM_SEB_CLOCK_HAND = 57;

	public const int RESCOM_SEB_ICON_GENERATION = 58;

	public const int RESCOM_SEB_GENDER = 59;

	public const int RESCOM_SEB_SATISFACTION_GAUGE = 60;

	public const int RESCOM_SEB_INFO_INPUT_ICON = 61;

	public const int RESCOM_SEB_LOCK = 62;

	public const int RESCOM_SEB_SELECT_BUTTON = 63;

	public const int RESCOM_SEB_MAP_SELECT_BG = 64;

	public const int RESCOM_SEB_NEW = 65;

	public const int RESCOM_SEB_CURRENT = 66;

	public const int RESCOM_SEB_UNDERGROUND = 67;

	public const int RESCOM_SEB_CHANGE_ARROW = 68;

	public const int RESCOM_SEB_HEART = 69;

	public const int RESCOM_SEB_TRAIN_BOX = 70;

	public const int RESCOM_SEB_AFFINITY_BACK = 71;

	public const int RESCOM_SEB_SKEW_ARROW = 72;

	public const int RESCOM_SEB_TRAIN_SET_GROUND = 73;

	public const int RESCOM_SEB_ICON_GENERATION2 = 74;

	public const int RESCOM_SEB_TRAIN_CURSOR_EMPTY = 75;

	public const int RESCOM_SEB_FRAME = 76;

	public const int RESCOM_SEB_NUM_S_02 = 77;

	public const int RESCOM_SEB_NUM_M_02 = 78;

	public const int RESCOM_SEB_STAR = 79;

	public const int RESCOM_SEB_TRAIN_SIDE = 80;

	public const int RESCOM_SEB_GENERATION_FRAME = 81;

	public const int RESCOM_SEB_GENERATION_STR = 82;

	public const int RESCOM_SEB_SPEED_UP_BUTTON = 83;

	public const int RESCOM_SEB_ATO = 84;

	public const int RESCOM_SEB_INVEST_BUTTON = 85;

	public const int RESCOM_SEB_EXP = 86;

	public const int RESCOM_SEB_LEVEL_UP = 87;

	public const int RESCOM_SEB_INVEST_GAUGE = 88;

	public const int RESCOM_SEB_NEWS_MINI_ICON = 89;

	public const int RESCOM_SEB_MAP_BG = 90;

	public const int RESCOM_SEB_CHARA_SAD = 91;

	public const int RESCOM_SEB_MAX = 92;

	public const int RESCOM_SEB_MENU_STATUS_FRAME_00 = 93;

	public const int RESCOM_SEB_RANKING_BG = 94;

	public const int RESCOM_SEB_NEW_RECORD = 95;

	public const int RESCOM_SEB_RANKING_LIST_FRAME = 96;

	public const int RESCOM_SEB_RANKING_RECORD_FRAME = 97;

	public const int RESCOM_SEB_RECRUIT_BG = 98;

	public const int RESCOM_SEB_NUM_S_01 = 99;

	public const int RESCOM_SEB_ICON_DAY_OF_WEEK = 100;

	public const int RESCOM_SEB_MANUAL_BG = 101;

	public const int RESCOM_SEB_MANUAL_TRAIN = 102;

	public const int RESCOM_SEB_HIGHSCORE_BG = 103;

	public const int RESCOM_SEB_TRAIN_ICON = 104;

	public const int RESCOM_SEB_BG3 = 105;

	public const int RESCOM_SEB_SEASON = 106;

	public const int RESCOM_SEB_SALE = 107;

	public const int RESCOM_SEB_FRONT = 108;

	public const int RESCOM_SEB_APPLY_FRAME = 109;

	public const int RESCOM_SEB_NUM_S_03 = 110;

	public const int RESCOM_SEB_NUM_M_02_RED = 111;

	public const int RESCOM_SEB_NUM_RED = 112;

	public const int RESCOM_SEB_FUKIDASHI_BACK_2 = 113;

	public const int RESCOM_SEB_HOME = 114;

	public const int RESCOM_SEB_RESEARCH_ICON = 115;

	public const int RESCOM_SEB_NO_TARGET = 116;

	public const int RESCOM_SEB_LV_MINI = 117;

	public const int RESCOM_SEB_ITEM_SLOT_MINI = 118;

	public const int RESCOM_SEB_SEASON_AFFINITY = 119;

	public const int RESCOM_SEB_SEASON_STRS = 120;

	public const int RESCOM_SEB_NUM_RED_X2 = 121;

	public const int RESCOM_SEB_MONEY_HP = 122;

	public const int RESCOM_SEB_BOKAN = 123;

	public const int RESCOM_SEB_GET_L = 124;

	public const int RESCOM_SEB_EFFECT_00 = 125;

	public const int RESCOM_SEB_CHARA_WAIT_LEFT = 126;

	public const int RESCOM_SEB_CHARA_WAIT_FRONT = 127;

	public const int RESCOM_SEB_UPPER_UNDER_AFFINITY = 128;

	public const int RESCOM_SEB_MISSION_BUTTON = 129;

	public const int RESCOM_SEB_MISSION_GAUGE = 130;

	public const int RESCOM_SEB_MISSION_FRAME = 131;

	public const int RESCOM_SEB_MISSION = 132;

	public const int RESCOM_SEB_NUM_M_03 = 133;

	public const int RESCOM_SEB_CANCEL_BUTTON_S = 134;

	public const int RESCOM_SEB_LIMIT_UP = 135;

	public const int RESCOM_SEB_LOCK_MINI = 136;

	public const int RESCOM_SEB_RESEARCHER_MARK = 137;

	public const int RESCOM_SEB_SHORTAGE = 138;

	public const int RESCOM_SEB_COCO = 139;

	public const int RESCOM_SEB_EVENT_CHARAS = 140;

	public const int RESCOM_SEB_BG_NORMAL = 141;

	public const int RESCOM_SEB_HELP_00 = 142;

	public const int RESCOM_SEB_NUM_S_02_BLUE_X2 = 143;

	public const int RESCOM_SEB_CURRENCY_TYPE = 144;

	public const int RESCOM_SEB_INTERVAL_BONUS = 145;

	public const int RESCOM_SEB_MAX_MINI = 146;

	public const int RESCOM_SEB_DIALOG_BUTTON = 147;

	public const int RESCOM_SEB_AFFINITY_HEART = 148;

	public const int RESCOM_SEB_FULL_WINDOW_BASE = 149;

	public const int RESCOM_SEB_JOB_LEVEL = 160;

	public const int RESCOM_SEB_JOB_LEVEL_GAUGE = 161;

	public const int RESCOM_SEB_WALLET = 162;

	public const int RESCOM_SEB_MAX2 = 163;

	public const int RESCOM_SEB_POFILE_GAUGE = 164;

	public const int RESCOM_SEB_RANK_X2 = 165;

	public const int RESCOM_SEB_BUTTOM_GENERAL = 166;

	public const int RESCOM_SEB_MOVE_STATUS = 167;

	public const int RESCOM_SEB_ITEM_SET = 168;

	public const int RESCOM_SEB_INVEST_ICON = 169;

	public const int RESCOM_SEB_FACILITY = 170;

	public const int RESCOM_SEB_EFFECT2 = 171;

	public const int RESCOM_SEB_BUTTOM_GENERAL_L = 172;

	public const int RESCOM_SEB_NOW = 173;

	public const int RESCOM_SEB_FIRST = 174;

	public const int RESCOM_SEB_REAL_MONEY = 175;

	public const int RESCOM_SEB_PEPAR_STOME = 176;

	public const int RESCOM_SEB_NEW_BIG = 177;

	public const int RESCOM_SEB_BG_HAPPY_00 = 178;

	public const int RESCOM_SEB_FULL_WND_CHIP = 179;

	public const int RESCOM_SEB_DATA_ICON = 180;

	public const int RESCOM_SEB_ICON_TROPHY = 181;

	public const int RESCOM_SEB_TIME_ICON = 182;

	public const int RESCOM_SEB_POPUP_BASE = 183;

	public const int RESCOM_SEB_MONEY = 184;

	public const int RESCOM_SEB_WALLET_IN = 185;

	public const int RESCOM_SEB_GET_M = 186;

	public const int RESCOM_SEB_ST_CHANGE_ARROW = 187;

	public const int RESCOM_SEB_ST_CHANGE_BASE = 188;

	public const int RESCOM_SEB_ST_CHANGE_TEXT = 189;

	public const int RESCOM_SEB_ST_CHANGE_EFFECT = 190;

	public const int RESCOM_SEB_AURA = 191;

	public const int RESCOM_SEB_EFFECT3 = 192;

	public const int RESCOM_SEB_MAX_X4 = 193;

	public const int RESCOM_SEB_ITEM_TAG = 194;

	public const int RESCOM_SEB_SHOP_CONTENT = 195;

	public const int RESCOM_SEB_LOADING = 196;

	public const int RESCOM_SEB_NET_POINT_ICON = 197;

	public const int RESCOM_SEB_GUEST_NUMBER = 198;

	public const int RESCOM_SEB_NET_TICKET_ICON = 199;

	public const int RESCOM_SEB_CONNECT_BG = 200;

	public const int RESCOM_SEB_BUTTOM_GENERAL2 = 201;

	public const int RESCOM_SEB_TALK_CHARAS = 202;

	public const int RESCOM_SEB_TUTO_ICON = 203;

	public const int RESCOM_SEB_TUTO_FRAME = 204;

	public const int RESCOM_SEB_TOUCH = 205;

	public const int RESCOM_SEB_SALE2 = 206;

	public const int RESCOM_SEB_AUTO_SAVE = 207;

	public const int RESCOM_SEB_NOT_ENOUGH = 208;

	public const int RESCOM_SEB_ITEM_EQUIP = 209;

	public const int RESCOM_SEB_KAIRO_MENU1 = 210;

	public const int RESCOM_SEB_KAIRO_MENU2 = 211;

	public const int RESCOM_SEB_NEWS_POP_BG = 212;

	public const int RESCOM_SEB_NEWS_POP_CHARA = 213;

	public const int RESCOM_SEB_EX_CONTENTS = 214;

	public const int RESCOM_SEB_CHALLENGE_BUTTON = 215;

	public const int RESCOM_SEB_TOP_ANNOUNCE = 216;

	public const int RESCOM_SEB_COMP_EMBLEM = 217;

	public const int RESCOM_SEB_KAIRO_MENU2_02 = 218;

	public const int RESCOM_SEB_FAQ = 219;

	public const int RESCOM_SEB_WIDNOW_BASE2 = 220;

	public const int RESCOM_SEB_JOB_CHANGE_BG = 221;

	public const int RESCOM_SEB_CONTEST_POINT = 222;

	public const int RESCOM_SEB_NUM_S_02_BLUE = 223;

	public const int RESCOM_SEB_KAIRO_SOFUKO = 224;

	public const int RESCOM_SEB_KAIRO_PT_BASE = 225;

	public const int RESCOM_SEB_LOGIN_BG = 226;

	public const int RESCOM_SEB_BUILD_FRAME = 227;

	public const int RESCOM_SEB_KAIRO_PT_ICON = 228;

	public const int RESCOM_SEB_LAND_PRICE_RANK_BG = 229;

	public const int RESCOM_SEB_GOLD_PASS_GUIDE_BUTTON = 230;

	public const int RESCOM_SEB_NEW_FIND_BG = 231;

	public const int RESCOM_SEB_DEGREE_BG = 232;

	public const int RESCOM_SEB_DEGREE_ICON = 233;

	public const int RESCOM_SEB_CONTEST_MASTER = 234;

	public const int RESCOM_SEB_CONTEST_ICON = 235;

	public const int RESCOM_SEB_ARROW = 236;

	public const int RESCOM_SEB_PVP_TOWN_BATTLE = 237;

	public const int RESCOM_SEB_FRIEND_BUTTON1 = 238;

	public const int RESCOM_IMG_MOVE_STATUS = 167;

	public const int RESCOM_IMG_ITEMICON = 172;

	public const int RESCOM_IMG_TOP_BAR_GAUGE = 188;

	public const int RESCOM_IMG_NOTICE_DAIASHOP = 249;

	public const int RESCOM_SEB_NUM18 = 999;

	public const int RESNUM_SEB_NUM_GREEN_M_00_X4 = 0;

	public const int RESNUM_SEB_NUM_RED_M_00_X4 = 1;

	public const int RESNUM_SEB_NUM_GREEN_L_00_X4 = 2;

	public const int RESNUM_SEB_NUM_RED_L_00_X4 = 3;

	public const int RESNUM_SEB_NUM_BLUE_00 = 4;

	public const int RESGAME_IMG_BACK = 70;

	public const int RESGAME_SEB_SELECT_FRAME = 0;

	public const int RESGAME_SEB_BACK_ALPHA = 1;

	public const int RESGAME_SEB_BUILD_BUTTON = 2;

	public const int RESGAME_SEB_EXPAND_ARROW = 3;

	public const int RESGAME_SEB_POPUP = 4;

	public const int RESGAME_SEB_AREA_CURSOR = 5;

	public const int RESGAME_SEB_EXTEND = 6;

	public const int RESGAME_SEB_CUSTOMER_LVUP_FRAME = 7;

	public const int RESGAME_SEB_PRESENT_BOX = 8;

	public const int RESGAME_SEB_EXCLAMATION_MARK = 9;

	public const int RESGAME_SEB_FLARE = 10;

	public const int RESGAME_SEB_FLOOR_LABEL = 11;

	public const int RESGAME_SEB_FLOOR_BUTTON = 12;

	public const int RESGAME_SEB_BUILD_BUTTON_01 = 13;

	public const int RESGAME_SEB_SELECT_ROUTE_BUTTON = 14;

	public const int RESGAME_SEB_MAIL = 15;

	public const int RESGAME_SEB_MONTHLY_REPORT_BG = 16;

	public const int RESGAME_SEB_SEASON_BG = 17;

	public const int RESGAME_SEB_MINI_BUTTON = 18;

	public const int RESGAME_SEB_PASSENGER_NUM = 19;

	public const int RESGAME_SEB_GAME_SPEED_BUTTON = 20;

	public const int RESGAME_SEB_VISITOR_LIST = 21;

	public const int RESGAME_SEB_LV = 22;

	public const int RESGAME_SEB_LEVEL_UP_MINI = 23;

	public const int RESGAME_SEB_EFFECT_00 = 24;

	public const int RESGAME_SEB_COMPLETE = 25;

	public const int RESGAME_SEB_INFLUENCE_EFFECT = 26;

	public const int RESGAME_SEB_INFLUENCE_UP = 27;

	public const int RESGAME_SEB_INFLUENCE_DOWN = 28;

	public const int RESGAME_SEB_PARAM_STR = 29;

	public const int RESGAME_SEB_SOLD_OUT = 30;

	public const int RESGAME_SEB_DEBUG = 31;

	public const int RESGAME_SEB_MONEY_JUMP = 32;

	public const int RESGAME_SEB_CUSTOMER_STATE = 33;

	public const int RESGAME_SEB_NUM_PLATFORM = 34;

	public const int RESGAME_SEB_REWARD_GAUGE = 35;

	public const int RESGAME_SEB_REWARD_ICON = 36;

	public const int RESGAME_SEB_COLLECT_FUKIDASHI = 37;

	public const int RESGAME_SEB_TIME_GAUGE = 38;

	public const int RESGAME_SEB_POINT_GET_BG = 39;

	public const int RESGAME_SEB_ITEM_GET = 40;

	public const int RESGAME_SEB_ITEM_GET_FRAME = 41;

	public const int RESGAME_SEB_NARROW = 42;

	public const int RESGAME_SEB_RETURN_REASON = 43;

	public const int RESGAME_SEB_FARE_UP = 44;

	public const int RESGAME_SEB_FARE_UP_FRAME = 45;

	public const int RESGAME_SEB_FARE_UP_PLATFORM = 46;

	public const int RESGAME_SEB_FARE_UP_ALL = 47;

	public const int RESGAME_SEB_CLEANING = 48;

	public const int RESGAME_SEB_ITEM_LABEL = 49;

	public const int RESGAME_SEB_POPULATION_GAUGE = 50;

	public const int RESGAME_SEB_UP = 51;

	public const int RESGAME_SEB_WICKET_OPEN = 52;

	public const int RESGAME_SEB_WICKET_CLOSE = 53;

	public const int RESGAME_SEB_FIND_NEW_RESEARCH = 54;

	public const int RESGAME_SEB_DIR_ARROW = 55;

	public const int RESGAME_SEB_LOCATION_AFFINITY = 56;

	public const int RESGAME_SEB_EXPAND_AREA_NUM_FRAME = 57;

	public const int RESGAME_SEB_AFFINITY_BALL = 59;

	public const int RESGAME_SEB_FEVER_GAUGE_00 = 60;

	public const int RESGAME_SEB_FEVER_BUTTON = 61;

	public const int RESGAME_SEB_FEVER_METER = 62;

	public const int RESGAME_SEB_FEVER_EFFECT_00 = 63;

	public const int RESGAME_SEB_FEVER_EFFECT_01 = 64;

	public const int RESGAME_SEB_FULL = 65;

	public const int RESGAME_SEB_TUTORIAL_FRAME = 66;

	public const int RESGAME_SEB_VIP = 67;

	public const int RESGAME_SEB_VIP_BUTTON = 68;

	public const int RESGAME_SEB_FRONT_CUT_BUTTON = 69;

	public const int RESGAME_SEB_STATUS_BAR_00_X2 = 70;

	public const int RESGAME_SEB_MENU_BUTTON_X4 = 71;

	public const int RESGAME_SEB_SUB_MENU = 72;

	public const int RESGAME_SEB_EVENT_BG = 73;

	public const int RESGAME_SEB_INDUSTRY = 74;

	public const int RESGAME_SEB_PRESENT = 75;

	public const int RESGAME_SEB_SLOT_BG = 76;

	public const int RESGAME_SEB_OPENING_EVENT_RANK_BOX = 77;

	public const int RESGAME_SEB_OPENING_EVENT_TEXT_BOX = 78;

	public const int RESGAME_SEB_STAMINA_HART = 79;

	public const int RESGAME_SEB_TOWN_PROJ_BG = 80;

	public const int RESGAME_SEB_TOWN_PROJ_BG2 = 81;

	public const int RESGAME_SEB_IN_BULDING = 82;

	public const int RESGAME_SEB_CLOUD_SHADOW = 83;

	public const int RESGAME_SEB_PRESENT2 = 84;

	public const int RESGAME_SEB_BUILD_FILTER = 85;

	public const int RESGAME_SEB_DEBUG_ARROW = 86;

	public const int RESGAME_SEB_MINI_STAR = 87;

	public const int RESGAME_SEB_CHARA_FOCUS = 88;

	public const int RESGAME_SEB_MOVEIN_BG = 89;

	public const int RESGAME_SEB_MOVEIN_CURTAIN = 90;

	public const int RESGAME_SEB_MOVEIN_LIGHT = 91;

	public const int RESGAME_SEB_MOVEIN_COMMENT = 92;

	public const int RESGAME_SEB_BIRD = 93;

	public const int RESGAME_SEB_FACILITY_ICON = 94;

	public const int RESGAME_SEB_CONBI_FUKI = 95;

	public const int RESGAME_SEB_EFFECT_01 = 96;

	public const int RESGAME_SEB_EFFECT_02 = 97;

	public const int RESGAME_SEB_EFFECT_03 = 98;

	public const int RESGAME_SEB_COMBI_BAR = 99;

	public const int RESGAME_SEB_LAND_LIVE_POINT = 100;

	public const int RESGAME_SEB_LAND_CATEGORY_ICON = 101;

	public const int RESGAME_SEB_UNDER_BAR = 102;

	public const int RESGAME_SEB_MISSION = 103;

	public const int RESGAME_SEB_MISSION_NUM = 104;

	public const int RESGAME_SEB_COMVI_NAVI = 105;

	public const int RESGAME_SEB_CONSTRUCT_HUMAN = 106;

	public const int RESGAME_SEB_CONSTRUCT_WALL = 107;

	public const int RESGAME_SEB_CONSTRUCT_GEETING = 108;

	public const int RESGAME_SEB_CONST_TIME_BASE = 109;

	public const int RESGAME_SEB_BUILD_BUTTON_02 = 110;

	public const int RESGAME_SEB_CLOSELAND = 111;

	public const int RESGAME_SEB_BALLOON = 112;

	public const int RESGAME_SEB_NEW_OPEN = 113;

	public const int RESGAME_SEB_INVITE_ICON = 114;

	public const int RESGAME_SEB_OK_ICON = 115;

	public const int RESGAME_SEB_BIG_MONEY = 116;

	public const int RESGAME_SEB_BONUS_STAR = 117;

	public const int RESGAME_SEB_BONUS_TEXT = 118;

	public const int RESGAME_SEB_RANKUP = 119;

	public const int RESGAME_SEB_RANKUP_FONT = 120;

	public const int RESGAME_SEB_GUEST = 121;

	public const int RESGAME_SEB_GRADEUP = 122;

	public const int RESGAME_SEB_INDUSTRY_ARROW = 123;

	public const int RESGAME_SEB_MISSION_FRAME = 124;

	public const int RESGAME_SEB_NEWS_EVENT_BG = 125;

	public const int RESGAME_SEB_PROFIT = 126;

	public const int RESGAME_SEB_DESTRUCT = 127;

	public const int RESGAME_SEB_PROPOSE_FUKI = 128;

	public const int RESGAME_SEB_PART_TIME = 129;

	public const int RESGAME_SEB_FAVORABILITY = 130;

	public const int RESGAME_SEB_MARRIED_ICON = 131;

	public const int RESGAME_SEB_PROPOSE_BG = 132;

	public const int RESGAME_SEB_MARRIED_SELECT = 133;

	public const int RESGAME_SEB_DETAIL_ICON = 134;

	public const int RESGAME_SEB_HOUSE_LIFE_BUTTON = 135;

	public const int RESGAME_SEB_HOUSE_LIFE_PLATE = 136;

	public const int RESGAME_SEB_HOUSE_LIFE_BG = 137;

	public const int RESGAME_SEB_HOUSE_LIFE_FUKI = 138;

	public const int RESGAME_SEB_CROWN = 139;

	public const int RESGAME_SEB_TREASURE_FRAME = 140;

	public const int RESGAME_SEB_TREASURE_BG = 141;

	public const int RESGAME_SEB_DREAM_FUKI = 142;

	public const int RESGAME_SEB_TV_BG = 143;

	public const int RESGAME_SEB_BINGO_BG = 144;

	public const int RESGAME_SEB_BINGO_FRAME = 145;

	public const int RESGAME_SEB_INVITE_BOX = 146;

	public const int RESGAME_SEB_INVITE_BOX_PRO = 147;

	public const int RESGAME_SEB_INVITE_REWARD_ICON = 148;

	public const int RESGAME_SEB_PRIME_FRAME = 149;

	public const int RESGAME_SEB_BONUS_BG = 150;

	public const int RESGAME_SEB_LEVELUP_ICON = 151;

	public const int RESGAME_SEB_NEW_OPEN_FRAME = 152;

	public const int RESGAME_SEB_HELP_END = 153;

	public const int RESGAME_SEB_DESTRUCT_BG = 154;

	public const int RESGAME_SEB_DESTRUCT_CHALLENGE = 155;

	public const int RESGAME_SEB_POP_BASE = 156;

	public const int RESGAME_SEB_CONNECT = 157;

	public const int RESGAME_SEB_MENU_BUTTON_X4_2 = 158;

	public const int RESGAME_SEB_NET_EVENT_SELECT = 159;

	public const int RESGAME_SEB_NET_EVENT_ICON = 160;

	public const int RESGAME_SEB_MAIL_CONTENTS = 161;

	public const int RESGAME_SEB_AREA_LINE = 162;

	public const int RESGAME_SEB_BONUS_TEXT2 = 163;

	public const int RESGAME_SEB_GET_NET_TICKET = 164;

	public const int RESGAME_SEB_MENU_NET_TICKET = 165;

	public const int RESGAME_SEB_NET_TICKET_BTN = 166;

	public const int RESGAME_SEB_NET_TOWN_RESIDENT = 167;

	public const int RESGAME_SEB_FRIEND_CONTENTS = 168;

	public const int RESGAME_SEB_MAIL_TAB = 169;

	public const int RESGAME_SEB_ALERT_NUM = 170;

	public const int RESGAME_SEB_PRESENT_ICON2 = 171;

	public const int RESGAME_SEB_RANKING_BONUS = 172;

	public const int RESGAME_SEB_HI_SPEED = 173;

	public const int RESGAME_SEB_EVOLUTION_PT = 174;

	public const int RESGAME_SEB_TROPHY_BG = 175;

	public const int RESGAME_SEB_LOCK_RANK = 176;

	public const int RESGAME_SEB_EVENT_CHARA = 177;

	public const int RESGAME_SEB_CONTET_GO_BG = 178;

	public const int RESGAME_SEB_CONTET_ITEM = 179;

	public const int RESGAME_SEB_CONTET_BG = 180;

	public const int RESGAME_SEB_MODERATOR = 181;

	public const int RESGAME_SEB_MODERATOR_FUKI = 182;

	public const int RESGAME_SEB_CONTEST_QUESTION = 183;

	public const int RESGAME_SEB_HAPPNING_SLOT = 184;

	public const int RESGAME_SEB_HAPPNING_CHARA = 185;

	public const int RESGAME_SEB_HAPPNING_CHARA_R = 186;

	public const int RESGAME_SEB_HAPPNING_CHARA_MOVE = 187;

	public const int RESGAME_SEB_INDUSTRY_FRAME = 188;

	public const int RESGAME_SEB_POINT_BUILD_ICON = 189;

	public const int RESGAME_SEB_POINT_BUILD_FRAME = 190;

	public const int RESGAME_SEB_OPEN_ICON = 191;

	public const int RESGAME_SEB_AT_HOME_ICON = 192;

	public const int RESGAME_SEB_JOB_MATER = 193;

	public const int RESGAME_SEB_BALLOON2 = 194;

	public const int RESGAME_SEB_ACTION_ICON = 195;

	public const int RESGAME_SEB_TROPY_GET = 196;

	public const int RESGAME_SEB_WORK_BG = 197;

	public const int RESGAME_SEB_TOWN_PROJ_CONTENTS = 198;

	public const int RESGAME_SEB_TOWN_PROJ_CNT = 199;

	public const int RESGAME_SEB_AREA_LINE2 = 200;

	public const int RESGAME_SEB_STUDY_BG = 201;

	public const int RESGAME_SEB_REMIND_FUKI = 202;

	public const int RESGAME_SEB_AREA_LINE3 = 203;

	public const int RESGAME_SEB_AREA_CHALLENGE_BORAD = 204;

	public const int RESGAME_SEB_MINI_EFFECT = 205;

	public const int RESGAME_SEB_DESTRUCT_BG2 = 206;

	public const int RESGAME_SEB_BIG_OBSTACLE = 207;

	public const int RESGAME_SEB_SAME = 208;

	public const int RESGAME_SEB_INVITE_LIVE_LOW = 209;

	public const int RESGAME_SEB_GOLD_PASS = 210;

	public const int RESGAME_SEB_REPAIRING = 211;

	public const int RESGAME_SEB_CONTEST_ICON = 212;

	public const int RESGAME_SEB_FIRST_LOGIN_BONUS = 213;

	public const int RESGAME_SEB_NET_TOWN_RECRUIT = 214;

	public const int RESGAME_SEB_POINT_UP = 215;

	public const int RESGAME_SEB_NET_TOURISM = 216;

	public const int RESGAME_SEB_TOWN_PROJ_ICON = 217;

	public const int RESGAME_SEB_LEVELING = 218;

	public const int RESGAME_IMG_SLOT_BG = 77;

	public const int RESGAME_IMG_MOVEIN_BG = 89;

	public const int RESGAME_IMG_BIRD = 93;

	public const int RESGAME_IMG_MISSION = 105;

	public const int RESGAME_IMG_EVENT_NEWS_BG = 132;

	public const int RESGAME_IMG_MARRIED_SELECT = 139;

	public const int RESGAME_IMG_STAMINA_MONEY = 172;

	public const int RESGAME_IMG_HAPPNING_CHARA_KAIRO = 196;

	public const int RESGAME_IMG_HAPPNING_CHARA_MINI_KAIRO = 197;

	public const int RESGAME_IMG_HAPPNING_CHARA_MOTIPON = 198;

	public const int RESGAME_IMG_HAPPNING_CHARA_MINI_KAIRO2 = 241;

	public const int RESGAME_IMG_NET_TICKET_GAUGE = 216;

	public const int RESGAME_IMG_REVIEW = 256;

	public const int RESCHIP_IMG_CHIP_WATER_EDGE = 35;

	public const int RESCHIP_SEB_CHIP00 = 0;

	public const int RESCHIP_SEB_CHIP_ANIME_2P = 1;

	public const int RESCHIP_SEB_CHIP_WATER_EDGE = 2;

	public const int RESCHIP_SEB_CHIP_SIDE = 3;

	public const int RESCHIP_SEB_CHIP_ASASE = 9;

	public const int RESFURNITURE_SEB_FURNITURE00 = 0;

	public const int RESFURNITURE_SEB_FURNITURE01 = 1;

	public const int RESCHARA_SEB_WAIT_UP = 0;

	public const int RESCHARA_SEB_WALK_UP = 4;

	public const int RESCHARA_SEB_EQUIP_WALK_UP = 8;

	public const int RESCHARA_SEB_EQUIP_WAIT_UP = 12;

	public const int RESCHARA_SEB_ATTACK_SWORD_UP = 16;

	public const int RESCHARA_SEB_LIFT_UP = 20;

	public const int RESNATURE_SEB_TREE00 = 0;

	public const int RESNATURE_SEB_ORE00 = 1;

	public const int RESNATURE_SEB_ROCK00 = 2;

	public const int RESNATURE_SEB_PLANT00 = 3;

	public const int RESNATURE_SEB_NATURE00 = 4;

	public const int RESWALL_IMG_FENCE01 = 3;

	public const int RESWALL_SEB_FENCE00 = 0;

	public const int RESWALL_SEB_WALL00 = 1;

	public const int RESWALL_SEB_FENCE01 = 2;

	public const int RESWALL_SEB_ENTRANCE_WALL00 = 3;

	public const int RESWALL_SEB_ENTRANCE_DOOR_00_UP = 4;

	public const int RESWALL_SEB_ENTRANCE_DOOR_00_RIGHT = 5;

	public const int RESWALL_SEB_ENTRANCE_DOOR_00_DOWN = 6;

	public const int RESWALL_SEB_ENTRANCE_DOOR_00_LEFT = 7;

	public const int RESWALL_SEB_DOOR_00 = 8;

	public const int RESWALL_SEB_BARRIER_00 = 9;

	public const int RESMONSTER_SEB_WAIT_UP = 0;

	public const int RESMONSTER_SEB_WALK_UP = 4;

	public const int RESBODY_SEB_WAIT_UP = 0;

	public const int RESBODY_SEB_WAIT_RIGHT = 1;

	public const int RESBODY_SEB_WAIT_DOWN = 2;

	public const int RESBODY_SEB_WAIT_LEFT = 3;

	public const int RESBODY_SEB_WALK_UP = 4;

	public const int RESBODY_SEB_WALK_RIGHT = 5;

	public const int RESBODY_SEB_WALK_DOWN = 6;

	public const int RESBODY_SEB_WALK_LEFT = 7;

	public const int RESBODY_SEB_CARRY_WALK_UP = 8;

	public const int RESBODY_SEB_CARRY_WALK_RIGHT = 9;

	public const int RESBODY_SEB_CARRY_WALK_DOWN = 10;

	public const int RESBODY_SEB_CARRY_WALK_LEFT = 11;

	public const int RESBODY_SEB_CARRY_WAIT_UP = 12;

	public const int RESBODY_SEB_CARRY_WAIT_RIGHT = 13;

	public const int RESBODY_SEB_CARRY_WAIT_DOWN = 14;

	public const int RESBODY_SEB_CARRY_WAIT_LEFT = 15;

	public const int RESBODY_SEB_HOORAY_WAIT_UP = 16;

	public const int RESBODY_SEB_HOORAY_WAIT_RIGHT = 17;

	public const int RESBODY_SEB_HOORAY_WAIT_DOWN = 18;

	public const int RESBODY_SEB_HOORAY_WAIT_LEFT = 19;

	public const int RESBODY_SEB_PROPOSE = 20;

	public const int RESBODY_SEB_PROPOSE_MISS = 24;

	public const int RESBODY_SEB_JUMP_FRONT_R = 28;

	public const int RESBODY_SEB_JUMP_FRONT_L = 29;

	public const int RESBODY_SEB_HANDUP = 32;

	public const int RESBODY_SEB_ATTACK_A = 36;

	public const int RESBODY_SEB_ATTACK_B = 40;

	public const int RESBODY_SEB_ATTACK_C_MISS = 44;

	public const int RESBODY_SEB_ATTACK_C_SUCCESS = 48;

	public const int RESBODY_SEB_APPEAL = 52;

	public const int RESBODY_SEB_GREET_UP = 56;

	public const int RESBODY_SEB_BYE_UP = 60;

	public const int RESBODY_SEB_SIT_IN = 68;

	public const int RESBODY_SEB_ATTACK_D = 72;

	public const int RESBODY_SEB_SAD = 76;

	public const int RESBODY_SEB_SHADOW = 100;

	public const int RESBODY_SEB_WORKING = 64;

	public const int RESBODY_SEB_FACE_CLIP_UP = 12;

	public const int RESBODY_SEB_JUMP_UP = 16;

	public const int RESBODY_SEB_CATCH_UP = 20;

	public const int RESBODY_SEB_SMILE_UP = 24;

	public const int RESBODY_SEB_SURPRISE_UP = 28;

	public const int RESBODY_SEB_PASS_TICKET_UP = 32;

	public const int RESBODY_SEB_GET_TICKET_UP = 36;

	public const int RESBODY_SEB_BUY_UP = 40;

	public const int RESBODY_SEB_DANCE_UP = 44;

	public const int RESFUKIDASHI_SEB_FUKIDASHI = 0;

	public const int RESCHIP_IMG_WALL_00 = 300;

	public const int RESCHIP_SEB_ENTRANCE_WALL = 25;

	public const int RESCHIP_SEB_ENTRANCE_WALL_WOOD = 306;

	public const int RESCHIP_SEB_WALL_00 = 300;

	public const int RESCHIP_SEB_WALL_01 = 301;

	public const int RESCHIP_SEB_FENCE_01 = 302;

	public const int RESCHIP_SEB_BACK_WALL = 303;

	public const int RESCHIP_SEB_FENCE_08 = 304;

	public const int RESCHIP_SEB_ELEVATOR_DOOR_OPEN_UP = 352;

	public const int RESCHIP_SEB_ELEVATOR_DOOR_CLOSE_UP = 353;

	public const int RESCHIP_SEB_CONSTRUCT = 400;

	public const int RESGAUGE_IMG_INVEST = 1;

	public const int RESGAUGE_IMG_POP = 2;

	public const int RESGAUGE_IMG_TIME_GAUGE = 4;

	public const int RESGAUGE_IMG_CHALLENGE = 5;

	public const int RESGAUGE_IMG_JOB = 6;

	public const int RESGAUGE_IMG_JOB_MASTER = 7;

	public const int RESGAUGE_IMG_STAMINA = 8;

	public const int RESGAUGE_IMG_DESTRUCT = 9;

	public const int RESGAUGE_IMG_NET_UNDER = 10;

	public const int RESGAUGE_IMG_HP = 11;

	public const int RESVEHICLE_SEB_48X48 = 0;

	public const int RESVEHICLE_SEB_96X96 = 1;

	public const int RESVEHICLE_SEB_SP_00 = 2;

	public const int RESTRAIN_SEB_DOOR_OPEN_LEFT_0 = 3;

	public const int RESTRAIN_SEB_DOOR_CLOSE_LEFT_0 = 6;

	public const int RESTRAIN_SEB_PANTOGRAPH = 9;

	public const int RESTRAIN_SEB_LIGHT = 11;

	public const int RESTRAIN_SEB_LIGHT_OPEN_LEFT_0 = 12;

	public const int RESTRAIN_SEB_LIGHT_CLOSE_LEFT_0 = 15;

	public const int RESCHARA_IMG_PROPOSE = 150;

	public const int RESMATERIAL_SEB_MATERIAL_00 = 0;

	public const int RESSTAGESELECT_SEB_BG_00 = 0;

	public const int RESSTAGESELECT_SEB_FRAME = 1;

	public const int RESSTAGESELECT_SEB_GUIDELINE = 2;

	public const int RESSTAGESELECT_SEB_FULL_WINDOW_CHIP = 3;

	public const int RESTOWNBATTLE_SEB_FRAME = 0;

	public const int RESTOWNBATTLE_SEB_BAR = 1;

	public const int RESTOWNBATTLE_SEB_SUPPORT_BUTTON = 2;

	public const int RESTOWNBATTLE_SEB_BG_00 = 3;

	public const int RESTOWNBATTLE_SEB_SKILL_BUTTON_00 = 4;

	public const int RESTOWNBATTLE_SEB_SKILL_USE_FRAME_00 = 5;

	public const int RESEFFECT_IMG_00 = 0;

	public const int RESEFFECT_IMG_01 = 1;

	public const int RESEFFECT_IMG_02 = 2;

	public const int RESEFFECT_IMG_03 = 3;

	public const int RESEFFECT_IMG_04 = 4;

	public const int RESEFFECT_IMG_05 = 5;

	public const int RESEFFECT_IMG_06 = 6;

	public const int RESEFFECT_IMG_07 = 7;

	public const int RESEFFECT_IMG_BULLET_00 = 20;

	public const int RESEFFECT_IMG_TWINKLE_00 = 30;

	public const int RESEFFECT_SEB_COM_EFFECT_00 = 0;

	public const int RESEFFECT_SEB_BULLET_00 = 1;

	public const int RESEFFECT_SEB_TWINKLE_00 = 2;

	public const int RESANIMAL_SEB_WAIT_UP = 0;

	public const int RESANIMAL_SEB_WALK_UP = 4;

	public const int RESANIMAL_SEB_SIT_RIGHT = 8;

	public const int RESSOUND_SND_BGM_TITLE = 1;

	public const int RESSOUND_SND_BGM_MAIN_A = 2;

	public const int RESSOUND_SND_BGM_MAIN_B = 3;

	public const int RESSOUND_SND_BGM_MAIN_C = 4;

	public const int RESSOUND_SND_JINGLE_FANFARE = 5;

	public const int RESSOUND_SND_JINGLE_FANFARE2 = 6;

	public const int RESSOUND_SND_JINGLE_HAPPY = 7;

	public const int RESSOUND_SND_JINGLE_SAD = 8;

	public const int RESSOUND_SND_SE_LVUP = 9;

	public const int RESSOUND_SND_SE_CLICK_HIGH = 15;

	public const int RESSOUND_SND_SE_CLICK_LOW = 16;

	public const int RESSOUND_SND_SE_KIRAN1 = 17;

	public const int RESSOUND_SND_SE_KIRAN2 = 18;

	public const int RESSOUND_SND_SE_MISS = 19;

	public const int RESSOUND_SND_SE_SECCHI = 20;

	public const int RESSOUND_SND_SE_TEKKYO = 21;

	public const int RESSOUND_SND_BGM_CONCOUR = 22;

	public const int RESSOUND_SND_BGM_BATTLE_BGM = 23;

	public const int RESSOUND_SND_BGM_SPECIAL_EVENT = 24;

	public const int RESSOUND_SND_SE_ATTACK01 = 25;

	public const int RESSOUND_SND_SE_ATTACK02 = 26;

	public const int RESSOUND_SND_SE_ATTACK03 = 27;

	public const int RESSOUND_SND_SE_BATTLE_INTRO = 28;

	public const int RESSOUND_SND_SE_BIRD = 29;

	public const int RESSOUND_SND_SE_CONSTRUCTION = 30;

	public const int RESSOUND_SND_SE_DRUM_ROLL = 31;

	public const int RESSOUND_SND_SE_FALL = 32;

	public const int RESSOUND_SND_SE_GAME_OVER = 33;

	public const int RESSOUND_SND_SE_LVUP2 = 34;

	public const int RESSOUND_SND_SE_MARIAGE = 35;

	public const int RESSOUND_SND_SE_PINGPONG = 36;

	public const int RESSOUND_SND_SE_SHOUT = 37;

	public const int RESSOUND_SND_SE_WAVE = 38;

	public const int RESSOUND_SND_SE_KIRAN3 = 39;

	public const int RESSOUND_SND_SE_ALERT = 40;

	public const int RESSOUND_SND_SE_LVUP3 = 41;

	public const int RESSOUND_END = 42;

	public const int RESSOUND_SND_SE01 = 17;

	public static readonly int[] BGM;

	public static readonly int[] SE;

	public static readonly int[] CURRENCY_ICONS;

	public static int FPS
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public void ResetImageAnimation()
	{
	}

	public void ReloadImageAnimation()
	{
	}

	public void AddImageAnimation(int resId)
	{
	}

	public void RemoveImageAnimation(int resId)
	{
	}

	public void UpdateImageAnimations()
	{
	}

	private AppData()
		: base(existAutoSave: false)
	{
	}

	public static int Random()
	{
		return 0;
	}

	public static int Random(int n)
	{
		return 0;
	}

	private void Init()
	{
	}

	public void LoadResource(int rsId)
	{
	}

	private void LoadSoundResource()
	{
	}

	public void LoadXls(ref int loadCnt)
	{
	}

	public new static AppData GetInstance()
	{
		return null;
	}

	public void InitImageAtlas(bool clearHint)
	{
	}

	public bool IsPushSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel, int key)
	{
		return false;
	}

	public void ChackTouchSound(Canvas cvs)
	{
	}

	public FormBase CurrentGameForm()
	{
		return null;
	}

	public bool IsTopForm(FormBase formBase)
	{
		return false;
	}

	public bool IsTopFormGame()
	{
		return false;
	}

	public bool IsTopForm(int formId)
	{
		return false;
	}

	public bool IsTopSubForm(int subFormType)
	{
		return false;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static float ClampMin(float val, float min)
	{
		return 0f;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public bool PlayBgm(int bgm)
	{
		return false;
	}

	public void StopBgm(int bgm)
	{
	}

	public void PlaySe(int se)
	{
	}

	public void PlaySeStack(int se)
	{
	}

	public void StackSeUpdate()
	{
	}

	public void PlaySeFinal()
	{
	}

	public void PlayJingle(int jingle)
	{
	}

	public static void ArrayInit(int[] list, int value)
	{
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public void StopSe(int se)
	{
	}

	public void StopAllSe()
	{
	}

	public void StopAllBGM()
	{
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public void InitGameData()
	{
	}

	public void ShareGameData()
	{
	}

	public bool NewGame(int mapDataId, bool firstGame)
	{
		return false;
	}

	public static void DrawShadedBox(Graphics g, int x, int y, int w, int h, int borderColor, int bgColor, int shadeColor)
	{
	}

	public void DrawStringShadow(Graphics g, string text, int x, int y, int color, int anchor = 17)
	{
	}

	public void DrawStringTL(Graphics g, string text, float x, float y, float w, float h, int color, int lineSpace, int anchor = 17)
	{
	}

	public string GetHttpErrorText()
	{
		return null;
	}

	public void DrawSebFlip(Graphics g, int x, int y, ResourceManager res, int sebId, int frame, int flipmode)
	{
	}

	public int GetPriority()
	{
		return 0;
	}

	public void InitSystemSaveData()
	{
	}

	public bool LoadSystem(byte[] data = null)
	{
		return false;
	}

	public override void OnSaveSystem()
	{
	}

	private object[][] GetDataList()
	{
		return null;
	}

	private object[][] GetShareDataList()
	{
		return null;
	}

	public void LoadShareData()
	{
	}

	public void LoadGame(byte[] data = null)
	{
	}

	public void LoadGame(int slot, byte[] data = null)
	{
	}

	public void SyncSaveGame()
	{
	}

	public void AsyncSaveGame()
	{
	}

	public void OnGameLoaded()
	{
	}

	public override void OnSaveGame(bool auto)
	{
	}

	public new void PreSaveGame()
	{
	}

	public void PostSaveGame(byte[] save)
	{
	}

	public void PrePackSave()
	{
	}

	public byte[] PackSave(int id)
	{
		return null;
	}

	public void PostPackSave(byte[][] bins)
	{
	}

	private void _saveGame(bool auto)
	{
	}

	private void DeserializeData(object[][] dataList, Property property, bool share)
	{
	}

	private void SerializeData(object[][] dataList, Property property, bool share)
	{
	}

	private byte[] SerializeImageAtlas()
	{
		return null;
	}

	private byte[] SerializeGetTimeLog()
	{
		return null;
	}

	private void DeserializeGetTimeLog(ByteArrayInputStream bios)
	{
	}

	private byte[] SerializeNetTown()
	{
		return null;
	}

	private void DeserializeNetTown(ByteArrayInputStream bios)
	{
	}

	public byte[] messageSerialize()
	{
		return null;
	}

	public void messageDeserialize(InputStream var_is)
	{
	}

	public byte[] SerializePvPTownBattleData()
	{
		return null;
	}

	private void DeserializePvPTownBattleData(ByteArrayInputStream bios)
	{
	}

	public static string LT(string text)
	{
		return null;
	}

	public static string LT(string text, long arg)
	{
		return null;
	}

	public static string LT(string text, string arg)
	{
		return null;
	}

	public long GetHighScore()
	{
		return 0L;
	}

	public void SetHighScore(long score)
	{
	}

	public long GetNetHighScore()
	{
		return 0L;
	}

	public void SetNetHighScore(long score)
	{
	}

	public long GetMoneyHighScore()
	{
		return 0L;
	}

	public void SetMoneyHighScore(long score)
	{
	}

	public byte[][] PhpDlFile(string dir, string file)
	{
		return null;
	}

	public string CgiRegistScoreURL(string m, string s, string r)
	{
		return null;
	}

	public string CgiRankingURL(string m, string r, string p)
	{
		return null;
	}

	public static string MakeQuery(string query, string param)
	{
		return null;
	}

	public static string YEN(long value)
	{
		return null;
	}

	public static string YEN(long value, bool comma)
	{
		return null;
	}

	public static string YEN(string text, long value, bool comma)
	{
		return null;
	}

	internal static string Comma(long value)
	{
		return null;
	}

	public static string Unit(long value, bool cs)
	{
		return null;
	}

	public byte[] CgiRegist(string cm, string r)
	{
		return null;
	}

	public string CgiRegistURL(string cm, string r)
	{
		return null;
	}

	public void DrawHorizontalMeter(Graphics g, ResourceManager res, int sebId, int x, int y, int ratio, int frame = 0, int gaugeAnchor = 1)
	{
	}

	public void DrawScrollBar(Graphics g, int x, int y, int width, int height, int max, int numView, int pos, int alpha = 255)
	{
	}

	public void DrawHorizontalScrollBar(Graphics g, int x, int y, int width, int height, int max, int numView, int pos, int alpha)
	{
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y, int drawArea_h)
	{
		return null;
	}

	public static int[] SetOffsetPos(Graphics g, int object_w, int object_h, int offSet_y, int drawArea_h, int anchor)
	{
		return null;
	}

	public void ResourceReDownload()
	{
	}

	public static bool Comp(long num1, int sign, long num2)
	{
		return false;
	}

	public int[] GetEvenlyDivisionArea(int left, int right, int padding, int index, int max)
	{
		return null;
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public void DrawSebScaleLine(Graphics g, int x, int y, Seb seb, int frame, int layer, int width, int height)
	{
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int scale)
	{
	}

	public void DrawSebScaleLine(Graphics g, int x, int y, Seb seb, int frame, int layer, int scale)
	{
	}

	public void SetAutoSave()
	{
	}

	public bool UpdateSetAutoSave()
	{
		return false;
	}

	public void ClearAutoSave()
	{
	}

	public bool IsSetAutoSave()
	{
		return false;
	}

	public bool PopAllSubForms()
	{
		return false;
	}

	public bool IsCheatApk()
	{
		return false;
	}

	public static string GetCountry()
	{
		return null;
	}

	public static bool IsJp()
	{
		return false;
	}

	public void DrawWindow(Graphics g, int type, string title, int ofy = 0, int alpha = 255, int flag = 0, int scale = 100, int sebFrame = 0, int anchor = 34)
	{
	}

	public void DrawWindow(Graphics g, int GWidth, int GHeight, int GTop, string T_S)
	{
	}

	public void DrawWindow(Graphics g, int GWidth, int GHeight, int GTop, string T_S, int center)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2, int head)
	{
	}

	public int[] TransormTopView(int isoX, int isoY)
	{
		return null;
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public int[] GetIsometric(int xi, int yi)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi, int ofsx, int ofsy)
	{
		return null;
	}

	public int[] GetCellLocation(int x, int y)
	{
		return null;
	}

	public int[] GetCellLocation(int x, int y, int stepX, int stepY)
	{
		return null;
	}

	public void ClearZSortObjects()
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int layer, int alpha, int color)
	{
	}

	public void InsertZSortObject(int id, int res, int depth, int seb, int frame, int x, int y, int w, int h, int sx, int sy, int swidth, int sheight, int layer, int alpha, int color, int angle = 0, int imgRes = -1, int type = 0)
	{
	}

	public void Zsort()
	{
	}

	public void Zsort(int type)
	{
	}

	private void QuickSort(int[][] a, int i, int j)
	{
	}

	private int Pivot(int[][] a, int i, int j)
	{
		return 0;
	}

	private int Partition(int[][] a, int i, int j, int x)
	{
		return 0;
	}

	public void DrawZSortObjects(Graphics g, int type)
	{
	}

	public void DrawZSortObjectDepths(Graphics g, int type)
	{
	}

	public int[] GetBRectSeb(Seb seb, int x, int y, int frame)
	{
		return null;
	}

	public int TransormTopViewX(int isoX, int isoY)
	{
		return 0;
	}

	public int TransormTopViewY(int isoX, int isoY)
	{
		return 0;
	}

	public int TransormIsometricViewX(int topX, int topY)
	{
		return 0;
	}

	public int TransormIsometricViewY(int topX, int topY)
	{
		return 0;
	}

	public float TransormIsometricViewX(float topX, float topY)
	{
		return 0f;
	}

	public float TransormIsometricViewY(float topX, float topY)
	{
		return 0f;
	}

	public int[] TransormIsometricView(int topX, int topY)
	{
		return null;
	}

	public int[] GetCrossPoint(int x1, int y1, int x2, int y2, bool side)
	{
		return null;
	}

	public int DrawNumImage(Graphics g, long value, int seb, int dx, int dy, int anchor = 1, bool sign = false, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, string value, int seb, int dx, int dy, int anchor = 1, bool sign = false, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, ResourceManager res, long value, int seb, int dx, int dy, int padding = 0, int anchor = 17, int lineNo = 0, int addWidth = 0, byte sign = 1, int scale = 100)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, ResourceManager res, string value, int seb, int dx, int dy, int padding = 0, int anchor = 17, int lineNo = 0, int addWidth = 0, byte sign = 1, int scale = 100, int animFrame = -1)
	{
		return 0;
	}

	public int GetNumImageWidth(long value, int seb, int scale = 100)
	{
		return 0;
	}

	public int GetNumImageWidth(string value, int seb, int scale = 100)
	{
		return 0;
	}

	public int GetNumImageWidth(string value, ResourceManager res, int seb, int scale = 100)
	{
		return 0;
	}

	public int GetNumImageHeight(int res, int seb, int scale = 100)
	{
		return 0;
	}

	public void DrawItemIcon(Graphics g, int num, int dx, int dy, int anchor = 17, int scale = 100)
	{
	}

	public long GetMoney()
	{
		return 0L;
	}

	public long GetMoneyMax()
	{
		return 0L;
	}

	public void SetMaxMoney(int val)
	{
	}

	public long AddMaxMoney(int add)
	{
		return 0L;
	}

	public long AddMoney(int add, bool records = true)
	{
		return 0L;
	}

	public long SubMoney(long sub, bool records = true)
	{
		return 0L;
	}

	public int GetStudyPoint(int num)
	{
		return 0;
	}

	public int GetStudyPointMax(int num)
	{
		return 0;
	}

	public int AddStudyPoint(int add, int num)
	{
		return 0;
	}

	public void AddStudyMaxPoint(int add, int num)
	{
	}

	public void SetStudyMaxPoint(int val, int num)
	{
	}

	public int SubStudyPoint(int sub, int num)
	{
		return 0;
	}

	public bool CheckStudyPoint(int toVal, int type)
	{
		return false;
	}

	public bool CheckMoney(long price)
	{
		return false;
	}

	public bool CheckPoint(long point)
	{
		return false;
	}

	public int GetCoin()
	{
		return 0;
	}

	public int AddCoin(int add, int logType, params int[] logParams)
	{
		return 0;
	}

	public int AddCoin(int add, BillingItem item)
	{
		return 0;
	}

	public int AddCoin(int add, BillingItem item, int logType, params int[] logParams)
	{
		return 0;
	}

	public int SubCoin(int sub, int logType = 4, params int[] logParams)
	{
		return 0;
	}

	public bool CheckCoin(int coin)
	{
		return false;
	}

	public long GetKairoPoint()
	{
		return 0L;
	}

	public long AddKairoPoint(int add)
	{
		return 0L;
	}

	public long SubKairoPoint(int add)
	{
		return 0L;
	}

	public bool CheckKairoPoint(int point)
	{
		return false;
	}

	public int GetNetTicket()
	{
		return 0;
	}

	public int GetNetTicketMax()
	{
		return 0;
	}

	public int AddNetMaxTicket(int add)
	{
		return 0;
	}

	public int AddNetTicket(int add)
	{
		return 0;
	}

	public int SubNetTicket(int sub)
	{
		return 0;
	}

	public static string GetBillingItemName(BillingItem bilItem)
	{
		return null;
	}

	public void SetHiSpeedTime(int time)
	{
	}

	public int GetHiSpeedTime()
	{
		return 0;
	}

	public void AddHiSpeedTime(int time)
	{
	}

	public bool CheckCost(int cost, int currency)
	{
		return false;
	}

	public void PayCost(int cost, int currency, SubForm.PaidCostMethod paidCostMethod)
	{
	}

	public bool PayCost(int cost, int currency)
	{
		return false;
	}

	public void AddNetTownBuildingPlus(int id, int evid, int add)
	{
	}

	public bool EnableNetTown()
	{
		return false;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int selectTextColor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public void DrawHouseFukidashi(Graphics g, string text, int x, int y, int color, int size = -1)
	{
	}

	public void DrawRemindFukidashi(Graphics g, string text, int x, int y, int color, int size = -1)
	{
	}

	public void DrawFukidashi(Graphics g, int x, int y, int width, int height, int edge, bool flipEdge = false)
	{
	}

	public void DrawFukidashi(Graphics g, string str, int color, int x, int y, int width, int height, int edge, int textAnchor, bool flipEdge = false, int textLeftMargin = 0, int lineSpace = 4)
	{
	}

	public void DrawFukidashi(Graphics g, int x, int y, int width, int height, int edge, bool flipEdge, Action drawContent)
	{
	}

	private int[][] GetFukidashiSprites()
	{
		return null;
	}

	public void DrawAnimal(Graphics g, int x, int y, int sebId, int frame, AnimalData animal, int scale = 100)
	{
	}

	public void DrawAnimal(Graphics g, int x, int y, int sebId, int frame, int imgId, int scale = 100)
	{
	}

	public void DrawChara(Graphics g, int x, int y, int sebId, int frame, CharaData chara, int scale = 100)
	{
	}

	public void DrawChara(Graphics g, int x, int y, int sebId, int frame, int imgId, int scale = 100)
	{
	}

	public void DrawTalkChara(Graphics g, int x, int y, int dataId, int scale = 100)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int charaId, int emotion = 0, int scale = 100, int gadgetId = -1, int treasureId = -1, int dispLayer = -1, bool imgOrigin = false)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, CharaData chara, int emotion = 0, int scale = 100, int gadgetId = -1, int treasureId = -1, int dispLayer = -1, bool imgOrigin = false)
	{
	}

	public void ConvertChangeClothesSeb(int[] sp)
	{
	}

	public int GetHumanAtlasRes(int[] sp)
	{
		return 0;
	}

	public void DrawVehicle(Graphics g, int x, int y, int frame, int dir, VehicleData vehicle, CharaData chara, int scale = 100)
	{
	}

	public void DrawSeb(Graphics g, int x, int y, int res, int sebId, int frame = 0, int imgId = -1, int layer = -1)
	{
	}

	public void DrawScaledSeb(Graphics g, int x, int y, int res, int sebId, int frame = 0, int scale = 100, int layer = -1, int imgId = -1)
	{
	}

	public void DrawSebAnchor(Graphics g, int x, int y, int res, int sebId, int anchor)
	{
	}

	public void DrawSebAnchor(Graphics g, int x, int y, int res, int sebId, int frame, int anchor, int layer = -1)
	{
	}

	public bool DrawGoldPasser(Graphics g, Friend f, int x, int y, int scale = 50)
	{
		return false;
	}

	public void DrawGoldPass(Graphics g, int x, int y, int scale = 50)
	{
	}

	public void DrawDegreeRank(Graphics g, int x, int y, int rank)
	{
	}

	public void DrawContestClearProgress(Graphics g, int x, int y, CharaData chara)
	{
	}

	public void DrawNumberCircle(Graphics g, int x, int y, int num)
	{
	}

	public bool CheckTerm(int id, bool force = false)
	{
		return false;
	}

	public bool CheckTerm(int[][] script, bool force = false)
	{
		return false;
	}

	private bool Compare(long val1, long val2, int comparer, ref long[] progress)
	{
		return false;
	}

	public bool CheckTerm(int[] scr, out long[] progress, bool force = false)
	{
		progress = null;
		return false;
	}

	public bool IsFirstExecEvent(int id)
	{
		return false;
	}

	public void FirstExecuteEvent(int id, bool delay = false, int xi = -1, int yi = -1)
	{
	}

	public FormBase ExecEvent(bool allCheck, bool reCheck = false)
	{
		return null;
	}

	public bool CheckEvntTownFlag(int id)
	{
		return false;
	}

	public FormBase ExecEvent(int id, int[] argi = null, string arg = "", Entity human = null)
	{
		return null;
	}

	public FormBase ExecuteScript(int[][] script, int[] argi = null, int line = 0, string arg = "", Entity human = null)
	{
		return null;
	}

	public FormBase ExecuteScript(int[] scr, string arg = "", int[] argi = null, Entity human = null, bool proOff = false)
	{
		return null;
	}

	public string GetScriptText(int[] scr, bool abs = true)
	{
		return null;
	}

	public void AddErrorLog(string log)
	{
	}

	public bool IsNight()
	{
		return false;
	}

	public bool IsLighting()
	{
		return false;
	}

	public int GetMonth()
	{
		return 0;
	}

	public void SetMonth(int month)
	{
	}

	public int GetHour()
	{
		return 0;
	}

	public int GetMinute()
	{
		return 0;
	}

	public int GetSecond()
	{
		return 0;
	}

	public int GetGameTime()
	{
		return 0;
	}

	public void AddGameTime(int add)
	{
	}

	public int GetRealDayOfWeek()
	{
		return 0;
	}

	public int GetRealMonth()
	{
		return 0;
	}

	public int GetRealYear()
	{
		return 0;
	}

	public int GetRealDay()
	{
		return 0;
	}

	public int GetRealDay(long timeMillis)
	{
		return 0;
	}

	public int GetAddTime()
	{
		return 0;
	}

	private int GetAddTimeRate()
	{
		return 0;
	}

	public int GetTimeZone()
	{
		return 0;
	}

	public void AllInit()
	{
	}

	public bool SaveDataExists()
	{
		return false;
	}

	public ResourceManager GetResourceManager(int rsId)
	{
		return null;
	}

	public void SetRecourceManager(int rsId, ResourceManager res)
	{
	}

	public ResourceManager GetResourceManager(string res)
	{
		return null;
	}

	public int GetResourceManagerID(string res)
	{
		return 0;
	}

	public void ExecNotEnoughEvent(int currency)
	{
	}

	public void DeleteNew(BaseData[] data)
	{
	}

	public bool IsHighspeedModeOpen()
	{
		return false;
	}

	public bool IsHighspeedModePlaying()
	{
		return false;
	}

	public bool IsAdEnabled()
	{
		return false;
	}

	public long GetAdElapsedTimeMillis()
	{
		return 0L;
	}

	public bool IsReviewed()
	{
		return false;
	}

	public bool HasReviewedCoinGotten()
	{
		return false;
	}

	public static long GetTime()
	{
		return 0L;
	}

	public static long GetTimeMillis()
	{
		return 0L;
	}

	public static void SetServerTime(long time)
	{
	}

	public void AddServerTimeLog(long localTime, long getTime, int logtype)
	{
	}

	public static string FormatDateTime(long timeVal, int trimZero = 0, bool drawKanji = false, bool appendZero = true)
	{
		return null;
	}

	public static string FormatDateTime2(long timeVal, bool addSec = false)
	{
		return null;
	}

	public static string FormatDateTime3(long timeVal)
	{
		return null;
	}

	public static string FormatDateString(long timeVal)
	{
		return null;
	}

	public void ChangeFullName(Entity eHum)
	{
	}

	public string ConvRegexEscape(string str)
	{
		return null;
	}

	public void InputFullName(string familyName, string firstName)
	{
	}

	public void ChangeTownName()
	{
	}

	public long GetPlayTime()
	{
		return 0L;
	}

	private long GetPlayTimeFrame()
	{
		return 0L;
	}

	public long GetPlayTimeSecond()
	{
		return 0L;
	}

	public bool CheckLoginDaily()
	{
		return false;
	}

	public void UpdateLoginDaily()
	{
	}

	public int GetYear()
	{
		return 0;
	}

	public void AddYear(int year)
	{
	}

	public void SubYear(int year)
	{
	}

	public void ChangeResolution()
	{
	}

	public bool IsEventCut()
	{
		return false;
	}

	public void DrawScreenFilter(Graphics g, int color, int alpha)
	{
	}

	public bool GetPatchFlag(int val)
	{
		return false;
	}

	public void SetPatchFlag(int val)
	{
	}

	public void OpenMenu(int menu, bool reset)
	{
	}

	public bool IsMenuOpen(int menu)
	{
		return false;
	}

	public void SetMenuNewState(int menu, bool onoff)
	{
	}

	public bool IsMenuNewState(int menu)
	{
		return false;
	}

	public void DrawItemAmount(Graphics g, int id, int num, int x, int y, int anchor = 0, int seb = 26, bool name_disp = false)
	{
	}

	public void DrawItemAmount(Graphics g, int id, string num, int x, int y, int anchor = 0, int seb = 26, bool name_disp = false, bool numResImg = false)
	{
	}

	public static string CreateItemText(int id, int num = 1, bool icon = false)
	{
		return null;
	}

	public bool AddItem(int id, int num = 1)
	{
		return false;
	}

	public bool SubItem(int id, int num = 1)
	{
		return false;
	}

	public bool UseItem(int id, int num = 1, Entity ent = null, int addValue = 0)
	{
		return false;
	}

	public long GetHaveItem(int id)
	{
		return 0L;
	}

	public bool ExecuteTownProject(int dataId, bool consume = true)
	{
		return false;
	}

	public void DrawTreasureIcon(Graphics g, int treasureId, int x, int y, int anchor = 0)
	{
	}

	public bool CheckTownLock()
	{
		return false;
	}

	public int GetTownLockNeed()
	{
		return 0;
	}

	public void SaveHeroChara(int charaId, string charaFamilyName, string charaFirstName, int[] addPram)
	{
	}

	public object[] GetHeroChara(bool cache = true)
	{
		return null;
	}

	public int GetHeroImageCharaId()
	{
		return 0;
	}

	public int GetHeroGender()
	{
		return 0;
	}

	public void UpdateStamina()
	{
	}

	public int GetStaminaMax()
	{
		return 0;
	}

	public int GetStaminaTime()
	{
		return 0;
	}

	public int GetReviseStaminaRatio()
	{
		return 0;
	}

	public int GetSpecialStatureCount(bool force = false)
	{
		return 0;
	}

	public long GetNextPvPUpdateTime()
	{
		return 0L;
	}

	public bool CheckPvPUpdate()
	{
		return false;
	}

	public static int PackXY(int x, int y)
	{
		return 0;
	}

	public static int[] UnPackXY(int val)
	{
		return null;
	}

	public static long PackXYZ(int x, int y, int z)
	{
		return 0L;
	}

	public static int[] UnPackXYZ(long val)
	{
		return null;
	}

	public bool CheckEventIdPassed(int eventid)
	{
		return false;
	}

	public static int CalcCostForTime(int time)
	{
		return 0;
	}

	public static int CalcCostForLevelUpTime(int time)
	{
		return 0;
	}

	public static int CalcCostForPoint(int point)
	{
		return 0;
	}

	public static int GravityMoving(int p1, int p2, float e, int f, ref bool end, float vo = 0f, float g = 9.8f)
	{
		return 0;
	}

	public string[] GetSearchHouseComments(Entity ent, bool geeting, bool partner)
	{
		return null;
	}

	public bool CheckHitRect(int posx, int posy, int w = -1, int h = -1)
	{
		return false;
	}

	public long GetSaveL(int def)
	{
		return 0L;
	}

	public void SetSaveL(int def, long val)
	{
	}

	public int GetSaveI(int def)
	{
		return 0;
	}

	public void SetSaveI(int def, int val)
	{
	}

	public string GetSaveS(int def)
	{
		return null;
	}

	public void SetSaveS(int def, string val)
	{
	}

	public long GetSysSaveL(int def)
	{
		return 0L;
	}

	public void SetSysSaveL(int def, long val)
	{
	}

	public int GetSysSaveI(int def)
	{
		return 0;
	}

	public void SetSysSaveI(int def, int val)
	{
	}

	public string GetSysSaveS(int def)
	{
		return null;
	}

	public void SetSysSaveS(int def, string val)
	{
	}

	public int SubSysSaveI(int def, int value)
	{
		return 0;
	}

	public static Dictionary<string, int> DictionarySort(Dictionary<string, int> data, bool desc = false)
	{
		return null;
	}

	private static int CompareKeyValuePair(KeyValuePair<string, int> x, KeyValuePair<string, int> y)
	{
		return 0;
	}

	public static long Now()
	{
		return 0L;
	}

	public static DateTime FromUnixTime(long unixTime)
	{
		return default;
	}

	public static long FromDateTime(DateTime dateTime)
	{
		return 0L;
	}

	public void SwitchToMainGame()
	{
	}

	public void SwitchToNetGame()
	{
	}

	public GameNetwork.activeChara_t CreateActiveChara(Entity entChara, bool selfData = false)
	{
		return default;
	}

	public void UpdateMainBlur()
	{
	}

	public bool CheckMainBlurDraw()
	{
		return false;
	}

	public void FinishMainBlur()
	{
	}

	public void DebugModeSetting()
	{
	}

	public Pos CellToScreenPos(int xi, int yi, int stepX, int stepZ, bool offsetsByCamera = true)
	{
		return default;
	}

	public Pos PositionComponentToScreenPos(PositionComponent position, bool offsetsByCamera = true)
	{
		return default;
	}

	public Pos TopViewToScreenPos(float x, float y, float z, bool offsetsByCamera = true)
	{
		return default;
	}

	public bool IsEnabledGoldPass()
	{
		return false;
	}

	public int GetDegreePoint()
	{
		return 0;
	}

	public void AddDegreePoint(int point)
	{
	}

	public void SetDegreePoint(int point)
	{
	}

	private int GetMaxDegreePoint()
	{
		return 0;
	}

	public int GetDegreeRank()
	{
		return 0;
	}

	public static bool IsAmazon()
	{
		return false;
	}

	public bool IsPriorityDrawing()
	{
		return false;
	}

	public bool IsPriorityPerformance()
	{
		return false;
	}

	public bool IsEnabledLighting()
	{
		return false;
	}

	public bool IsDrawingHumanBalloon()
	{
		return false;
	}

	public bool IsDrawingInfo()
	{
		return false;
	}

	public int GetAutoSaveLevel()
	{
		return 0;
	}

	public bool IsInOffscreen(int x, int y, int width, int height)
	{
		return false;
	}

	public void FillArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public bool IsPortrait()
	{
		return false;
	}

	public bool IsLandscape()
	{
		return false;
	}

	public static bool IsLanguageEnglish()
	{
		return false;
	}

	public static bool IsEnPackage()
	{
		return false;
	}

	public bool IsNarrow(int rate = 66)
	{
		return false;
	}

	public void DrawGoldPassGuideButton(Graphics g, string text, int x, int y, int anchor = 17)
	{
	}

	public static bool IsLanguageThird()
	{
		return false;
	}

	public static bool IsJapaneseStyle()
	{
		return false;
	}

	public static bool IsJA()
	{
		return false;
	}

	public static bool IsSC()
	{
		return false;
	}

	public static bool IsTW()
	{
		return false;
	}

	public void DrawButtonSeb(Graphics g, ResourceManager res, int sebIndex, int sebFrame, int buttonX, int buttonY, int buttonW, int buttonH, GameView view, int buttonValue, float scale = 0.5f)
	{
	}

	public int GetHighspeedModeRentalPrice()
	{
		return 0;
	}

	public static int GetBuildCoinPrice(long moneyPrice)
	{
		return 0;
	}

	public int GetCoinPrice()
	{
		return 0;
	}

	public int GetCoinPrice(int num)
	{
		return 0;
	}

	public int GetMoneyProxyCoin(int money)
	{
		return 0;
	}

	public int GetPointProxyCoin(int point)
	{
		return 0;
	}
}
