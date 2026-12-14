using form;
using kairo.unity.ui;
using main;
using system.billing.ui;

namespace system.billing;

public class MyBilling : BillingManager
{
	internal static IApplication app_;

	internal static FormManager fm_;

	internal static AppData apdat_;

	public const int SUBSCRIPTION_GOLD_PASS = 1;

	public const int TICKET_MAX = 9999;

	public const string TICKET_PRODUCT = "dia";

	public const string GOLD_PASS_PRODUCT = "goldpass";

	public const int SHOP_OWNER = 146;

	public const string EVENT_REWARD_INIT1 = "EventRewardInit1";

	public const string EVENT_REWARD_INIT2 = "EventRewardInit2";

	public const string EVENT_REWARD_INIT3 = "EventRewardInit3";

	public const string EVENT_REWARD_INIT_ALL = "EventRewardInitAll";

	public const string BAN_FLAG_RELEASE = "BanRelease";

	public const string YEAR_PRODUCT_TAG = "YearAdd";

	public const string PLAYTIME_PRODUCT_TAG = "PlayTimeAdd";

	public const string TOWN_BATTLE_REFLASH = "TownBattleReflash";

	public const string DEGREE_POINT = "DegreePoint";

	public const string MOVE_IN_RESERVE = "MoveInReserve";

	public const string ITEM_PRODUCT_TAG = "item";

	public const string MAPCHIP_PRODUCT_TAG = "chip";

	private object CheckPlayingGameLock_;

	private object CheckGameOnlyItemEnabledLock_;

	private string[][] GetBillingTable()
	{
		return null;
	}

	private MyBilling()
	{
	}

	public new static MyBilling GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public override void Load(byte[] data)
	{
	}

	public override bool ExecuteApplyTask(ApplyTask task)
	{
		return false;
	}

	public override void Provisioning(ApplyTask task)
	{
	}

	public static int GetTaskObjectId(ApplyTask task, string productTag)
	{
		return 0;
	}

	public override void Cancel(ApplyTask task)
	{
	}

	public override bool CheckPlayingGame()
	{
		return false;
	}

	public bool CheckGameOnlyItemEnabled()
	{
		return false;
	}

	private bool CheckTopFormEnabled(bool allowNetMode, params int[] invalidFormIds)
	{
		return false;
	}
}
