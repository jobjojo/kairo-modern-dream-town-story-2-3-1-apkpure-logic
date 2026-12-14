using java.io;

namespace data;

public class CharaRankData : BaseData
{
	private static int uniqueId_;

	public int rank { get; private set; }

	public int[] parameter { get; private set; }

	public static CharaRankData GetCharaRankData(int charaRank)
	{
		return null;
	}

	public static int[] GetRankLimitData(int charaRank)
	{
		return null;
	}

	public static int GetMaxRank()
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
