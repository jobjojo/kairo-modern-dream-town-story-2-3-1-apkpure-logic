using java.io;

namespace data;

public class TownRankData : BaseData
{
	private static int uniqueId_;

	public const int STATE_CLEAR = 2;

	public int level { get; private set; }

	public int needExp { get; private set; }

	public int needTrophy { get; private set; }

	public int addMaxMovein { get; private set; }

	public int addMaxMoney { get; private set; }

	public int addMaxNetTicket { get; private set; }

	public int[] addParam { get; private set; }

	public int bonusPay { get; private set; }

	public string rankBonusText { get; private set; }

	public int challengeCostMoney { get; private set; }

	public int enemiesNum { get; private set; }

	public int enemyType { get; private set; }

	public int enemyMinRank { get; private set; }

	public int enemyMaxRank { get; private set; }

	public int enemyMinLevel { get; private set; }

	public int enemyMaxLevel { get; private set; }

	public int enemyMinYearlyProfit { get; private set; }

	public int enemyMaxYearlyProfit { get; private set; }

	public int enemyMinTotalVisitors { get; private set; }

	public int enemyMaxTotalVisitors { get; private set; }

	public int enemyMinExtraLandPrice { get; private set; }

	public int enemyMaxExtraLandPrice { get; private set; }

	public int enemyMinExtraBuyPrice { get; private set; }

	public int enemyMaxExtraBuyPrice { get; private set; }

	public int supportCostType { get; private set; }

	public int supportCostValue { get; private set; }

	public int retryCount { get; private set; }

	public string res { get; private set; }

	public int enemyImgId { get; private set; }

	public int addMaxMoveinBorder { get; private set; }

	public int addMaxMoneyBorder { get; private set; }

	public int addMaxNetTicketBorder { get; private set; }

	public int[] addParamBorder { get; private set; }

	public bool isClear => false;

	public override BaseData Load(string data)
	{
		return null;
	}

	public static TownRankData GetTownData(int townRank)
	{
		return null;
	}

	public void ChangeState(int state)
	{
	}

	public static int GetMaxTownRak()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
