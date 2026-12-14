using java.io;

namespace data;

public class JobBingoData : BaseData
{
	private static int uniqueId_;

	public const int REAWRD_TYPE_BUILDING = 0;

	public const int REAWRD_TYPE_CHARA = 1;

	public int page { get; private set; }

	public int compRewardType { get; private set; }

	public int completeReward { get; private set; }

	public int[] lineBonus { get; private set; }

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
