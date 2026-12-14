using java.io;

namespace data;

public class EventMapData : BaseData
{
	private static int uniqueId_;

	public int eventSetting
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public bool isBattleEvent
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public int[][] holdingDate { get; private set; }

	public int holdingDays { get; private set; }

	public int type { get; private set; }

	public int playTown { get; private set; }

	public string title { get; private set; }

	public string mapData { get; private set; }

	public int[][][] completeCond { get; private set; }

	public int[][][] completeCondLv2 { get; private set; }

	public int[][][] completeCondLv3 { get; private set; }

	public int[][][] bonusItem { get; private set; }

	public int[][][] bonusItemLv2 { get; private set; }

	public int[][][] bonusItemLv3 { get; private set; }

	public bool EnableChip(MapChipData chip)
	{
		return false;
	}

	public int[][][] GetCompleteCond(int difficult = -1)
	{
		return null;
	}

	public int[][][] GetBonusItem(int difficult = -1)
	{
		return null;
	}

	public EventMapSettingData GetEventSetting()
	{
		return null;
	}

	public static string ConvEvantMapWord(string str)
	{
		return null;
	}

	public int GetResourceId()
	{
		return 0;
	}

	private bool IsBattleEvent()
	{
		return false;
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
