using java.io;

namespace data;

public class MissionData : BaseData
{
	private static int uniqueId_;

	public const int TYPE_GET_TOWN = 0;

	public const int TYPE_HAVE_MONEY = 1;

	public const int TYPE_WORK_SALARY = 2;

	public const int TYPE_VEHICLE = 3;

	public const int TYPE_PET = 4;

	public const int TYPE_SALE_FACILITY = 5;

	public static readonly string[] REWARD_TEXTS;

	public static readonly string[] TERM_TEXTS;

	private bool complete_;

	private int clearBorder_;

	private int rewardAmount_;

	private int nowValue_;

	private bool open_;

	public string name { get; private set; }

	public int[][] challengeScr { get; private set; }

	public int condType { get; private set; }

	public int condTarget { get; private set; }

	public int condValueMin { get; private set; }

	public int condValueMax { get; private set; }

	public int rewardId { get; private set; }

	public int rewardValueMin { get; private set; }

	public int rewardValueMax { get; private set; }

	public bool IsOpen
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsComplete
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int clearBorder
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int rewardAmount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int nowValue
	{
		get
		{
			return 0;
		}
		set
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

	public void StartMission()
	{
	}

	public void CloseMission()
	{
	}

	public string GetMissionTitle()
	{
		return null;
	}

	public string GetMissionGoalText()
	{
		return null;
	}

	public void AddNowValue(long add)
	{
	}

	public void SetNowValue(long val)
	{
	}

	public void Complete()
	{
	}

	private int LotClearValue()
	{
		return 0;
	}

	private int LotRewardAmount()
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
