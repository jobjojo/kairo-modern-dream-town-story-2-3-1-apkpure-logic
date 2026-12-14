using java.io;

namespace data;

public class GroupAreaData : BaseData
{
	private static int uniqueId_;

	public const int FLAG_FIRST_OPEN = 1;

	public const int FLAG_FIRST_FIND = 2;

	public const int TYPE_COND_NONE = 0;

	public const int TYPE_COND_RANK = 1;

	public const int CHALLENGE_TYPE_TERM_MONEY = 0;

	public const int CHALLENGE_TYPE_TERM_FOOD_PT = 1;

	public const int CHALLENGE_TYPE_TERM_SERVICE_PT = 2;

	public const int CHALLENGE_TYPE_TERM_RECREATION_PT = 3;

	public const int CHALLENGE_TYPE_TERM_CULTURE_PT = 4;

	public const int CHALLENGE_TYPE_TERM_NET_TICKET = 5;

	public const int RETRY_COUNT_MAX = 5;

	public int chLimitYear_;

	public int chLimitMonth_;

	public int chLimitHour_;

	public int chGetPoint_;

	public int retryCount_;

	public int openState_;

	public const int OPEN_STATE_CLOSE = 1;

	public const int OPEN_STATE_CHALLENGE = 2;

	public const int OPEN_STATE_GET_AREA = 3;

	private static int[] groupIdToIdList;

	public int mapID { get; private set; }

	public int groupId { get; private set; }

	public string name { get; private set; }

	public int condType { get; private set; }

	public int condVal { get; private set; }

	public int[][] termScript { get; private set; }

	public int condItemId { get; private set; }

	public int condItemVal { get; private set; }

	public int bonusItemId { get; private set; }

	public int bonusItemVal { get; private set; }

	public int bigDestructCost { get; private set; }

	public int bigDestructSuccess { get; private set; }

	public int destructCost { get; private set; }

	public int destructSuccess { get; private set; }

	public int[] openArea { get; private set; }

	public int challengeLimit { get; private set; }

	public int challengeTermType { get; private set; }

	public int challengeTermValue { get; private set; }

	public bool isOpen
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool isComplate
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool isChallenge
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void OpenUpdate()
	{
	}

	public void CloseUpdate()
	{
	}

	public static GroupAreaData GetDataForGroupId(int gid)
	{
		return null;
	}

	public static int GetGroupNumber(int xi, int yi)
	{
		return 0;
	}

	public int GetSubstituteAmount()
	{
		return 0;
	}

	public void AddChallengePoint(int add)
	{
	}

	public int RestChallengePoint()
	{
		return 0;
	}

	public int GetChallengeTermItemId()
	{
		return 0;
	}

	public static int GetChallengeTermType(int itemId)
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
