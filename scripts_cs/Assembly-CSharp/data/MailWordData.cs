using java.io;

namespace data;

public class MailWordData : BaseData
{
	private static int uniqueId_;

	public const int COMMENT_TYPE_FIXED = 0;

	public const int COMMENT_TYPE_GAME = 1;

	public const int COMMENT_ID_HELP = 100;

	public const int COMMENT_ID_FEVER = 101;

	public const int COMMENT_ID_RESCUE_END = 102;

	public string subject { get; private set; }

	public int type { get; private set; }

	public int rankCond { get; private set; }

	public string word { get; private set; }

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
