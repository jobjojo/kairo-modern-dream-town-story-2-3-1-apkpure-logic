using java.io;

namespace data;

public class DegreeData : BaseData
{
	private static int cacheRank;

	private static int cachePoint;

	private static int uniqueId_;

	public static int MaxRank => 0;

	public string title { get; private set; }

	public string sub { get; private set; }

	public int nextExp { get; private set; }

	public int[][] clearCond { get; private set; }

	public int[][] clearReward { get; private set; }

	public static int GetRank(int nowPoint)
	{
		return 0;
	}

	public string GetName()
	{
		return null;
	}

	public static int GetRestExp(int nowPoint)
	{
		return 0;
	}

	public static int GetRankingRewardPoint(int rankig)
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
