using java.io;

namespace data;

public class PvPTownBattleData : BaseData
{
	private static int uniqueId_;

	public int levelUpBorder { get; private set; }

	public int plusPointBase { get; private set; }

	public int minusPointBase { get; private set; }

	public int[][] bonusItem { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public static bool IsMax(int rank)
	{
		return false;
	}

	public static PvPTownBattleData GetData(int rank)
	{
		return null;
	}

	public static int GetRate(int rank, int point)
	{
		return 0;
	}

	public static int GetRest(int rank, int point)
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
