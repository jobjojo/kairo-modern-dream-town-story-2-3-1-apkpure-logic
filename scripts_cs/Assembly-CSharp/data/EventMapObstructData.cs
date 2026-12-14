using java.io;

namespace data;

public class EventMapObstructData : BaseData
{
	public const int TYPE_BOSS = 0;

	public const int TYPE_MOVE_FIXED = 1;

	public const int TYPE_MOVE_STROLL = 2;

	public const int TYPE_MOVE_CHANGE = 3;

	public const int TYPE_MOVE_BEAST_PATROL = 4;

	private static int uniqueId_;

	public int playTown { get; private set; }

	public string name { get; private set; }

	public string res { get; private set; }

	public int objImg { get; private set; }

	public int objSeb { get; private set; }

	public int bgSeb { get; private set; }

	public int type { get; private set; }

	public int happenBuild { get; private set; }

	public int happenCond { get; private set; }

	public int happenCondMax { get; private set; }

	public int happenInterval { get; private set; }

	public int happenIntervalMax { get; private set; }

	public int[][] clearReward { get; private set; }

	public int power1 { get; private set; }

	public int power2 { get; private set; }

	public int power3 { get; private set; }

	public int powerUpRate1 { get; private set; }

	public int powerUpRate2 { get; private set; }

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
