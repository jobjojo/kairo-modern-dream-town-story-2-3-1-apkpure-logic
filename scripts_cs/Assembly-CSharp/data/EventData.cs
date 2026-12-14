using System.Diagnostics;
using java.io;

namespace data;

public class EventData : BaseData
{
	public const int FLAG_IOS_UNSUPPORTED = 1;

	public const int FLAG_SHARE = 2;

	public const int FLAG_EVERY_CHECK = 4;

	public const int FLAG_MAIN_TOWN = 8;

	public const int FLAG_NET_TOWN_NORMAL = 16;

	public const int FLAG_NET_TOWN_EDO = 32;

	public const int FLAG_NET_TOWN_OFFICE = 64;

	public const int FLAG_NET_TOWN_SCHOOL = 128;

	public const int FLAG_NET_TOWN_FANTASY = 256;

	public const int FLAG_NET_TOWN_PRIMITIVE = 512;

	public const int FLAG_CHECK_AFTER_BUILD = 1024;

	public const int FLAG_CHECK_AFTER_HUMAN_MOVE = 2048;

	public const int FLAG_CHECK_AFTER_JOB_CHANGE = 4096;

	public const int EVENT_TYPE_GET_MONEY = 0;

	public const int EVENT_TYPE_GET_COIN = 1;

	public const int EVENT_TYPE_GET_POINT = 2;

	public const int EVENT_TYPE_GET_TRAIN = 3;

	public const int EVENT_TYPE_GET_CHIP = 4;

	public const int EVENT_TYPE_GET_ITEM = 5;

	public const int EVENT_TYPE_GET_DREAM = 6;

	public static readonly int[] GET_EVENT_MESSAGES;

	private int execNum_;

	private bool isExecuted_;

	private static int uniqueId_;

	public bool isExecuted
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public int execNum => 0;

	public bool onceLimit { get; private set; }

	public int[][] termScript { get; private set; }

	public int[][] execScript { get; private set; }

	public void AddExeCount()
	{
	}

	public void ResetExecuteFlag()
	{
	}

	public void InitData()
	{
	}

	[Conditional("DEBUG")]
	public void SubExeCount()
	{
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
