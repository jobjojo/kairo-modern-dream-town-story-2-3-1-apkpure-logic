using java.io;
using kairo.unity.attribute;
using system;

namespace data;

public class ContestData : BaseData
{
	public const int FLAG_PVP = 1;

	public const int FLAG_ONECE = 2;

	public const int FLAG_ENABLE_MASTER = 4;

	public const int CONTEST_PARAM_IQ = 0;

	public const int CONTEST_PARAM_LEAN = 1;

	public const int CONTEST_PARAM_CHARM = 2;

	public const int CONTEST_PARAM_TALENT = 3;

	private int clearCount_;

	private int challengeCount_;

	[NotSerialized]
	private int[] cahcheMonth;

	[NotSerialized]
	private string cahcheContestName;

	private static int uniqueId_;

	public bool IsClearContest
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public int[] condMonth_
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public string title { get; private set; }

	public int paramType { get; private set; }

	public int condContest { get; private set; }

	public int condTownRank { get; private set; }

	public string condMonth { get; private set; }

	public int condParamValue { get; private set; }

	public int cost { get; private set; }

	public int[][] bonusItem { get; private set; }

	public int[][] bonusItem2 { get; private set; }

	public string npcName { get; private set; }

	public string res { get; private set; }

	public int npcImg { get; private set; }

	public int npcPower { get; private set; }

	public string npcName2 { get; private set; }

	public int npcImg2 { get; private set; }

	public int npcPower2 { get; private set; }

	public override void NewGame()
	{
	}

	public string GetParamName()
	{
		return null;
	}

	public static int GetContestParameter(int id, GameNetwork.activeChara_t chara)
	{
		return 0;
	}

	public string GetContestName()
	{
		return null;
	}

	public string GetRaivalName1()
	{
		return null;
	}

	public string GetRaivalName2()
	{
		return null;
	}

	public void ClearContest()
	{
	}

	public int GetClearCount()
	{
		return 0;
	}

	public void AddChallengeCount()
	{
	}

	public int GetChallengeCount()
	{
		return 0;
	}

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
