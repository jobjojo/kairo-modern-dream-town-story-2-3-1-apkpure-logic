using java.io;

namespace data;

public class HeroChangeData : BaseData
{
	private static int uniqueId_;

	public const int UNAVAILABLE = 1;

	private bool open_;

	public int target { get; private set; }

	public int weight { get; private set; }

	public bool IsComplate
	{
		get
		{
			return false;
		}
		private set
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

	public void Complate()
	{
	}

	public CharaData GetCharaData()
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
