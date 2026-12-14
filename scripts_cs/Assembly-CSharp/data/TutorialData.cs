using java.io;

namespace data;

public class TutorialData : BaseData
{
	private static int uniqueId_;

	public const int TARGET_TYPE_NONE = 0;

	public const int TARGET_TYPE_MENU = 1;

	public const int TARGET_TYPE_FEVER = 2;

	public const int TARGET_TYPE_FLOOR_BUTTON = 3;

	private bool end_;

	public string explain { get; private set; }

	public int[][] startTermScript { get; private set; }

	public int[][] endTermScript { get; private set; }

	public int targetType { get; private set; }

	public int targetValue { get; private set; }

	public bool isEnd
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override BaseData Load(string data)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void Done()
	{
	}

	public string GetExplain()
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
