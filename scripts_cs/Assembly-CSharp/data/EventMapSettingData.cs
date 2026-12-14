using java.io;
using kairo.unity.attribute;

namespace data;

public class EventMapSettingData : BaseData
{
	public const int PLAY_TOWN_NORMAL = 0;

	public const int PLAY_TOWN_EDO = 1;

	public const int PLAY_TOWN_OFFICE = 2;

	public const int PLAY_TOWN_SCHOOL = 3;

	public const int PLAY_TOWN_FANTASY = 4;

	public const int PLAY_TOWN_PRIMITIVE = 5;

	public const int FLAG_ENABLE_NORMAL = 1;

	public const int FLAG_ENABLE_PLANT = 2;

	public const int FLAG_ENABLE_ROAD = 4;

	public const int FLAG_ENABLE_STONE = 8;

	public const int FLAG_ENABLE_ROAD_WAY = 16;

	public const int FLAG_ENABLE_BIRD = 32;

	public const int FLAG_ENABLE_CLOUD = 64;

	public const int FLAG_ENABLE_VEHICLE = 128;

	public const int ADD_BUILDING_TYPE_TICKET = 0;

	public const int ADD_BUILDING_TYPE_KAIRO_PT = 1;

	[NotSerialized]
	private string[][] wordList_;

	private static int uniqueId_;

	public string res { get; private set; }

	public int[] useAmount { get; private set; }

	public int addBuildingType { get; private set; }

	public int addBuildTicket { get; private set; }

	public string wordCovert { get; private set; }

	public int happenRate { get; private set; }

	public int plantRate { get; private set; }

	public int maskMap { get; private set; }

	public int destructBaseChip { get; private set; }

	public string[][] GetConvertWordList()
	{
		return null;
	}

	public int GetAddBuildingItemID()
	{
		return 0;
	}

	public int GetUseAmount(int difficult = -1)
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
