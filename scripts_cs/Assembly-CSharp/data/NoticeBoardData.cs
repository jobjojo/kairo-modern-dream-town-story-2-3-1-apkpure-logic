using java.io;

namespace data;

public class NoticeBoardData : BaseData
{
	private static int uniqueId_;

	public const int TYPE_NORMAL = 0;

	public const int TYPE_LINE_UP = 1;

	public const int FLAG_IOS_UNSUPPORTED = 1;

	private long rewardDate_;

	public int type { get; private set; }

	public int order { get; private set; }

	public int[][] condScript { get; private set; }

	public int openEvent { get; private set; }

	public string title { get; private set; }

	public string text { get; private set; }

	public string res { get; private set; }

	public int img { get; private set; }

	public string tarnsUrl { get; private set; }

	public int reward { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public bool IsReceiveRewardToDay()
	{
		return false;
	}

	public void Receive()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
