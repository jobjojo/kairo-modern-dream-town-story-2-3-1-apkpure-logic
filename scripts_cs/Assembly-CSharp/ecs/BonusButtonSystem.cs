using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class BonusButtonSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	public const int EX_BONUS_KAIRO = 0;

	public const int EX_BONUS_TAPJOY = 1;

	public const int EX_BONUS_TOWNS_ISLAND = 2;

	public const int EX_BONUS_MOVIE = 3;

	public const int EX_BONUS_BEGNNER = 4;

	public const int EX_BONUS_MONTH = 5;

	public const int EX_BONUS_TRIAL = 6;

	public const int EX_BONUS_CHAT = 7;

	public const int EX_BONUS_FIVE = 8;

	public const int EX_BONUS_END = 9;

	public long[] lastClickDate;

	[NotSerialized]
	private int loopCounter_;

	[NotSerialized]
	private int[] exContentsList_;

	private static bool purchasedBeginnerCampaign_;

	private static bool purchasedFirstMonthCampaign_;

	private static bool purchasedFiveDayCampaign_;

	public void Init(World world)
	{
	}

	public void InitArray()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public void LotExContents()
	{
	}

	public static int GetRestBeginnerCampaignTime()
	{
		return 0;
	}

	public static bool PurchasedBeginnerCampaign()
	{
		return false;
	}

	public static int GetRestFirstMonthCampaignTime()
	{
		return 0;
	}

	public static bool PurchasedFirstMonthCampaign()
	{
		return false;
	}

	public static int GetRestFiveDayCampaignTime()
	{
		return 0;
	}

	public static bool PurchasedFiveDayCampaign()
	{
		return false;
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public void SetLastClickDate(int value, long time = -1L)
	{
	}

	public int GetDefineNum(int value)
	{
		return 0;
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
