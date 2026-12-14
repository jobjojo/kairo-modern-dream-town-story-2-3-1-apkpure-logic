using java.io;

namespace data;

public class LoginBonusData : BaseData
{
	private static int uniqueId_;

	private bool done_;

	public int appearDay { get; private set; }

	public int waitTime { get; private set; }

	public int[][] rewardScr { get; private set; }

	public string beforeComment { get; private set; }

	public string afterComment { get; private set; }

	public bool IsDone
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

	public void Done()
	{
	}

	public long GetTargetTime(long startDate)
	{
		return 0L;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
