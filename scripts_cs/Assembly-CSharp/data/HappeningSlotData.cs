using java.io;

namespace data;

public class HappeningSlotData : BaseData
{
	private static int uniqueId_;

	public const int TYPE_ANGEL = 0;

	public const int TYPE_MINI_ANGEL = 1;

	public const int TYPE_DEVIL = 2;

	public const int TYPE_MINI_ANGEL2 = 3;

	public const int IMG_NUM_ANGEL = 22;

	public const int IMG_NUM_MINI_ANGEL = 21;

	public const int IMG_NUM_DEVIL = 23;

	public const int IMG_NUM_MINI_ANGEL2 = 9;

	public static readonly string[] NAME_LIST;

	public static readonly string[] NAME_OMISSION_LIST;

	public static readonly int[] NAME_TALK_IMG_NUM_LIST;

	public static readonly int[] TOUCH_EVENT_LIST;

	public static readonly int[] SLOT_EVENT_BEFORE_LIST;

	public static readonly int[] SLOT_EVENT_AFTER_LIST;

	public string name { get; private set; }

	public int type { get; private set; }

	public int rate { get; private set; }

	public int[][] execScript { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public string GetSlotTitle()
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
