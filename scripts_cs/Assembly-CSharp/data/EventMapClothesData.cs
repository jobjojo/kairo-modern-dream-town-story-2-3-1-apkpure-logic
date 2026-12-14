using java.io;

namespace data;

public class EventMapClothesData : BaseData
{
	private static int uniqueId_;

	public int playTown { get; private set; }

	public int type { get; private set; }

	public string res { get; private set; }

	public int img { get; private set; }

	public int gender { get; private set; }

	public int age { get; private set; }

	public int charaRank { get; private set; }

	public static int GetChangeClothes(int evDataId, CharaData chara)
	{
		return 0;
	}

	public static int GetChangeClothes(int evDataId, int charaid)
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
