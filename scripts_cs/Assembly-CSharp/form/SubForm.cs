using System.Collections.Generic;
using data;
using ext.util;
using java.lang;
using java.util;
using kairo.unity.ecs;
using kairo.unity.graphics;
using kairo.unity.surface;
using kairo.unity.system.lineup.ui;
using kairo.unity.ui;
using news;
using system.form;

namespace form;

public class SubForm : MyFormBase, JRunnable
{
	private delegate void DialogRenderMethod(Graphics g, int x, int y);

	private delegate void EventInitMethod();

	private delegate bool EventUpdateMethod();

	private delegate void EventRenderMethod(Graphics g, int x, int y);

	private delegate void ScrollListElementRenderMethod(Graphics g, int index, int x, int y);

	public delegate void PaidCostMethod(bool paid);

	public delegate void DelegateFunction();

	private int errFunc_;

	private int errLine_;

	public const int TYPE_TALK = 0;

	public const int TYPE_DIALOG = 1;

	public const int TYPE_MAIN_MENU = 2;

	public const int TYPE_EVENT = 3;

	public const int TYPE_CONFIG = 4;

	public const int TYPE_MANUAL = 5;

	public const int TYPE_SAVE = 6;

	public const int TYPE_NEWS = 7;

	public const int TYPE_WAIT = 8;

	public const int TYPE_CLEARPOINT = 9;

	public const int TYPE_ENDING = 10;

	public const int TYPE_SAVE_MENU = 11;

	public const int TYPE_BUILD = 12;

	public const int TYPE_PURCHASE = 13;

	public const int TYPE_LOBI = 14;

	public const int TYPE_ITEM_BUY_NUM_SELECT = 15;

	public const int TYPE_ITEM_USE_NUM_SELECT = 16;

	public const int TYPE_LAND_PLACE = 17;

	public const int TYPE_MENU = 18;

	public const int TYPE_RESIDENT_LIST = 19;

	public const int TYPE_RESIDENT_INFO = 20;

	public const int TYPE_GAME_EXIT = 21;

	public const int TYPE_BUILDING_STATUS = 22;

	public const int TYPE_EXPERT_SHOP_LIST = 23;

	public const int TYPE_SHIFT_SCENE = 24;

	public const int TYPE_ITEM_LIST = 25;

	public const int TYPE_ITEM_CREATE = 26;

	public const int TYPE_SUB_MENU = 27;

	public const int TYPE_JOB_LIST = 28;

	public const int TYPE_JOB_CHANGE = 29;

	public const int TYPE_JOB_CHALLENGE = 30;

	public const int TYPE_INDUSTRY_SELECT = 31;

	public const int TYPE_INDUSTRY_SELECT_DETAIL = 32;

	public const int TYPE_MESSAGE_DIALOG = 33;

	public const int TYPE_INDUSTRY_DISCOVER = 34;

	public const int TYPE_BUY_INDUSTRY = 35;

	public const int TYPE_STAMINA_LACK = 36;

	public const int TYPE_TOWN_PROJECT_SELECT = 37;

	public const int TYPE_MOVEIN = 38;

	public const int TYPE_TROPHY = 39;

	public const int TYPE_KIYAKU = 40;

	public const int TYPE_MOVEIN_PRODUCTION = 41;

	public const int TYPE_YEAR_RANKING = 42;

	public const int TYPE_LAND_PRICES = 43;

	public const int TYPE_HOUSE_INCOME = 44;

	public const int TYPE_GRAPH_CHART = 45;

	public const int TYPE_MISSION = 46;

	public const int TYPE_OPEN_GROUP_AREA = 47;

	public const int TYPE_RANKUP = 48;

	public const int TYPE_TOUR_EVENT = 49;

	public const int TYPE_TOWN_PROJECT_REPORT = 50;

	public const int TYPE_NEWS_EVENT = 51;

	public const int TYPE_JOB_POINT_BOUNUS_UP = 52;

	public const int TYPE_ITEM_CREATE_PRODCTION = 53;

	public const int TYPE_CONSULTATION = 54;

	public const int TYPE_PROPOSE_PRODUCTION = 55;

	public const int TYPE_MARRIED_SETTING = 56;

	public const int TYPE_HOUSE_LIFE = 57;

	public const int TYPE_DREAM_LIST = 58;

	public const int TYPE_TREASURE_LIST = 59;

	public const int TYPE_TREASURE_COMPLETE = 60;

	public const int TYPE_DREAM_FILLED = 61;

	public const int TYPE_JOB_BINGO = 62;

	public const int TYPE_SHOP_LEVEL_UP = 63;

	public const int TYPE_SHOP_NEW_OPEN = 64;

	public const int TYPE_REMOVAL_SELECT = 65;

	public const int TYPE_REMOVAL = 66;

	public const int TYPE_NET_FIRST_SELECT = 67;

	public const int TYPE_NET_START_PRODUCTION = 68;

	public const int TYPE_NET_EVENT_RESULT = 69;

	public const int TYPE_NET_RESIDENT = 70;

	public const int TYPE_NET_RESIDENT_SELECT = 71;

	public const int TYPE_NET_TOWN_MEMBER_POINT = 72;

	public const int TYPE_NET_TOWN_PLUS_DAIA = 73;

	public const int TYPE_NET_TOWN_COMPLATE = 74;

	public const int TYPE_NET_END_PRODUCTION = 75;

	public const int TYPE_WEEK_FRIEND_RANKING = 76;

	public const int TYPE_WEEK_RANKING_BONUS = 77;

	public const int TYPE_NET_FIRST_SELECT_OWNER = 78;

	public const int TYPE_NET_FIRST_SELECT_RECRUIT = 79;

	public const int TYPE_NET_FIRST_RESELECT = 80;

	public const int TYPE_TROPHY_PRODUCTION = 81;

	public const int TYPE_ITEM_BUY = 82;

	public const int TYPE_PAY_COST = 83;

	public const int TYPE_COIN_SHOP = 84;

	public const int TYPE_CONTEST_GO = 85;

	public const int TYPE_CONTEST_HALL = 86;

	public const int TYPE_DAIA_DIALOG = 87;

	public const int TYPE_HAPPENING_SLOT = 88;

	public const int TYPE_RETURN_HAPPENING_CHARA = 89;

	public const int TYPE_NEWS_LIST = 90;

	public const int TYPE_INDUSTRY_INFO_LIST = 91;

	public const int TYPE_TOWN_INFORMATION = 92;

	public const int TYPE_GIVEUP_MOVEIN = 93;

	public const int TYPE_TOWN_BOUNUS_LIST = 94;

	public const int TYPE_INPUT_TOWN_NAME = 95;

	public const int TYPE_HERO_SETTING = 96;

	public const int TYPE_CHAT = 97;

	public const int TYPE_TAPJOY = 98;

	public const int TYPE_KAIRO_KULAB = 99;

	public const int TYPE_SCREEN_SHOT = 100;

	public const int TYPE_NEWS_POP = 101;

	public const int TYPE_COIN_HISTORY = 102;

	public const int TYPE_BULLETIN_BOARD = 103;

	public const int TYPE_TOWN_PROJECT_LIST = 104;

	public const int TYPE_MISSION_CLEAR = 105;

	public const int TYPE_GROUP_AREA_INFO = 106;

	public const int TYPE_BIG_REMOVAL = 107;

	public const int TYPE_GOLD_PASS_EXPLAN = 108;

	public const int TYPE_BEGINNER_CAMPAIGN = 109;

	public const int TYPE_RANK_UP_CHALLENGE_OPEN = 111;

	public const int TYPE_APPLI_STORE = 112;

	public const int TYPE_SHOP_ANNOUNCE = 113;

	public const int TYPE_GET_SERVER_TIME = 114;

	public const int TYPE_SET_EVENT_MAP_COMMENT = 115;

	public const int TYPE_SET_EVENT_MAP_COMMENT_LIST = 116;

	public const int TYPE_LOGIN_BONUS_BASE = 117;

	public const int TYPE_MENU_OPEN_PRODUCTION = 118;

	public const int TYPE_NET_TOWN_BATTLE = 119;

	public const int TYPE_NET_TOWN_BATTLE_POINT = 120;

	public const int TYPE_HIGH_SCORE_BONUS = 121;

	public const int TYPE_ANIMAL_OR_VEHICLE_GET = 122;

	public const int TYPE_APPLI_VERSION_UP = 123;

	public const int TYPE_JOB_LEVEL_UP = 124;

	public const int TYPE_REVIEW_ANNOUNCE = 125;

	public const int TYPE_TRIAL_FRIEND = 126;

	public const int TYPE_WEEK_RANKING_SCORE = 127;

	public const int TYPE_EVENT_RANKING_SCORE = 128;

	public const int TYPE_EVENT_DEGREE = 129;

	public const int TYPE_EVENT_DEGREE_POINT_UP = 130;

	public const int TYPE_CHIP_RELEASE_MENU = 131;

	public const int TYPE_SET_EVENT_DIFFICULT_LIST = 132;

	public const int TYPE_HERO_RESOURCE_CHANGE = 133;

	public const int TYPE_SHOP_TAPJOY_ANNOUNCE = 134;

	public const int TYPE_WEB_VIEW = 135;

	public const int TYPE_SET_EVENT_HELP_TARGET_LIST = 136;

	public const int TYPE_SUPPLY_TICKET = 137;

	public const int TYPE_SPECIAL_STATUE = 138;

	public const int TYPE_FRIEND_LAND_PRICE_SCORE = 139;

	public const int TYPE_FRIEND_LAND_PRICE_RANKING = 140;

	public const int TYPE_FRIEND_LAND_PRICE_RANKING_LIST = 141;

	public const int TYPE_TOWN_BATTLE_PVP = 142;

	public const int TYPE_TOWN_BATTLE_PVP_LIST = 143;

	public const int TYPE_TOWN_BATTLE_PVP_RESULT = 144;

	public const int TYPE_TOWN_BATTLE_PVP_HISTORY = 145;

	public const int TYPE_TOWN_BATTLE_PVP_REWARD = 146;

	public const int TYPE_TOWN_BATTLE_PVP_RANKING = 147;

	public const int TYPE_TOWN_BATTLE_PVP_LOG_POINT = 148;

	public const int TYPE_SIMPLE_TALK = 149;

	public const int TYPE_DEBUG_TEST = 150;

	public int type_;

	public const int MENU_TYPE_BACK_TOWN = 1001;

	public const int MENU_TYPE_FRIEND = 1002;

	public const int MENU_TYPE_MAIL = 1003;

	public const int MENU_TYPE_SUPPLY_TICKET = 1004;

	private const int CONFIG_SOFT_L = 0;

	private const int CONFIG_SOFT_R = 1;

	private const int CONFIG_OFFSET = 2;

	private const int CONFIG_WINDOW_TYPE = 3;

	private const int CONFIG_BLUR = 4;

	private static readonly int[][] configData_;

	public bool untilActiveHide_;

	public int select_;

	private int select2_;

	private int select3_;

	private int buttonValue_;

	private int oldSelect_;

	private int x_;

	private int y_;

	private int loopCounter_;

	private int loopCounter2_;

	private int frame_;

	private int frame2_;

	private int frame3_;

	private int frame4_;

	private int frame5_;

	private int focus_;

	private TextLayout textLay_;

	private TextLayout[] textLays_;

	private int[] menus_;

	private int[] subMenus_;

	private int scrollValue_;

	private int value1_;

	private int value2_;

	private int value3_;

	private int value4_;

	private int value5_;

	private int value6_;

	private int value7_;

	private long longValue1_;

	private int[] array1_;

	private int[] array2_;

	private int[] array3_;

	private int[] array4_;

	private int[][] doubleArray_;

	private int[][][] tripleArray_;

	private long[] longArray1_;

	private long[][][] longTripleArray_;

	private float[][] floatArray_;

	private object[] objects_;

	private int processStep_;

	private int mode_;

	private bool bool1_;

	private bool bool2_;

	private bool bool3_;

	private bool[] boolArray_;

	private int winFlag_;

	private bool save_;

	private Entity entity_;

	private Entity entity2_;

	private List<Entity> entities_;

	private BillingForm billingForm_;

	private string text_;

	private string text2_;

	private string[] textAry_;

	private string[] textAry2_;

	private int textIdx_;

	private int textIdx2_;

	private string[] selectButtons_;

	private string[][] textTable_;

	private string[][] textTable2_;

	private string[][][] textTables_;

	public int humanCharaIndex_;

	public string humanCharaName_;

	public int humanCharaType_;

	private ItemData item_;

	private ShopData shopData_;

	private CharaData character_;

	private CharaData character2_;

	public MapChipData mapchipData_;

	private AnimalData animalData_;

	private VehicleData vehicleData_;

	private JobData jobData_;

	private Image image_;

	private Seb seb_;

	public const int DIALOG_NORMAL = 0;

	public const int DIALOG_HIGH_SPEED_MODE = 1;

	public const int DIALOG_CONSTRUCT_END = 2;

	public const int DIALOG_INDUSTRY_DISCOVER = 3;

	public const int DIALOG_TOWN_BATTLE_RETRY = 4;

	public const int DIALOG_CONSTRUCT_MAX = 5;

	public const int DIALOG_DAILY_BUY_MAX = 6;

	public const int DIALOG_FRIEND_RANKING_ERROR = 7;

	public const int DIALOG_END = 8;

	private const int DLGID_PURCHASE_HIGHSPEED_MODE = 99;

	private const int DLGID_EXIT = 98;

	private const int DLGID_HIGHSPEED_MODE_RENTAL = 88;

	private const int DLGID_24H_AD = 87;

	private DialogRenderMethod DialogRender;

	public const string ButtonHaiIIe = "いいえ\tはい";

	public const int ButtonResultYes = 1;

	public const int ButtonResultNo = 0;

	public const string ButtonShopBonus = "ショップ\tボーナス";

	private const int DialogBoxWidth = 214;

	private const int DialogBoxHeight = 75;

	public int dialogType_;

	public string title_;

	public int dialogId_;

	public bool touchAnywhere_;

	private const int DialogButtonW = 94;

	private const int DialogButtonH = 24;

	private int fontSize_;

	private int saveState_;

	public const int EVENT_HAPPY = 0;

	public const int EVENT_UNHAPPY = 1;

	public const int EVENT_NEW_CUSTOMER = 2;

	public const int EVENT_BUILDING_LEVEL_UP = 3;

	public const int EVENT_NEW_BUILDING = 4;

	public const int EVENT_USE_ITEM = 5;

	public const int EVENT_LOT_ITEM = 6;

	public const int EVENT_DREAM = 7;

	public const int EVENT_INDUSTRY = 8;

	public const int EVENT_NON = 9;

	public const int EVENT_GET_ITEM = 10;

	public const int EVENT_CHARA_PARAMETER_UP = 11;

	public const int EVENT_END = 12;

	private const int EventBgWidth = 232;

	private const int EventBgHeight = 118;

	private const int EventTextWipeLength = 38;

	private bool eventIsFullScreen_;

	private int eventType_;

	private string eventTitle_;

	private string eventText_;

	private int jingle_;

	private EventInitMethod EventInitializer;

	private EventUpdateMethod EventUpdater;

	private EventRenderMethod EventRender;

	private const int RESEVENT_SEB_CHARA_00 = 0;

	private const int RESEVENT_SEB_BG_HAPPY_00 = 1;

	private const int RESEVENT_SEB_BG_NORMAL_00 = 2;

	private const int RESEVENT_SEB_PAPER_STORM = 3;

	private const int RESEVENT_SEB_FRAME = 4;

	private const int RESEVENT_SEB_BG_BUILDING = 5;

	private const int RESEVENT_SEB_GET_L = 6;

	private const int RESEVENT_SEB_OPENING_EVENT_TAPE_CUT = 9;

	private const int RESEVENT_SEB_OPENING_EVENT_TEXT_BOX = 10;

	private const int RESEVENT_SEB_BG_OPENING_00 = 11;

	private const int RESEVENT_SEB_BG_SAD_00 = 12;

	private const int RESEVENT_SEB_BG_BONUS = 13;

	private ResourceManager resEvent_;

	public int wait_;

	public object arg_;

	public object arg2_;

	private Image offscreen_;

	private Offscreen backOffscreen_;

	public long touchInvalidTime_;

	private Vector ary1_;

	private Vector ary2_;

	private Vector ary3_;

	private Vector ary4_;

	private Vector[] aryList_;

	private ScrollList scrollList_;

	private ScrollListElementRenderMethod ScrollListElementRender;

	private ScrollListElementRenderMethod ScrollListBgRedner;

	private int winType_;

	private int winW_;

	private int winH_;

	private const int BUILD_TAB_WIDTH = 44;

	private const int BUILD_TAB_HEIGHT = 19;

	private const int BUILD_BUTTON_WIDTH = 102;

	private const int BUILD_BUTTON_HEIGHT = 75;

	private const int CONFIG_QUALITY = 0;

	private const int CONFIG_RESOLUTION = 1;

	private const int CONFIG_DRAW_FUKIDASHI_HUMAN = 2;

	private const int CONFIG_INFO = 3;

	private const int CONFIG_DRAW_NIGHT = 4;

	private const int CONFIG_DRAW = 5;

	private const int CONFIG_AUTO_SAVE = 6;

	private const int CONFIG_ORIENTATION = 7;

	private const int CONFIG_SCREEN = 8;

	private const int CONFIG_SEASON_IMG = 9;

	private const int CONFIG_ZOOM = 10;

	private const int CONFIG_ANGEL = 11;

	private const int CONFIG_BGM = 12;

	private const int CONFIG_SE = 13;

	private const int CONFIG_END = 14;

	private static readonly string[] CONFIG_NAMES;

	private static readonly string[][] CONFIG_VALUE_NAMES;

	private static readonly int[] CONFIG_VALUES;

	private static readonly bool[] CONFIG_VALUE_REVERSE;

	private static readonly int[] CONFIG_VALUE_MAX;

	private const int NewsLines = 8;

	private string newsTitle_;

	private int page_;

	private int pagesNum_;

	private Vector<ItemData> itemList_;

	private const int ItemShopBoxWidth = 106;

	private const int ItemShopBoxHeight = 34;

	private const int CoinShopBoxWidth = 110;

	private const int CoinShopBoxHeight = 65;

	private long siteTouchBeginTime_;

	private string password_;

	private const int ITEM_BUY_STEP_FADE_IN = 0;

	private const int ITEM_BUY_STEP_FADE_WAITING = 1;

	private const int ITEM_BUY_STEP_FADE_OUT = 2;

	private PaidCostMethod OnPaidCost;

	private int blurFrameSelf_;

	private const int THTYPE_GIFT = 0;

	private const int THSTATE_NONE = 0;

	private const int THSTATE_RUN = 1;

	private const int THSTATE_SUCCESS = 2;

	private const int THSTATE_FAILURE = 3;

	private int threadState_;

	private int threadType_;

	private long threadBeginTime_;

	private int threadFrame_;

	private string error_;

	private JThread th_;

	private string[] gift_;

	private const int WAIT = 0;

	private const int MAIN_MENU_OBJ_ID = 0;

	private const int MAIN_MENU_OBJ_TRANS = 1;

	private const int MAIN_MENU_OBJ_OPEN = 2;

	private const int MAIN_MENU_OBJ_NEW = 3;

	private const int MAIN_MENU_OBJ_ENABLE = 4;

	public const int MAIN_MENU_TOWN_INFO = 0;

	public const int MAIN_MENU_INDUSTRY_INFO = 1;

	public const int MAIN_MENU_NEWS_HISTORY = 2;

	public const int MAIN_MENU_RANK_EVENT = 3;

	public const int MAIN_MENU_WEEK_RANKING = 4;

	public const int MAIN_MENU_FRIEND = 5;

	public const int MAIN_MENU_MAIL = 6;

	public const int MAIN_MENU_BINGO = 7;

	public const int MAIN_MENU_EXPART = 8;

	public const int MAIN_MENU_NOTICE = 9;

	public const int MAIN_MENU_EVENT_DEGREE = 10;

	public const int MAIN_MENU_TOP_RANKING_WEEK = 11;

	public const int MAIN_MENU_TOP_RANKING_EVENT = 12;

	public const int MAIN_MENU_FRIEND_LAND_PRICE = 13;

	public const int MAIN_MENU_HERO_CHANGE = 14;

	public const int MAIN_MENU_SPECIAL_STATUE = 15;

	public const int MAIN_MENU_SETTING = 16;

	public const int MAIN_MENU_HELP = 17;

	public const int MAIN_MENU_EXIT = 18;

	public const int MAIN_MENU_KAIRO_INFO = 19;

	public const int MAIN_MENU_KAIRO_APP = 20;

	public static readonly object[][] NEW_MENU_STATES;

	public const int BOX_TYPE_WND_FULL = 0;

	public const int BOX_TYPE_WND_TOP_SPACE = 1;

	public const int BOX_TYPE_WND_UNDER_SPACE = 2;

	public const int BOX_TYPE_WND_BOTH_SPACE = 3;

	public const int BOX_TYPE_WND_SIDE_SPACE = 4;

	public const int BOX_TYPE_DLG_FULL = 5;

	public const int BOX_TYPE_DLG_TOP_SPACE = 6;

	public const int BOX_TYPE_DLG_UNDER_SPACE = 7;

	public const int BOX_TYPE_DLG_BOTH_SPACE = 8;

	public const int SCROLL_BAR_X_FULL = 219;

	public const int SCROLL_BAR_X_SPACE = 219;

	public const int FINISH_PRODCTION_TIME = 4;

	public int finishFrame_;

	public const int SHIT_SCENE_PRODCTION_TIME = 40;

	public DelegateFunction func_;

	public const int UNDER_BUTTON_X = 71;

	public const int UNDER_BUTTON_Y = 190;

	public const int UNDER_BUTTON_DLG_X = 71;

	public const int UNDER_BUTTON_DLG_Y = 115;

	private LineupData[] linups_;

	private ResourceManager resLineupLayout_;

	private bool IsDrawn_;

	private WebBox webbox_;

	private NewsBanner newsBanner_;

	private int friendLandPriceRankingStep_;

	public const int DAIA_DIALOG_TYPE_NORMAL = 0;

	public const int DAIA_DIALOG_TYPE_YEAR_STAMINA = 1;

	public const int DAIA_DIALOG_TYPE_JOB_CHANGE = 2;

	public const int DAIA_DIALOG_TYPE_MOVEIN = 3;

	public const int DAIA_DIALOG_TYPE_NOT_ENOUGH = 4;

	public const int DAIA_DIALOG_TYPE_TICKET = 5;

	private static int residentSortOrder;

	private const int BUILD_INFO_DLG_ITEM_REMOVE = 100;

	private const int BUILD_INFO_DLG_ITEM_OPEN = 99;

	private const int BUILD_INFO_DLG_ITEM_OPEN_SUBTITUTE = 98;

	private const int BUILD_INFO_DLG_LV_UNLOCK = 97;

	private const int BUILD_STATUS_NORMAL = 0;

	private const int BUILD_STATUS_INFO = 1;

	private const int AROUND_EFF_CATEAGORY_KEY = 0;

	private const int AROUND_EFF_ID_KEY = 1;

	private const int AROUND_EFF_TYPE_KEY = 2;

	private const int AROUND_EFF_VALUE_KEY = 3;

	private const int AROUND_EFF_GROUP_KEY = 4;

	public const int ITEM_LIST_MODE_GAME = 0;

	public const int ITEM_LIST_MODE_ITEM = 1;

	public const int ITEM_LIST_MODE_EQUIP = 2;

	public const int ITEM_LIST_MODE_LOOK = 3;

	public const int ITEM_LIST_MODE_BUILL_LVUP = 4;

	private const int HAPPENING_CHARA_BASE = 10000;

	private const int BUY_FACILITY = 0;

	private const int BUY_ITEM = 1;

	private const int BUY_NET_DAIA = 2;

	private const int BUY_KAIRO_POINT = 3;

	private const int BUY_NET_TICKET = 4;

	private const int TROPTY_STATE_FINISH = 0;

	private const int TROPTY_STATE_RECV_OK = 1;

	private const int TROPTY_STATE_YET = 2;

	private const int RANKING_CHIP_ID = 0;

	private const int RANKING_MY_POSITION = 1;

	private const int RANKING_TOWN_NAME = 2;

	private const int INCOME_BUILD_ID = 0;

	private const int INCOME_BUILD_NUM = 1;

	private const int INCOME_PRICE = 2;

	private const int INCOME_CHARA_LIST = 3;

	private const int HOUSE_INCOME_STEP_ENTRY = 0;

	private const int HOUSE_INCOME_STEP_DETAIL = 1;

	private const int HOUSE_INCOME_HUMAN_STATE_QUEUE = 0;

	private const int HOUSE_INCOME_HUMAN_STATE_ENTRY = 1;

	private const int HOUSE_INCOME_HUMAN_STATE_PAY = 2;

	private const int HOUSE_INCOME_HUMAN_STATE_LEAVE = 3;

	public const int NEWS_EVENT_TYPE_MASTER = 0;

	public const int NEWS_EVENT_TYPE_MARRIAGE = 1;

	public const int NEWS_EVENT_TYPE_EVOLUTION = 2;

	public const int NEWS_EVENT_TYPE_DREAM = 3;

	public const int NEWS_EVENT_TYPE_EXPERT = 4;

	public const int NEWS_EVENT_TYPE_HIGH_PARAM = 5;

	public const int CONSULTATION_TYPE_MARRIGE = 1;

	public const int CONSULTATION_TYPE_CONCOURS = 2;

	private int[][] lifeMoving;

	private const int LIFE_MOVE_TYPE = 0;

	private const int LIFE_MOVE_X = 1;

	private const int LIFE_MOVE_Y = 2;

	private const int LIFE_MOVE_VX = 3;

	private const int LIFE_MOVE_VY = 4;

	private const int LIFE_MOVE_FRAME = 5;

	private const int LIFE_MOVE_ACTION = 6;

	private const int BINGO_STATE_LIST = 0;

	private const int BINGO_STATE_LINE = 1;

	private const int BINGO_STATE_FILL = 2;

	private static HashSet<string> debugBingo;

	public const int WEEK_RANKING_READ_MODE = 0;

	public const int WEEK_RANKING_READ_YEAR = 1;

	public const int WEEK_RANKING_READ_BOOT = 2;

	public const int WEEK_RANKING_READ_REWARD = 3;

	private int CONTEST_POINT_ID;

	private int CONTEST_POINT_X;

	private int CONTEST_POINT_Y;

	private int CONTEST_POINT_VX;

	private int CONTEST_POINT_VY;

	private int CONTEST_POINT_FRAME;

	private int CONTEST_POINT_STATE;

	private int CONTEST_POINT_VALUE;

	private int CONTEST_POINT_FIX_X;

	private int CONTEST_POINT_FIX_Y;

	private const int TAPJOY_SHOW_OFFERWALL = 0;

	private const int TAPJOY_SELECT_MOVIE = 0;

	private const int TAPJOY_SHOW_MOVIE = 1;

	public const int COIN_HISTORY_PAGE_PURCHASE = 0;

	public const int COIN_HISTORY_PAGE_GET_AND_USE = 1;

	private const int COIN_HISTORY_DATE = 0;

	private const int COIN_HISTORY_TYPE = 1;

	private const int COIN_HISTORY_OLD_NUM = 2;

	private const int COIN_HISTORY_NEW_NUM = 3;

	private static readonly string[][] COIN_HISTORY_TEXTS;

	private const int NOTICE_ID = 0;

	private const int NOTICE_LINE_UP_NUMBER = 1;

	private const int RM_KEY_HUMAN_ID = 0;

	private const int RM_KEY_HUMAN_NAME = 1;

	private const int RM_KEY_HUMAN_HP = 2;

	private const int RM_KEY_HUMAN_HP_MAX = 3;

	private const int RM_KEY_HUMAN_X = 4;

	private const int RM_KEY_HUMAN_Y = 5;

	private const int RM_KEY_HUMAN_STATE = 6;

	private const int RM_KEY_HUMAN_FRAME = 7;

	private const int RM_KEY_HUMAN_ORDER = 8;

	private const int RM_KEY_HUMAN_VECX = 9;

	private const int RM_KEY_HUMAN_VECY = 10;

	private const int RM_KEY_HUMAN_ANGLE = 11;

	private const int RM_KEY_HUMAN_ACTION = 12;

	private const int RM_STATE_MOVE = 0;

	private const int RM_STATE_STAY = 1;

	private const int RM_STATE_BT_START = 2;

	private const int RM_STATE_BATTLEING = 3;

	private const int RM_STATE_DEAD_MOVE = 4;

	private const int RM_STATE_DEAD = 5;

	public const int DAIYA_CAMPAIGN_MODE_FIRST_MONTH = 0;

	public const int DAIYA_CAMPAIGN_MODE_BEGINNER = 1;

	public const int DAIYA_CAMPAIGN_MODE_FIVE_DAY = 2;

	private const int DESTORY_KAIRO_COUNT = 7;

	public const int KAIRO_VECX = 0;

	public const int KAIRO_VECY = 1;

	public const int KAIRO_ANGLE = 2;

	private const int BT_KEY_HUMAN_ID = 0;

	private const int BT_KEY_HUMAN_NAME = 1;

	private const int BT_KEY_HUMAN_HP = 2;

	private const int BT_KEY_HUMAN_HP_MAX = 3;

	private const int BT_KEY_HUMAN_X = 4;

	private const int BT_KEY_HUMAN_Y = 5;

	private const int BT_KEY_HUMAN_STATE = 6;

	private const int BT_KEY_HUMAN_FRAME = 7;

	private const int BT_KEY_HUMAN_ORDER = 8;

	private const int BT_KEY_HUMAN_VECX = 9;

	private const int BT_KEY_HUMAN_VECY = 10;

	private const int BT_KEY_HUMAN_ANGLE = 11;

	private const int BT_KEY_HUMAN_ACTION = 12;

	private const int BT_KEY_HUMAN_AURA = 13;

	private const int BT_STATE_MOVE = 0;

	private const int BT_STATE_STAY = 1;

	private const int BT_STATE_BT_START = 2;

	private const int BT_STATE_BATTLEING = 3;

	private const int BT_STATE_DEAD_MOVE = 4;

	private const int BT_STATE_DEAD = 5;

	private const int ANIMAL_OR_VEHICLE_GET_STEP_ENTERING = 0;

	private const int ANIMAL_OR_VEHICLE_GET_STEP_DISCOVERING = 1;

	private const int ANIMAL_OR_VEHICLE_GET_STEP_WAITING = 2;

	private const int JOB_LEVE_UP_STEP_FADE_IN = 0;

	private const int JOB_LEVE_UP_STEP_WAIT = 1;

	private const int JOB_LEVE_UP_STEP_FADE_OUT = 2;

	private static int degreePageCache_;

	private const int WEB_VIEW_STEP_SAVE = 0;

	private const int WEB_VIEW_STEP_SHOW = 1;

	private const int WEB_VIEW_STEP_CLOSE = 2;

	private const int MODE_SPECIAL_STATUE_NORMAL = 0;

	private const int MODE_SPECIAL_STATUE_GET = 1;

	private static long friendScoreCache_;

	private static long localBattleLogCheckTime_;

	private static bool transition;

	private Vector confetti_;

	private int confettiStartY;

	private int confettiEndY;

	private Vector fireWorks_;

	private Rect fireWorksRect_;

	private int fireWorksRate_;

	private static int[] FillCaption_result;

	private static int[] FillCaption4_result;

	private bool Blur
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int winType => 0;

	public override string ToString()
	{
		return null;
	}

	public SubForm()
		: base(0)
	{
	}

	public SubForm(int type)
		: base(0)
	{
	}

	public SubForm(int type, int x, int y)
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	public static SubForm MakeDialog(string text, string buttons = "了解", int defaultSelect = 0, string title = "メッセージ", int fontSize = 12, bool noSoftKey = false)
	{
		return null;
	}

	public static SubForm MakeDialog(int type, string text, string buttons = "了解", int defaultSelect = 0, string title = "メッセージ", object arg = null, int fontSize = 12, bool noSoftKey = false)
	{
		return null;
	}

	public void InitDialog()
	{
	}

	public bool UpdateDialog()
	{
		return false;
	}

	public void DrawDialog(Graphics g)
	{
	}

	public static SubForm MakeDaiyaRecoverDialog(int type, string text, int cost = 0, string buttons = "いいえ\tはい", int defaultSelect = 0, string title = "メッセージ", int value = 0)
	{
		return null;
	}

	public static string CreateRecoverText(string doWord, int cost, string typeName = "ダイヤ")
	{
		return null;
	}

	public void InitDaiaRecoverDialog()
	{
	}

	public bool UpdateDaiaRecoverDialog()
	{
		return false;
	}

	public void DrawDaiaRecoverDialog(Graphics g)
	{
	}

	public static SubForm MakeTalkForm(int talkId, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int talkId, int charaIndex, string arg = "")
	{
		return null;
	}

	public static SubForm MakeTalkForm(int talkId, Entity human, string arg = "")
	{
		return null;
	}

	public static SubForm MakeTalkForm(int charaIndex, string text, string arg, string name = "", int charaType = 0, bool? autoScale = null)
	{
		return null;
	}

	private void InitTalk()
	{
	}

	private bool UpdateTalk()
	{
		return false;
	}

	private void DrawTalk(Graphics g)
	{
	}

	public static SubForm MakeEventDebug(int id, string txt, string arg = "", int[] scr = null, bool save = false)
	{
		return null;
	}

	public static SubForm MakeEvent(int id, string arg = "", int[] scr = null, bool save = false)
	{
		return null;
	}

	public static SubForm MakeEvent(int id, string title, string text, bool isFullScreen = false, string arg = "", int[] scr = null, bool save = false)
	{
		return null;
	}

	public static SubForm MakeEvent(string eventData, string arg, int[] scr = null, bool save = false)
	{
		return null;
	}

	public static SubForm MakeGetEvent(int type, int id, int num, bool save = false)
	{
		return null;
	}

	private void InitEvent()
	{
	}

	private bool UpdateEvent()
	{
		return false;
	}

	private void DrawEvent(Graphics g)
	{
	}

	private void InitConfig()
	{
	}

	private bool UpdateConfig()
	{
		return false;
	}

	private void DrawConfig(Graphics g)
	{
	}

	private void InitManual()
	{
	}

	private bool UpdateManual()
	{
		return false;
	}

	private void DrawManual(Graphics g)
	{
	}

	private void InitSave()
	{
	}

	private bool UpdateSave()
	{
		return false;
	}

	private void DrawSave(Graphics g)
	{
	}

	public static SubForm MakeNews(int id, string arg)
	{
		return null;
	}

	private void InitNews()
	{
	}

	private bool UpdateNews()
	{
		return false;
	}

	private void DrawNews(Graphics g)
	{
	}

	public static SubForm CreateWait(int wait)
	{
		return null;
	}

	private void InitWait()
	{
	}

	private bool UpdateWait()
	{
		return false;
	}

	private void DrawWait(Graphics g)
	{
	}

	private void AddMainMenu(int[] menus, bool clear = true)
	{
	}

	private void AddSubMenu(int[] menus, bool clear = true)
	{
	}

	private void AddMenu(ref int[] menus, int menuId)
	{
	}

	private void InitMainMenu()
	{
	}

	private void UpdateSoftLabel()
	{
	}

	private void InitBuild()
	{
	}

	private void SetBuildScrollList()
	{
	}

	private bool UpdateBuild()
	{
		return false;
	}

	private void DrawBuild(Graphics g)
	{
	}

	public static SubForm CreateLobi(int type, int number)
	{
		return null;
	}

	private void InitLobi()
	{
	}

	private bool UpdateLobi()
	{
		return false;
	}

	private void DrawLobi(Graphics g)
	{
	}

	public static SubForm CreatePayCost(int cost, int currency, PaidCostMethod paidCostMethod)
	{
		return null;
	}

	private void InitPayCost()
	{
	}

	private bool UpdatePayCost()
	{
		return false;
	}

	private void DrawPayCost(Graphics g)
	{
	}

	private void InitMenu()
	{
	}

	private int GetMenuNumber(int index)
	{
		return 0;
	}

	private void SetMenuList()
	{
	}

	private bool UpdateMenu()
	{
		return false;
	}

	private void DrawMenu(Graphics g)
	{
	}

	private void InitResidentList()
	{
	}

	private void CraeteDearList()
	{
	}

	private bool UpdateResidentList()
	{
		return false;
	}

	private Vector ResidentSort(int order)
	{
		return null;
	}

	private void DrawResidentList(Graphics g)
	{
	}

	public static SubForm MakeResidentInfo(Entity humanEnt, int page)
	{
		return null;
	}

	private void InitResidentInfo()
	{
	}

	private bool UpdateResidentInfo()
	{
		return false;
	}

	private void DrawResidentInfo(Graphics g)
	{
	}

	private void InitGameExit()
	{
	}

	private void UpdateGameExit()
	{
	}

	public static SubForm MakeBuildStatus(int xi, int yi)
	{
		return null;
	}

	public static SubForm MakeBuildStatusInfo(MapChipData data)
	{
		return null;
	}

	private void InitBuildingStatus()
	{
	}

	private bool UpdateBuildingStatus()
	{
		return false;
	}

	private void DrawBuildingStatus(Graphics g)
	{
	}

	private void InitExpertShopList()
	{
	}

	private bool UpdateExpertShopList()
	{
		return false;
	}

	private void DrawExpertShopList(Graphics g)
	{
	}

	public static SubForm MakeShiftScene(DelegateFunction func)
	{
		return null;
	}

	public void InitShiftScene()
	{
	}

	public bool UpdateShiftScene()
	{
		return false;
	}

	public void DrawShiftScene(Graphics g)
	{
	}

	public static SubForm MakeItemList(int mode, Entity ent = null)
	{
		return null;
	}

	public void InitItemList()
	{
	}

	public bool UpdateItemList()
	{
		return false;
	}

	public void DrawItemList(Graphics g)
	{
	}

	public void InitItemCreate()
	{
	}

	public bool UpdateItemCreate()
	{
		return false;
	}

	public void DrawItemCreate(Graphics g)
	{
	}

	public static SubForm MakeSubMenu(int value, int index)
	{
		return null;
	}

	public void InitSubMenu()
	{
	}

	public bool UpdateSubMenu()
	{
		return false;
	}

	public void DrawSubMenu(Graphics g)
	{
	}

	public SubForm MakeJobList(Entity entHuman)
	{
		return null;
	}

	public void InitJobList()
	{
	}

	public bool UpdateJobList()
	{
		return false;
	}

	public void DrawJobList(Graphics g)
	{
	}

	public SubForm MakeJobChange(Entity entHuman, int toJobId)
	{
		return null;
	}

	public void InitJobChange()
	{
	}

	public bool UpdateJobChange()
	{
		return false;
	}

	public void DrawJobChange(Graphics g)
	{
	}

	public SubForm MakeJobChallenge(Entity entHuman, int toJobId, bool forceSuccess)
	{
		return null;
	}

	public void InitJobChallenge()
	{
	}

	public bool UpdateJobChallenge()
	{
		return false;
	}

	public void DrawJobChallenge(Graphics g)
	{
	}

	public void InitIndustrySelect(bool init = true)
	{
	}

	public bool UpdateIndustrySelect()
	{
		return false;
	}

	public void DrawIndustrySelect(Graphics g)
	{
	}

	public static SubForm MakeIndustrySelectDetail(Vector data, int index)
	{
		return null;
	}

	public void InitIndustrySelectDetail()
	{
	}

	public bool UpdateIndustrySelectDetail()
	{
		return false;
	}

	public static void IndustryBuyExe(int insertNum, ShopData data, bool dialog = true)
	{
	}

	public void DrawIndustrySelectDetail(Graphics g)
	{
	}

	public static SubForm MakeMessageDialog(string text, int se = 18)
	{
		return null;
	}

	public void InitMessageDialog()
	{
	}

	public bool UpdateMessageDialog()
	{
		return false;
	}

	public void DrawMessageDialog(Graphics g)
	{
	}

	public static SubForm MakeIndustryDiscover(int number)
	{
		return null;
	}

	public void InitIndustryDiscover()
	{
	}

	public bool UpdateIndustryDiscover()
	{
		return false;
	}

	public void DrawIndustryDiscover(Graphics g)
	{
	}

	public static SubForm MakeBuyIndustry(ShopData shop, int type)
	{
		return null;
	}

	public void InitBuyIndustry()
	{
	}

	public bool UpdateBuyIndustry()
	{
		return false;
	}

	public void DrawBuyIndustry(Graphics g)
	{
	}

	public void InitStaminaLack()
	{
	}

	public bool UpdateStaminaLack()
	{
		return false;
	}

	public void DrawStaminaLack(Graphics g)
	{
	}

	public static SubForm MakeTownProjectSelect(int page)
	{
		return null;
	}

	public void InitTownProjectSelect()
	{
	}

	public bool UpdateTownProjectSelect()
	{
		return false;
	}

	public void DrawTownProjectSelect(Graphics g)
	{
	}

	public void InitTownProjectList()
	{
	}

	public bool UpdateTownProjectList()
	{
		return false;
	}

	public void DrawTownProjectList(Graphics g)
	{
	}

	public static SubForm MakeMovein(List<int> list, int buildX, int buildY)
	{
		return null;
	}

	public void InitMovein()
	{
	}

	public bool UpdateMovein()
	{
		return false;
	}

	public void DrawMovein(Graphics g)
	{
	}

	public void InitTrophy(bool resetUpdate = false)
	{
	}

	public bool UpdateTrophy()
	{
		return false;
	}

	public void DrawTrophy(Graphics g)
	{
	}

	public void InitKiyaku()
	{
	}

	public bool UpdateKiyaku()
	{
		return false;
	}

	public void DrawKiyaku(Graphics g)
	{
	}

	public static SubForm MakeMoveinPro(Entity ent)
	{
		return null;
	}

	public void InitMoveinPro()
	{
	}

	public bool UpdateMoveinPro()
	{
		return false;
	}

	public void DrawMoveinPro(Graphics g)
	{
	}

	public static SubForm MakeYearRanking()
	{
		return null;
	}

	public void InitYearRanking()
	{
	}

	public bool UpdateYearRanking()
	{
		return false;
	}

	public void DrawYearRanking(Graphics g)
	{
	}

	public static SubForm MakeLandPrices()
	{
		return null;
	}

	private Entity GetTopLandPriceBuild()
	{
		return null;
	}

	public void InitLandPrices()
	{
	}

	public bool UpdateLandPrices()
	{
		return false;
	}

	public void DrawLandPrices(Graphics g)
	{
	}

	public static SubForm MakeHouseIncome()
	{
		return null;
	}

	public void InitHouseIncome()
	{
	}

	public bool UpdateHouseIncome()
	{
		return false;
	}

	public void DrawHouseIncome(Graphics g)
	{
	}

	public static SubForm MakeGraphChart()
	{
		return null;
	}

	public void InitGraphChart()
	{
	}

	public bool UpdateGraphChart()
	{
		return false;
	}

	public void DrawGraphChart(Graphics g)
	{
	}

	public static SubForm MakeOpenGroupArea(int areaId)
	{
		return null;
	}

	public void InitGroupArea()
	{
	}

	public bool UpdateGroupArea()
	{
		return false;
	}

	public void DrawGroupArea(Graphics g)
	{
	}

	public static SubForm MakeRankUp(int level)
	{
		return null;
	}

	public void InitRankUp()
	{
	}

	public bool UpdateRankUp()
	{
		return false;
	}

	public void DrawRankUp(Graphics g)
	{
	}

	public static SubForm MakeTourEvent(int town, List<int> charaIds)
	{
		return null;
	}

	public void InitTourEvent()
	{
	}

	public bool UpdateTourEvent()
	{
		return false;
	}

	public void DrawTourEvent(Graphics g)
	{
	}

	public static SubForm MakeTownProjectReport(int projectId)
	{
		return null;
	}

	public void InitTownProjectReport()
	{
	}

	public bool UpdateTownProjectReport()
	{
		return false;
	}

	public void DrawTownProjectReport(Graphics g)
	{
	}

	public static SubForm MakeMission()
	{
		return null;
	}

	public void InitMission()
	{
	}

	public bool UpdateMission()
	{
		return false;
	}

	public void DrawMission(Graphics g)
	{
	}

	public static SubForm MakeNewsEvent(CharaData chara1, CharaData chara2, int newsType, int exVale1 = 0, int exVale2 = 0, Entity hum1 = null, Entity hum2 = null)
	{
		return null;
	}

	public void InitNewsEvent()
	{
	}

	public bool UpdateNewsEvent()
	{
		return false;
	}

	public void DrawNewsEvent(Graphics g)
	{
	}

	public static SubForm MakeJobBonusPointUp(CharaData chara, int masterJobId)
	{
		return null;
	}

	public static SubForm MakeTownBonusPointUp(int[] bounusList)
	{
		return null;
	}

	public void InitJobBonusPointUp()
	{
	}

	public bool UpdateJobPointBonusUp()
	{
		return false;
	}

	public void DrawJobPointBonusUp(Graphics g)
	{
	}

	private bool DrawPointPrameter(Graphics g)
	{
		return false;
	}

	public static SubForm MakeConsultationConfirm(Entity myHuman, Entity targetHuman, int type, int value = 0)
	{
		return null;
	}

	public void InitConsultation()
	{
	}

	public bool UpdateConsultation()
	{
		return false;
	}

	public void DrawConsultation(Graphics g)
	{
	}

	public int GetConsultationCostType(int type, Entity hum1, Entity hum2)
	{
		return 0;
	}

	public int GetConsultationCostValue(int type, Entity hum1, Entity hum2, int dataid)
	{
		return 0;
	}

	public int CalcConsultationSubstituteCost(int type, int cost)
	{
		return 0;
	}

	public static SubForm MakeProposeProduction(Entity myHuman, Entity targetHuman, int dearPoint)
	{
		return null;
	}

	public void InitProposeProduction()
	{
	}

	public bool UpdateProposeProduction()
	{
		return false;
	}

	public void DrawProposeProduction(Graphics g)
	{
	}

	public static SubForm MakeMarriedSetting(Entity myHuman, Entity targetHuman)
	{
		return null;
	}

	public void InitMarriedSetting()
	{
	}

	public bool UpdateMarriedSetting()
	{
		return false;
	}

	public void DrawMarriedSetting(Graphics g)
	{
	}

	public static SubForm MakeHouseLife(Entity human)
	{
		return null;
	}

	public void InitHouseLife()
	{
	}

	public bool UpdateHouseLife()
	{
		return false;
	}

	public void DrawHouseLife(Graphics g)
	{
	}

	public static SubForm MakeDreamList(Entity human, int mode = 0)
	{
		return null;
	}

	public void InitDreamList()
	{
	}

	public bool UpdateDreamList()
	{
		return false;
	}

	public void DrawDreamList(Graphics g)
	{
	}

	public void _DreamList(Graphics g, bool drawStamp)
	{
	}

	public void _DreamStamp(Graphics g, int x, int y, bool drawFont = true)
	{
	}

	public static SubForm MakeTreasureList(Entity human)
	{
		return null;
	}

	public void InitTreasureList()
	{
	}

	public bool UpdateTreasureList()
	{
		return false;
	}

	public void DrawTreasureList(Graphics g)
	{
	}

	public static SubForm MakeTreasureComplete(Entity human, int getTreasureId, int deicoverJobId)
	{
		return null;
	}

	public void InitTreasureComplete()
	{
	}

	public bool UpdateTreasureComplete()
	{
		return false;
	}

	public void DrawTreasureComplete(Graphics g)
	{
	}

	public static SubForm MakeDreamFilled(Entity human, int[] stamp)
	{
		return null;
	}

	public void InitDreamFilled()
	{
	}

	public bool UpdateDreamFilled()
	{
		return false;
	}

	public void DrawDreamFilled(Graphics g)
	{
	}

	public static SubForm MakeJobBingo(Entity human)
	{
		return null;
	}

	public void InitJobBingo()
	{
	}

	public bool UpdateJobBingo()
	{
		return false;
	}

	public void DrawJobBingo(Graphics g)
	{
	}

	public static SubForm MakeShopLevelUp(Entity shop)
	{
		return null;
	}

	public void InitShopLevelUp()
	{
	}

	public bool UpdateShopLevelUp()
	{
		return false;
	}

	public void DrawShopLevelUp(Graphics g)
	{
	}

	public static SubForm MakeShopNewOpen(Entity shop)
	{
		return null;
	}

	public void InitShopNewOpen()
	{
	}

	public bool UpdateShopNewOpen()
	{
		return false;
	}

	public void DrawShopNewOpen(Graphics g)
	{
	}

	public static SubForm MakeRemovalSelect(Entity obstacle)
	{
		return null;
	}

	public void InitRemovalSelect()
	{
	}

	public bool UpdateRemovalSelect()
	{
		return false;
	}

	public void DrawRemovalSelect(Graphics g)
	{
	}

	public static SubForm MakeRemoval(Entity obstacle, Entity chara)
	{
		return null;
	}

	public void InitRemoval()
	{
	}

	public bool UpdateRemoval()
	{
		return false;
	}

	public void DrawRemoval(Graphics g)
	{
	}

	public static SubForm MakeNetFirstSelect()
	{
		return null;
	}

	public void InitNetFirstSelect()
	{
	}

	public bool UpdateNetFirstSelect()
	{
		return false;
	}

	public void DrawNetFirstSelect(Graphics g)
	{
	}

	public static SubForm MakeNetFirstSelectOwner()
	{
		return null;
	}

	public void InitNetFirstSelectOwner()
	{
	}

	public bool UpdateNetFirstSelectOwner()
	{
		return false;
	}

	public void DrawNetFirstSelectOwner(Graphics g)
	{
	}

	public static SubForm MakeNetFirstSelectRecruit()
	{
		return null;
	}

	public void InitNetFirstSelectRecruit()
	{
	}

	public bool UpdateNetFirstSelectRecruit()
	{
		return false;
	}

	public void DrawNetFirstSelectRecruit(Graphics g)
	{
	}

	public static SubForm MakeNetFirstReselect()
	{
		return null;
	}

	public void InitNetFirstReselect()
	{
	}

	public bool UpdateNetFirstReselect()
	{
		return false;
	}

	public void DrawNetFirstReselect(Graphics g)
	{
	}

	public void GetEventMapList(int mode)
	{
	}

	public static SubForm MakeNetFirstProduction(int restTime, int eMapId, int rewardNum, int eventid)
	{
		return null;
	}

	public void InitNetFirstProdction()
	{
	}

	public bool UpdateNetFirstProdction()
	{
		return false;
	}

	public void DrawNetFirstProdction(Graphics g)
	{
	}

	public static SubForm MakeNetResident(bool moveTown, bool getSupplyTicket)
	{
		return null;
	}

	public void InitNetResident()
	{
	}

	public bool UpdateNetResident()
	{
		return false;
	}

	public static int CalcSortHuman(Entity hum)
	{
		return 0;
	}

	public void DrawNetResident(Graphics g)
	{
	}

	public static SubForm MakeNetResidentSelect()
	{
		return null;
	}

	public void InitNetResidentSelect()
	{
	}

	public bool UpdateNetResidentSelect()
	{
		return false;
	}

	public void DrawNetResidentSelect(Graphics g)
	{
	}

	public static SubForm MakeNetTownMemberPoint()
	{
		return null;
	}

	public void InitNetTownMemberPoint()
	{
	}

	public bool UpdateNetTownMemberPoint()
	{
		return false;
	}

	public void DrawNetTownMemberPoint(Graphics g)
	{
	}

	public static SubForm MakeBuildUpNetTown(int id)
	{
		return null;
	}

	public void InitBuildUpNetTown()
	{
	}

	public bool UpdateBuildUpNetTown()
	{
		return false;
	}

	public void DrawBuildUpNetTown(Graphics g)
	{
	}

	public static SubForm MakeNetTownComplete(int evDataId)
	{
		return null;
	}

	public void InitNetTownComplete()
	{
	}

	public bool UpdateNetTownComplete()
	{
		return false;
	}

	public void DrawNetTownComplete(Graphics g)
	{
	}

	public void _DrawAlreadyReward(Graphics g, int x, int y)
	{
	}

	public static SubForm MakeTrophyProduction()
	{
		return null;
	}

	public void InitTrophyProduction()
	{
	}

	public bool UpdateTrophyProduction()
	{
		return false;
	}

	public void DrawTrophyProduction(Graphics g)
	{
	}

	public static SubForm MakeNetEndProduction(int evDataId)
	{
		return null;
	}

	public void InitNetEndProduction()
	{
	}

	public bool UpdateNetEndProduction()
	{
		return false;
	}

	public void DrawNetEndProduction(Graphics g)
	{
	}

	public static SubForm MakeWeekFriendRanking(int mode, int weeknum)
	{
		return null;
	}

	private void InitWeekFriendRanking()
	{
	}

	private void WeekFriendRankingConnect()
	{
	}

	private bool UpdateWeekFriendRanking()
	{
		return false;
	}

	private void DrawWeekFriendRanking(Graphics g)
	{
	}

	public int CalcWeekBounus(Vector vec, int order)
	{
		return 0;
	}

	public static SubForm MakeWeekRankingBonus(int order, int bonusVal)
	{
		return null;
	}

	private void InitWeekRankingBonus()
	{
	}

	private bool UpdateWeekRankingBonus()
	{
		return false;
	}

	private void DrawWeekRankingBonus(Graphics g)
	{
	}

	public static SubForm MakeContestGo(int contestId, Entity ent)
	{
		return null;
	}

	private void InitContestGo()
	{
	}

	private bool UpdateContestGo()
	{
		return false;
	}

	private void DrawContestGo(Graphics g)
	{
	}

	private static SubForm MakeContestHall(int contestId, Vector ary, Entity myChara)
	{
		return null;
	}

	private void InitContestHall()
	{
	}

	private bool UpdateContestHall()
	{
		return false;
	}

	private void DrawContestHall(Graphics g)
	{
	}

	private void DrawModerator(Graphics g, string text)
	{
	}

	private void DrawContestComment(Graphics g, string text, int charaImg, string name)
	{
	}

	private void UpdatePointObject()
	{
	}

	public static SubForm MakeHappeningSlot(int type)
	{
		return null;
	}

	public void InitHappeningSlot()
	{
	}

	public bool UpdateHappeningSlot()
	{
		return false;
	}

	public void DrawHappeningSlot(Graphics g)
	{
	}

	public static SubForm MakeReturnHappeningChara(int type)
	{
		return null;
	}

	public void InitReturnHappeningChara()
	{
	}

	public bool UpdateReturnHappeningChara()
	{
		return false;
	}

	public void DrawReturnHappeningChara(Graphics g)
	{
	}

	public void InitNewsList()
	{
	}

	public bool UpdateNewsList()
	{
		return false;
	}

	public void DrawNewsList(Graphics g)
	{
	}

	public void InitIndustryInfoList()
	{
	}

	public bool UpdateIndustryInfoList()
	{
		return false;
	}

	public void DrawIndustryInfoList(Graphics g)
	{
	}

	public void InitTownInfomation()
	{
	}

	public bool UpdateTownInfomation()
	{
		return false;
	}

	public void DrawTownInfomation(Graphics g)
	{
	}

	public static SubForm MakeGiveUpMovein(CharaData chara)
	{
		return null;
	}

	public void InitGiveUpMovein()
	{
	}

	public bool UpdateGiveUpMovein()
	{
		return false;
	}

	public void DrawGiveUpMovein(Graphics g)
	{
	}

	public void InitTownBounusList()
	{
	}

	public bool UpdateTownBounusList()
	{
		return false;
	}

	public void DrawTownBounusList(Graphics g)
	{
	}

	public void InitInputTownName()
	{
	}

	public bool UpdateInputTownName()
	{
		return false;
	}

	public void DrawInputTownName(Graphics g)
	{
	}

	public void InitHeroSetting()
	{
	}

	public bool UpdateHeroSetting()
	{
		return false;
	}

	public void DrawHeroSetting(Graphics g)
	{
	}

	public void DrawSimpleArrowLR(Graphics g, int centerX, int y, int w, int select, TouchOption touch = null)
	{
	}

	public void InitChat()
	{
	}

	public bool UpdateChat()
	{
		return false;
	}

	public void DrawChat(Graphics g)
	{
	}

	public static SubForm MakeTapjoy(int contentType)
	{
		return null;
	}

	public void InitTapJoy()
	{
	}

	public bool UpdateTapJoy()
	{
		return false;
	}

	public void DrawTapJoy(Graphics g)
	{
	}

	public void InitKairoKulab()
	{
	}

	public bool UpdateKairoKulab()
	{
		return false;
	}

	public void DrawKairoKulab(Graphics g)
	{
	}

	public static SubForm CreateScreenshot(bool isFromShop)
	{
		return null;
	}

	public void InitScreenShot()
	{
	}

	public bool UpdateScreenShot()
	{
		return false;
	}

	public void DrawScreenShot(Graphics g)
	{
	}

	public void InitNewsPop()
	{
	}

	public bool UpdateNewsPop()
	{
		return false;
	}

	public void DrawNewsPop(Graphics g)
	{
	}

	public static SubForm MakeCoinHistory(int page)
	{
		return null;
	}

	private void InitCoinHistory()
	{
	}

	private bool UpdateCoinHistory()
	{
		return false;
	}

	private void DrawCoinHistory(Graphics g)
	{
	}

	public static SubForm MakeBulletinBoard(int eventid = -1, bool allOpen = false)
	{
		return null;
	}

	private void InitBulletinBoard()
	{
	}

	private bool UpdateBulletinBoard()
	{
		return false;
	}

	private void DrawBulletinBoard(Graphics g)
	{
	}

	public static SubForm MakeMissionClear()
	{
		return null;
	}

	private void InitMissionClear()
	{
	}

	private bool UpdateMissionClear()
	{
		return false;
	}

	private void DrawMissionClear(Graphics g)
	{
	}

	public static SubForm MakeGroupAreaInfo(int areaId)
	{
		return null;
	}

	public void InitGroupAreaInfo()
	{
	}

	public bool UpdateGroupAreaInfo()
	{
		return false;
	}

	public void DrawGroupAreaInfo(Graphics g)
	{
	}

	public static SubForm MakeBigRemoval(Entity obstacle)
	{
		return null;
	}

	public void InitBigRemoval()
	{
	}

	public bool UpdateBigRemoval()
	{
		return false;
	}

	public void DrawBigRemoval(Graphics g)
	{
	}

	public void InitGoldPassExplan()
	{
	}

	public bool UpdateGoldPassExplan()
	{
		return false;
	}

	public void DrawGoldPassExplan(Graphics g)
	{
	}

	public static SubForm MakeBeginnerCampaign(int mode)
	{
		return null;
	}

	public void InitBeginnerCampaign()
	{
	}

	public bool UpdateBeginnerCampaign()
	{
		return false;
	}

	public void DrawBeginnerCampaign(Graphics g)
	{
	}

	private void InitRankUpChallengeOpen()
	{
	}

	private bool UpdateRankUpChallengeOpen()
	{
		return false;
	}

	private void DrawRankUpChallengeOpen(Graphics g)
	{
	}

	public static SubForm MakeShopAnnounce(ShopData shop)
	{
		return null;
	}

	private void InitShopAnnounce()
	{
	}

	public bool UpdateShopAnnounce()
	{
		return false;
	}

	public void DrawShopAnnounce(Graphics g)
	{
	}

	private void InitGetServerTime()
	{
	}

	public bool UpdateGetServerTime()
	{
		return false;
	}

	public void DrawGetServerTime(Graphics g)
	{
	}

	public static SubForm MakeSetEventMapComment(int person, bool netSetting = false)
	{
		return null;
	}

	private void InitSetEventMapComment()
	{
	}

	public bool UpdateSetEventMapComment()
	{
		return false;
	}

	public void DrawSetEventMapComment(Graphics g)
	{
	}

	private void InitSetEventMapCommentList()
	{
	}

	public bool UpdateSetEventMapCommentList()
	{
		return false;
	}

	public void DrawSetEventMapCommentList(Graphics g)
	{
	}

	private void InitLoginBonusBase()
	{
	}

	public bool UpdateLoginBonusBase()
	{
		return false;
	}

	public void DrawLoginBonusBase(Graphics g)
	{
	}

	public static SubForm MakeMenuOpenProduction(int menu)
	{
		return null;
	}

	private void InitMenuOpenProduction()
	{
	}

	private bool UpdateMenuOpenProduction()
	{
		return false;
	}

	private void DrawMenuOpenProduction(Graphics g)
	{
	}

	public static SubForm MakeNetTownBattle(Entity obstacle)
	{
		return null;
	}

	public void InitNetTownBattle()
	{
	}

	public void ResetNetToenBattle(int battleCount)
	{
	}

	public bool UpdateNetTownBattle()
	{
		return false;
	}

	public void DrawNetTownBattle(Graphics g)
	{
	}

	public static SubForm MakeNetBattlePoint(int before, int after)
	{
		return null;
	}

	private void InitNetBattlePoint()
	{
	}

	private bool UpdateNetBattlePoint()
	{
		return false;
	}

	private void DrawNetBattlePoint(Graphics g)
	{
	}

	public static SubForm MakeHighScoreBonus(int point)
	{
		return null;
	}

	private void InitHighScoreBonus()
	{
	}

	private bool UpdateHighScoreBonus()
	{
		return false;
	}

	private void DrawHighScoreBonus(Graphics g)
	{
	}

	private void InitAppliStore()
	{
	}

	public bool UpdateAppliStore()
	{
		return false;
	}

	public void DrawAppliStore(Graphics g)
	{
	}

	public static SubForm MakeAnimalGet(Entity human, AnimalData animal, MapChipData mapChip)
	{
		return null;
	}

	public static SubForm MakeVehicleGet(Entity human, VehicleData vehicle, MapChipData mapChip)
	{
		return null;
	}

	private void InitAnimalOrVehicleGet()
	{
	}

	private bool UpdateAnimalOrVehicleGet()
	{
		return false;
	}

	private void DrawAnimalOrVehicleGet(Graphics g)
	{
	}

	public static SubForm MakeJobLevelUp(JobData job)
	{
		return null;
	}

	public void InitJobLevelUp()
	{
	}

	public bool UpdateJobLevelUp()
	{
		return false;
	}

	public void DrawJobLevelUp(Graphics g)
	{
	}

	public static SubForm MakeAppliVersionUp()
	{
		return null;
	}

	private void InitAppliVersionUp()
	{
	}

	public bool UpdateAppliVersionUp()
	{
		return false;
	}

	public void DrawAppliVersionUp(Graphics g)
	{
	}

	public static SubForm MakeReviewAnnounce()
	{
		return null;
	}

	private void InitReviewAnnounce()
	{
	}

	public bool UpdateReviewAnnounce()
	{
		return false;
	}

	public void DrawReviewAnnounce(Graphics g)
	{
	}

	public static SubForm MakeTrialFriend()
	{
		return null;
	}

	private void InitTrialFriend()
	{
	}

	public bool UpdateTrialFriend()
	{
		return false;
	}

	public void DrawTrialFriend(Graphics g)
	{
	}

	private void TrialFriendConnect()
	{
	}

	public static SubForm MakeWeeklRankingScore(int page = 0)
	{
		return null;
	}

	private void InitWeekRankingScore()
	{
	}

	public bool UpdateWeekRankingScore()
	{
		return false;
	}

	public void DrawWeekRankingScore(Graphics g)
	{
	}

	private void WeekScoreListConnect(int mode)
	{
	}

	public static SubForm MakeEventRankingScore(int page = 0)
	{
		return null;
	}

	private void InitEventRankingScore()
	{
	}

	public bool UpdateEventRankingScore()
	{
		return false;
	}

	public void DrawEventRankingScore(Graphics g)
	{
	}

	private void EventScoreListConnect(int mode)
	{
	}

	public static SubForm MakeEventDegree()
	{
		return null;
	}

	private void InitEventDegree()
	{
	}

	public bool UpdateEventDegree()
	{
		return false;
	}

	public void DrawEventDegree(Graphics g)
	{
	}

	private void DegreePointConnect()
	{
	}

	public static SubForm MakeEventDegreePointUp(Vector data)
	{
		return null;
	}

	private void InitEventDegreePointUp()
	{
	}

	public bool UpdateEventDegreePointUp()
	{
		return false;
	}

	public void DrawEventDegreePointUp(Graphics g)
	{
	}

	public static SubForm CreateItemUseNumSelect(ItemData item)
	{
		return null;
	}

	private void InitItemUseNumSelect()
	{
	}

	private bool UpdateItemUseNumSelect()
	{
		return false;
	}

	private void DrawItemUseNumSelect(Graphics g)
	{
	}

	public static SubForm MakeChipReleaseMenu()
	{
		return null;
	}

	private void InitChipReleaseMenu()
	{
	}

	private bool UpdateChipReleaseMenu()
	{
		return false;
	}

	private void DrawChipReleaseMenu(Graphics g)
	{
	}

	private void InitEventDifficultList()
	{
	}

	public bool UpdateEventDifficultList()
	{
		return false;
	}

	public void DrawEventDifficultList(Graphics g)
	{
	}

	private void InitHeroResourceChange()
	{
	}

	public bool UpdateHeroResourceChange()
	{
		return false;
	}

	public void DrawHeroResourceChange(Graphics g)
	{
	}

	public void InitShopTapJoyAnnounce()
	{
	}

	public bool UpdateShopTapJoyAnnounce()
	{
		return false;
	}

	public void DrawShopTapJoyAnnounce(Graphics g)
	{
	}

	public static SubForm MakeWebView(string url)
	{
		return null;
	}

	private void InitWebView()
	{
	}

	private bool UpdateWebView()
	{
		return false;
	}

	private void DrawWebView(Graphics g)
	{
	}

	private void InitEventHelpTargetList()
	{
	}

	public bool UpdateEventHelpTargetList()
	{
		return false;
	}

	public void DrawEventHelpTargetList(Graphics g)
	{
	}

	private void InitSupplyTicket()
	{
	}

	public bool UpdateSupplyTicket()
	{
		return false;
	}

	public void DrawSupplyTicket(Graphics g)
	{
	}

	public static SubForm MakeSpecialStatue(int getBuildId)
	{
		return null;
	}

	private void InitSpecialStatue()
	{
	}

	private bool UpdateSpecialStatue()
	{
		return false;
	}

	private void DrawSpecialStatue(Graphics g)
	{
	}

	private void InitFriendLandPriceScore()
	{
	}

	private bool UpdateFriendLandPriceScore()
	{
		return false;
	}

	private void DrawFriendLandPriceScore(Graphics g)
	{
	}

	private void GetFriendLandPriceScore()
	{
	}

	public static SubForm MakeFriendLandPriceRanking()
	{
		return null;
	}

	private void InitFriendLandPriceRanking()
	{
	}

	private bool UpdateFriendLandPriceRanking()
	{
		return false;
	}

	private void DrawFriendLandPriceRanking(Graphics g)
	{
	}

	public static SubForm MakeFriendLandPriceRankingList(Vector list)
	{
		return null;
	}

	private void InitFriendLandPriceRankingList()
	{
	}

	private bool UpdateFriendLandPriceRankingList()
	{
		return false;
	}

	private void DrawFriendLandPriceRankingList(Graphics g)
	{
	}

	public static SubForm MakeTownBattlePvP()
	{
		return null;
	}

	private void InitTownBattlePvP()
	{
	}

	private bool UpdateTownBattlePvP()
	{
		return false;
	}

	private void DrawTownBattlePvP(Graphics g)
	{
	}

	public static SubForm MakeTownBattlePvPList()
	{
		return null;
	}

	private void InitTownBattlePvPList()
	{
	}

	private bool UpdateTownBattlePvPList()
	{
		return false;
	}

	private void DrawTownBattlePvPList(Graphics g)
	{
	}

	public static SubForm MakeTownBattlePvPResult(int vectory, int rate, int restTime, int restHpPer)
	{
		return null;
	}

	private void InitTownBattlePvPResult()
	{
	}

	public bool UpdateTownBattlePvPResult()
	{
		return false;
	}

	public void DrawTownBattlePvPResult(Graphics g)
	{
	}

	public static SubForm MakeTownBattlePvPReward()
	{
		return null;
	}

	private void InitTownBattlePvPReward()
	{
	}

	private bool UpdateTownBattlePvPReward()
	{
		return false;
	}

	private void DrawTownBattlePvPReward(Graphics g)
	{
	}

	public static SubForm MakeTownBattlePvPHistory()
	{
		return null;
	}

	private void InitTownBattlePvPHistory()
	{
	}

	private bool UpdateTownBattlePvPHistory()
	{
		return false;
	}

	private void DrawTownBattlePvPHistory(Graphics g)
	{
	}

	public static SubForm MakeTownBattleRankingList()
	{
		return null;
	}

	private void InitTownBattleRankingList()
	{
	}

	private bool UpdateTownBattleRankingList()
	{
		return false;
	}

	private void DrawTownBattleRankingList(Graphics g)
	{
	}

	public static SubForm MakeTownBattleLogPoint(int point, int win, int lose)
	{
		return null;
	}

	private void InitTownBattleLogPoint()
	{
	}

	public bool UpdateTownBattleLogPoint()
	{
		return false;
	}

	public void DrawTownBattleLogPoint(Graphics g)
	{
	}

	public static SubForm MakeSimpleTalk(string message, Seb charaSeb = null, Image charaImg = null, string charaName = null)
	{
		return null;
	}

	public static SubForm MakeSimpleTalk(string[] message, Seb charaSeb = null, Image charaImg = null, string charaName = null)
	{
		return null;
	}

	private void InitSimpleTalk()
	{
	}

	public bool UpdateSimpleTalk()
	{
		return false;
	}

	public void DrawSimpleTalk(Graphics g)
	{
	}

	public void DrawLandPrime(Graphics g, int rank, int x, int y)
	{
	}

	public static string GetPrimeName(int rank)
	{
		return null;
	}

	public void DrawFireWorks(Graphics g, int frame, int x, int y)
	{
	}

	public void DrawEffectSeb(Graphics g, int frame, int x, int y, int seb, int res = 4)
	{
	}

	public bool UpdateFinishProduction()
	{
		return false;
	}

	public static bool DummyDialog(string str = "")
	{
		return false;
	}

	public static SubForm MakeDebugTest(int type)
	{
		return null;
	}

	private void InitDebugTest()
	{
	}

	public bool UpdateDebugTest()
	{
		return false;
	}

	public void DrawDebugTest(Graphics g)
	{
	}

	public bool IsMenu()
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override void OnOrientationChange()
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	protected new bool Pop()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public void InitConfetti(int startY = -99999, int endY = -99999)
	{
	}

	public void UpdateConfetti()
	{
	}

	public void DrawConfetti(Graphics g)
	{
	}

	public void InitFireWorksList(Rect rect, int rate)
	{
	}

	public void UpdateFireWorksList()
	{
	}

	public void DrawFireWorksList(Graphics g)
	{
	}

	private string ConvRank(int rank)
	{
		return null;
	}

	private bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private void GetLayoutMethod(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	private void BackTo(int subformType)
	{
	}

	public void ThreadStart(int type)
	{
	}

	public void Run()
	{
	}

	public override bool CheckDraw()
	{
		return false;
	}

	private void DialogTextRender(Graphics g, int x, int y)
	{
	}

	private void DialogSideCharasRender(Graphics g, int x, int y)
	{
	}

	private void DialogSpeedUpRender(Graphics g, int x, int y)
	{
	}

	private void DialogTownBattleRetryRender(Graphics g, int x, int y)
	{
	}

	private void DialogButtonsRender(Graphics g, int x, int y)
	{
	}

	private void DialogIndustryDiscoverRender(Graphics g, int x, int y)
	{
	}

	private void DialogConstructionEndRender(Graphics g, int x, int y)
	{
	}

	private void DialogDaiaRecover(Graphics g, int x, int y)
	{
	}

	private void DialogConstructionMaxRender(Graphics g, int x, int y)
	{
	}

	private void DialogDailyBuyMaxRender(Graphics g, int x, int y)
	{
	}

	private void DialogFriendRankingError(Graphics g, int x, int y)
	{
	}

	private void InitEventNormal()
	{
	}

	private bool UpdateEventNormal()
	{
		return false;
	}

	private void DrawEventText(Graphics g, int x, int y)
	{
	}

	private void DrawEventHappy(Graphics g, int x, int y)
	{
	}

	private void DrawEventSad(Graphics g, int x, int y)
	{
	}

	private void InitEventNewCustomer()
	{
	}

	private void DrawEventNewCustomer(Graphics g, int x, int y)
	{
	}

	private void InitEventNewBuilding()
	{
	}

	private bool UpdateEventNewBuilding()
	{
		return false;
	}

	private void DrawEventNewBuilding(Graphics g, int x, int y)
	{
	}

	private void DrawEventNewBuildingText(Graphics g, int x, int y)
	{
	}

	private void InitEventUseItem()
	{
	}

	private bool UpdateEventUseItem()
	{
		return false;
	}

	private void DrawEventUseItemText(Graphics g, int x, int y)
	{
	}

	private void DrawEventUseItem(Graphics g, int x, int y)
	{
	}

	private void InitEventLotItem()
	{
	}

	private void DrawEventLotItem(Graphics g, int x, int y)
	{
	}

	private bool UpdateEventDream()
	{
		return false;
	}

	private void DrawEventDream(Graphics g, int x, int y)
	{
	}

	private void InitEventCharaParameterUp()
	{
	}

	private void DrawEventCharaParameterUp(Graphics g, int x, int y)
	{
	}

	private void DrawEventCharaParameterUpText(Graphics g, int x, int y)
	{
	}

	private void DrawConfigListRender(Graphics g, int i, int x, int y)
	{
	}

	private void DrawBuildTabs(Graphics g, int dx, int dy)
	{
	}

	private void DrawBuildListBoxRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawBuildBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawItemExpainBox(Graphics g, int x, int y, ItemData item)
	{
	}

	private void DrawCoinOnStand(Graphics g, int x, int y)
	{
	}

	private void DrawMenuListBox(Graphics g, int index, int x, int y)
	{
	}

	private void DrawListResident(Graphics g, int index, int x, int y)
	{
	}

	private bool EnableRemovalArea(Entity ent)
	{
		return false;
	}

	private void DrawListNetResidentSelect(Graphics g, int index, int x, int y)
	{
	}

	private void DrawItemContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawItemBox(Graphics g, int x, int y, int index, int itemId, bool eneble = true, bool itemCreateMode = false)
	{
	}

	private void DrawCreateItemContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawJobListContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawShopContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawIndustryStack(Graphics g, int x, int y, long[][] stackData = null)
	{
	}

	private void _DrawShopContents2(Graphics g, ShopData data, int index, int order, int x, int y, bool enable, int scale = 100)
	{
	}

	private void DrawIndustrySlotList(Graphics g, ShopData shop)
	{
	}

	private void DrawListTrophy(Graphics g, int index, int x, int y)
	{
	}

	private void DrawHouseIncomeList(Graphics g, int index, int x, int y)
	{
	}

	private void DrawListNetTown(Graphics g, int index, int x, int y)
	{
	}

	private void DrawListNetTownFriend(Graphics g, int index, int x, int y)
	{
	}

	private void DrawMissionListRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTreasureContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawNetResultRewardRender(Graphics g, int index, int x, int y)
	{
	}

	private void DrawNetMember(Graphics g, int index, int x, int y)
	{
	}

	private void DrawNetMemberPoint(Graphics g, int index, int x, int y)
	{
	}

	private void DrawListWeekRanking(Graphics g, int index, int x, int y)
	{
	}

	private void DrawNewsListContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawIndustryInfoListContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTownInfoContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawCoinHistory(Graphics g, int index, int x, int y)
	{
	}

	private void DrawBulltinBoardContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTownProjectContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawEventCommentContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawTrialFriendList(Graphics g, int index, int x, int y)
	{
	}

	private void DrawWeekScoreList(Graphics g, int index, int x, int y)
	{
	}

	private void DrawEventScoreList(Graphics g, int index, int x, int y)
	{
	}

	private void DrawFrinedListContens(Graphics g, int index, int x, int y, string name, int rank, int learderId, int goldPass, int degree, bool self, bool friend)
	{
	}

	private void DrawEventDifficultContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawEventHelpTargetContents(Graphics g, int index, int x, int y)
	{
	}

	private void DrawFriendLandPriceScoreList(Graphics g, int index, int x, int y)
	{
	}

	private void DrawLandPriceList(Graphics g, int index, int x, int y)
	{
	}

	private void DrawPvpTownBattleList(Graphics g, int index, int x, int y)
	{
	}

	private void DrawPvpTownBattleHistoryList(Graphics g, int index, int x, int y)
	{
	}

	private void DrawPvpTownBattleRankingList(Graphics g, int index, int x, int y)
	{
	}

	private void DrawSideCharas(Graphics g, int x, int y, int padding, int sebId, int frame, int imgId)
	{
	}

	private void DrawSideCharas(Graphics g, int x, int y, int padding, int sebId, int frame, int imgId1, int imgId2)
	{
	}

	public static void DrawButtonBase(Graphics g, int x, int y, int w)
	{
	}

	public static void DrawButton(Graphics g, string str, int x, int y, int w, int touchId = 0, int touchValue = 0, TouchOption touchOption = null)
	{
	}

	private void DrawButton2(Graphics g, string str, int x, int y, int seb, int color, int touchId = 0, int touchValue = 0, TouchOption touchOption = null)
	{
	}

	private void DrawButton3(Graphics g, string str, int x, int y, int seb, int color, int touchId = 0, int touchValue = 0, TouchOption touchOption = null, int textOffset = 0, int fontsize = 0)
	{
	}

	private void DrawButton4(Graphics g, string str, int x, int y, int res, int seb, int frame, int color, int touchId = 0, int touchValue = 0, TouchOption touchOption = null)
	{
	}

	private void DrawButton5(Graphics g, string str, int x, int y, int res, int seb, int frame, int color, int color2, int touchId = 0, int touchValue = 0, TouchOption touchOption = null)
	{
	}

	private void _DrawButton(Graphics g, string str, int x, int y, int res, int seb, int color, int touchId = 0, int touchValue = 0, TouchOption touchOption = null, int frame = 0, int textOffset = 0, int fontsize = 0)
	{
	}

	private void DrawCoinButton(Graphics g, string str, int coinNum, int x, int y, int touchId = 0, int touchValue = 0)
	{
	}

	private void DrawCancelButton(Graphics g, int x, int y, int key = 22)
	{
	}

	public static void DrawScaledChipModel(Graphics g, MapChipData model, int x, int y, int scale, int dir = 0)
	{
	}

	private void DrawScrollList(Graphics g, int x, int y, bool all = false)
	{
	}

	private void DrawArrowLR(Graphics g, int y, int w, int h, int touchAnchor, int leftKey = 16, int rightKey = 18, int touchFlag = 0, bool expandMargin = true)
	{
	}

	private void DrawString(Graphics g, string str, int x, int y, int anchor = 0)
	{
	}

	private void DrawString(Graphics g, string str, int x, int y, int anchor, int color)
	{
	}

	private void DrawString(Graphics g, string str, int x, int y, int w, int h, int anchor)
	{
	}

	private void DrawString(Graphics g, string str, int x, int y, int w, int h, int anchor, int color)
	{
	}

	private void FillBox(Graphics g, int x, int y, int w, int h, params int[] colors)
	{
	}

	private bool DrawWindow(Graphics g, string title, int flag = 0, int fullSebType = 0)
	{
		return false;
	}

	private bool IsDrawWindowEnd()
	{
		return false;
	}

	public void DrawWidthFitMapchipImage(Graphics g, int x, int y, int mapchipId, int widthSize, int anchor = 64, bool flip = false, int dir = 0)
	{
	}

	public static int[] DrawWndBox(Graphics g, int type)
	{
		return null;
	}

	public static void _DrawWndBox(Graphics g, int x, int y, int w, int h)
	{
	}

	private void DrawSeb(Graphics g, int x, int y, int res, int seb)
	{
	}

	private void DrawSaleBox(Graphics g, int x, int y)
	{
	}

	private void DrawSaleBox(Graphics g, string str, int x, int y)
	{
	}

	private int GetPriceSeb(long price, int currency)
	{
		return 0;
	}

	private void DrawCursorRect(Graphics g, int x, int y, int w, int h)
	{
	}

	private void DrawCurrencyIcon(Graphics g, int currency, int x, int y, int anchor = 0)
	{
	}

	private void DrawAssistFukidashi(Graphics g, string text, int x, int y, int w, int h, int anchor, int assistOfy = 0)
	{
	}

	private void DrawTextButton(Graphics g, string text, int x, int y, int key)
	{
	}

	public static int[] FillCaption(Graphics g, int x, int y, int w, int h, int color)
	{
		return null;
	}

	public static void FillGradientRect(Graphics g, int x, int y, int w, int h, int color1, int color2, int easing = 0)
	{
	}

	public static int[] FillCaption4(Graphics g, int x, int y, int w, int h, int color1, int color2, int color3, int color4)
	{
		return null;
	}

	private int GetMaxListHeight()
	{
		return 0;
	}
}
