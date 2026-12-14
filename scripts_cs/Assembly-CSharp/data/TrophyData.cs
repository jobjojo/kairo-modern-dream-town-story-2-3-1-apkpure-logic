using java.io;

namespace data;

public class TrophyData : BaseData
{
	private static int uniqueId_;

	private bool complate_;

	private bool receivable_;

	public const int FLAG_FIRST_OPEN = 1;

	public const int RANKING_OUT_AREA = 99999;

	public const int RANKING_START_NUM = 10000;

	public string subject { get; private set; }

	public int[][] findCond { get; private set; }

	public int[][] clearCond { get; private set; }

	public int[][] clearReward { get; private set; }

	public int icon { get; private set; }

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

	public bool IsReceivable
	{
		get
		{
			return false;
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

	public void ChangeReceivable()
	{
	}

	public string GetTrophyTitle()
	{
		return null;
	}

	public void ChangeComplete()
	{
	}

	public static void CheckFindTrophy()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
