using java.io;

namespace data;

public class TownEventData : BaseData
{
	private static int uniqueId_;

	public const int TOWN_EV_EFF_MOVE_AREA_UP = 0;

	public const int TOWN_EV_EFF_MONEY_UP = 1;

	public const int TOWN_EV_EFF_PARK_UP = 2;

	public const int TOWN_EV_EFF_STATUDY_GET_UP = 3;

	public const int TOWN_EV_EFF_STATUS_UP = 4;

	public const int TOWN_EV_EFF_OFFICE_UP = 5;

	public const int TOWN_EV_EFF_SHOP_MORE = 6;

	public const int TOWN_EV_EFF_MOVE_SPD_UP = 7;

	public const int TOWN_EV_EFF_FACE_CHANGE = 8;

	public const int TOWN_EV_EFF_SCHOOL_UP = 9;

	public const int TOWN_EV_EFF_TOURISM = 10;

	public const int TOWN_EV_EFF_STATUS_GET_UP = 11;

	public const int TOWN_EV_EFF_END = 12;

	public const int FLAG_FIRST_OPEN = 1;

	public int exeNum_;

	private const int EXE_CALC_MAX = 1000;

	public string name { get; private set; }

	public int effectType1 { get; private set; }

	public int effectValue1 { get; private set; }

	public int effectValue1RandMax { get; private set; }

	public int effectType2 { get; private set; }

	public int effectValue2 { get; private set; }

	public int effectValue2RandMax { get; private set; }

	public int effectType3 { get; private set; }

	public int effectValue3 { get; private set; }

	public int effectValue3RandMax { get; private set; }

	public int icon { get; private set; }

	public int period { get; private set; }

	public int costMoney { get; private set; }

	public int costMoneyMax { get; private set; }

	public int[] costPoint { get; private set; }

	public int[] costPointMax { get; private set; }

	public string text { get; private set; }

	public string explain { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetCostMoney()
	{
		return 0;
	}

	public int[] GetCostPoint()
	{
		return null;
	}

	public static int CalcSubstituteAmount(int dataId)
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
