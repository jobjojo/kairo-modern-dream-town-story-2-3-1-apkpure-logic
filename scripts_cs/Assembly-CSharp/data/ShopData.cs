using java.io;
using kairo.unity.attribute;

namespace data;

public class ShopData : BaseData
{
	private static int uniqueId_;

	public const int BUY_MAX = 100;

	public const int SALE_TYPE_DISCOUNT = 1;

	public const int SALE_TYPE_INCREASE = 2;

	public const int COST_TYPE_DIA = 0;

	public const int COST_TYPE_FOOD = 1;

	public const int COST_TYPE_SERVICE = 2;

	public const int COST_TYPE_RECREATION = 3;

	public const int COST_TYPE_CULTURE = 4;

	public const int COST_TYPE_MONEY = 5;

	public const int COST_TYPE_KAIRO_POINT = 6;

	public const int GROUP_REAL_MONEY = 0;

	public const int GROUP_DISCOVER = 1;

	public const int GROUP_BUY_FACILITY = 2;

	public const int GROUP_BUY_ITEM = 3;

	public const int GROUP_KAIRO_POINT = 4;

	public const int GROUP_OHTER = 5;

	public const int GROUP_BUY_KAIRO_POINT = 6;

	public const int GROUP_END_NUM = 7;

	public const int EFFECT_TYPE_INDUSTRY = 0;

	public const int EFFECT_TYPE_FACILITY = 1;

	public const int EFFECT_TYPE_BUY_ITEM = 2;

	public const int EFFECT_TYPE_BUY_DIA = 3;

	public const int EFFECT_TYPE_KAIRO_CLUB = 4;

	public const int EFFECT_TYPE_TAP_JOY = 5;

	public const int EFFECT_TYPE_REVIEW = 6;

	public const int EFFECT_TYPE_BONUS_DIA = 7;

	public const int EFFECT_TYPE_BUY_KAIRO_POINT = 8;

	public const int EFFECT_TYPE_BUY_NET_TICKET = 9;

	public const int FLAG_ONCE = 1;

	public const int FLAG_FIRST_OPEN = 2;

	public const int FLAG_ANNOUNCE = 4;

	public const int FLAG_ANDROID = 8;

	public const int FLAG_IOS = 16;

	public const int FLAG_NET_TWON_ENABLE = 32;

	private int buyCount_;

	[NotSerialized]
	private int dailyBuyCount_;

	[NotSerialized]
	private int dailyBuyCountMax_;

	[NotSerialized]
	private int lastBuyDay_;

	public string name { get; private set; }

	public int townRank { get; private set; }

	public int group { get; private set; }

	public int effectType { get; private set; }

	public int effectValue { get; private set; }

	public int effectItemId { get; private set; }

	public int condBuyShopItem { get; private set; }

	public string effectTag { get; private set; }

	public int dispRank { get; private set; }

	public int[][] weekTeam { get; private set; }

	public int[][] saleDay { get; private set; }

	public int saleEffect { get; private set; }

	public int salevalue { get; private set; }

	public int eventOpen { get; private set; }

	public int costType { get; private set; }

	public int costValue { get; private set; }

	public int costValueMax { get; private set; }

	public int costTime { get; private set; }

	public int additionalTimePerBuy { get; private set; }

	public int angelApperRate { get; private set; }

	public int miniAngelApperRate { get; private set; }

	public int devilApperRate { get; private set; }

	public int facility1 { get; private set; }

	public int facility2 { get; private set; }

	public int facility3 { get; private set; }

	public int facility4 { get; private set; }

	public int facility5 { get; private set; }

	public int secret { get; private set; }

	public string text { get; private set; }

	public int[] facilityList
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public bool IsFirstBuy_ => false;

	public int CostTimeSec => 0;

	public bool IsDailyMax => false;

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public int GetSaleCost()
	{
		return 0;
	}

	public int GetSaleValue()
	{
		return 0;
	}

	public int GetSubstituteAmount()
	{
		return 0;
	}

	public void BuyExe()
	{
	}

	public void ResetBoughtCount()
	{
	}

	public void CheckReset()
	{
	}

	public int GetDailyCount()
	{
		return 0;
	}

	public int GetDailyCountMax()
	{
		return 0;
	}

	public void AddDailyCountMax(int add = 1)
	{
	}

	private void ResetDailyBuyData()
	{
	}

	public string GetEffectTag()
	{
		return null;
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
