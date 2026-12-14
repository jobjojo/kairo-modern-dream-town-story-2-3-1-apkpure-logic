using System.Collections.Generic;
using java.io;

namespace data;

public class HouseCommentData : BaseData
{
	private static int uniqueId_;

	public const int PRIORITY_NONE = 0;

	public const int PRIORITY_MAX = 1;

	public const int PRIORITY_HARF = 2;

	public const int FLAG_GENDER_MALE = 1;

	public const int FLAG_GENDER_FEMALE = 2;

	public const int FLAG_AGE_CHILDREN = 4;

	public const int FLAG_AGE_ADULT = 8;

	public const int FLAG_AGE_ELDERLY = 16;

	public const int FLAG_MARRIGE = 32;

	public const int FLAG_PET = 64;

	public const int FLAG_VEHICLE = 128;

	public const int FLAG_NO_OFFICE = 256;

	public const int FLAG_NO_SHOP = 512;

	public const int FLAG_LACK_MONEY = 1024;

	public const int FLAG_JOB_CHANGE = 2048;

	public const int FLAG_GREETING = 4096;

	public const int FLAG_PARTNER = 8192;

	public int priority { get; private set; }

	public string[] text { get; private set; }

	public int jobId { get; private set; }

	public int goodLive { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public static string[] GetSearchRandomComments(int jobId, int goodLive, int flag)
	{
		return null;
	}

	private static List<int> CreateHouseCommentIds(int jobId, int goodLive, int flag)
	{
		return null;
	}

	private static string GetRandomComment(int dataId)
	{
		return null;
	}

	private static string[] GetRandomComments(int dataId)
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
