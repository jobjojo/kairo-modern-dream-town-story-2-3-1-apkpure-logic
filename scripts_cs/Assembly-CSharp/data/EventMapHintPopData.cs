using java.io;

namespace data;

public class EventMapHintPopData : BaseData
{
	public const int FLAG_NET_TOWN_NORMAL = 1;

	public const int FLAG_NET_TOWN_EDO = 2;

	public const int FLAG_NET_TOWN_OFFICE = 4;

	public const int FLAG_NET_TOWN_SCHOOL = 8;

	public const int FLAG_NET_TOWN_FANTASY = 16;

	public const int FLAG_NET_TOWN_PRIMITIVE = 32;

	private static int uniqueId_;

	public string text { get; private set; }

	public int rate { get; private set; }

	public static int GetRandomHintId(int setting)
	{
		return 0;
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
