using java.io;

namespace data;

public class LandPriceRankingData : BaseData
{
	private static int uniqueId_;

	public int rank { get; private set; }

	public int border { get; private set; }

	public int rewardId { get; private set; }

	public int rewardValue { get; private set; }

	public int friendRewardId { get; private set; }

	public int friendRewardValue { get; private set; }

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
