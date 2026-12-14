using java.io;

namespace data;

public class CombinationData : BaseData
{
	public const int EFFECTS_KEY_TYPE = 0;

	public const int EFFECTS_KEY_VAL = 1;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_INIT_HIDDEN = 2;

	private bool firstOccur_;

	private static int uniqueId_;

	public int[][] effects
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public int[] targetIds
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public bool IsFirstOccur
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int orderNum { get; private set; }

	public string name { get; private set; }

	public int target1 { get; private set; }

	public int target2 { get; private set; }

	public int target3 { get; private set; }

	public int effectType1 { get; private set; }

	public int effectValue1 { get; private set; }

	public int effectType2 { get; private set; }

	public int effectValue2 { get; private set; }

	public override void NewGame()
	{
	}

	public void DoneFirstOccur()
	{
	}

	public static string GetEffectText(int[] effect, bool persentColor = false)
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
