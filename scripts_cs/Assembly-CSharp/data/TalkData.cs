using java.io;

namespace data;

public class TalkData : BaseData
{
	private static int uniqueId_;

	public const int CHARA_TYPE_TOWN = 0;

	public const int CHARA_TYPE_TALK_EVENT = 1;

	private const string TALK_TAG_TOWN = "<town>";

	private static readonly string[] tagList;

	public int charaIndex_ { get; private set; }

	public int charaType_ { get; private set; }

	public string[] text { get; private set; }

	public string[] texts
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string talks
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public override BaseData Load(string data)
	{
		return null;
	}

	public static string ReplaceSpecialTag(string text)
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
