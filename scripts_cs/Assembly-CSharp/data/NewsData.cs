using java.io;

namespace data;

public class NewsData : BaseData
{
	private static int uniqueId_;

	public int findDateYear;

	public int findDateMonth;

	public int type { get; private set; }

	public string subject { get; private set; }

	public string text { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public override void Find(bool isNew = true)
	{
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
