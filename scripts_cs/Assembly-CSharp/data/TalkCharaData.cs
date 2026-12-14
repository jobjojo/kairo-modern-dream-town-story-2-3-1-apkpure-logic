using java.io;

namespace data;

public class TalkCharaData : BaseData
{
	private static int uniqueId_;

	public string familyName { get; private set; }

	public string firstName { get; private set; }

	public string res { get; private set; }

	public int seb { get; private set; }

	public int imgNum { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public string GetDefaultName()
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
