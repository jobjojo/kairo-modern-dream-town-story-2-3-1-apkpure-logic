using java.io;

namespace data;

public class FukidashiData : BaseData
{
	public const long FLAG_GET_LOST = 1L;

	public const long FLAG_LACK_MONEY = 2L;

	public const long FLAG_NO_TRAFFIC = 4L;

	public const long FLAG_RANGE_OUT = 8L;

	public const long FLAG_QUEUE = 16L;

	public const long FLAG_FIRST_APPEAR = 32L;

	public const long FLAG_GO_OUT = 64L;

	public const long FLAG_RETURN_HOME = 128L;

	public const long FLAG_WALKING = 256L;

	public const long FLAG_CHAT_SEND = 512L;

	public const long FLAG_CHAT_RCEV = 1024L;

	public const long FLAG_TOURISM = 2048L;

	public const long FLAG_TOURISM_NO_DESTINATION = 4096L;

	public const long FLAG_PART_TIME_END = 8192L;

	public const long FLAG_GET_ON_VEHICLE = 16384L;

	public const long FLAG_VEHICLE_GET = 32768L;

	public const long FLAG_PET_GET = 65536L;

	public const long FLAG_DREAM_COME_TRUE = 131072L;

	public const long FLAG_HOMELESS = 262144L;

	public const long FLAG_GREET_MORNING = 524288L;

	public const long FLAG_GREET_DAY_TIME = 1048576L;

	public const long FLAG_GREET_NIGHT = 2097152L;

	public const long FLAG_GREET_BYE = 4194304L;

	public const long FLAG_QUEUE_WAITING = 8388608L;

	public const long FLAG_TREASURE_GET = 16777216L;

	public const long FLAG_EVO_POINT_AFTER = 33554432L;

	public const long FLAG_EDO_APPER_COMMENT = 67108864L;

	public const long FLAG_DEFEAT = 134217728L;

	public const long FLAG_NONE_SPACE = 268435456L;

	public const long FLAG_SCHOOL_APPER_COMMENT = 536870912L;

	public const long FLAG_AREA_PASSED = 1073741824L;

	public const long FLAG_FANTASY_DEFEAT = 2147483648L;

	public const long FLAG_PRIMITIVE_GET = 4294967296L;

	public const long FLAG_PRIMITIVE_MISS = 8589934592L;

	public const long FLAG_PRIMITIVE_APPER_COMMENT = 17179869184L;

	public const int ID_OKANE = 0;

	public const int ID_SUWARERUKANA = 5;

	public const int ID_SEISOUCHUUKA = 7;

	public const int ID_KONDERUNAA = 8;

	public const int ID_KYOROKYORO = 12;

	public const int ID_YUME = 15;

	public const int ID_MOUSUGUKA = 22;

	public const int ID_KONNITIWA = 24;

	public const int ID_NORIMONO_GET = 26;

	public const int ID_PET_GET = 27;

	public const int ID_OTAKARA = 29;

	public const int ID_MICHIGANAI = 0;

	public const int ID_GANBARUZO = 1;

	public const int ID_SHIJIMACHI = 2;

	public const int ID_FIGHT = 3;

	public const int ID_NSHO = 4;

	public const int ID_DOKKOISE = 5;

	public const int ID_TADAIMA = 6;

	public const int ID_KAEROU = 7;

	public const int ID_TSUKARETA = 8;

	public const int ID_IEGANAI = 9;

	public const int ID_DOKODONDON = 13;

	public const int ID_NENMU = 14;

	public const int ID_OYASUMI = 15;

	public const int ID_AIUEO = 16;

	public const int ID_GOODMORNING = 17;

	public const int ID_NO_FUKIDASHI = 18;

	private static int uniqueId_;

	public string text { get; private set; }

	public int flag2 { get; private set; }

	public static int GetRandomFukidashiId(long fatternFlag)
	{
		return 0;
	}

	public bool CheckFlag(long bit)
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
