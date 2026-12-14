using java.io;

namespace data;

public class DefaultNameData : BaseData
{
	private static int uniqueId_;

	public string name { get; private set; }

	public static string GetRandomDefaultName()
	{
		return null;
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
