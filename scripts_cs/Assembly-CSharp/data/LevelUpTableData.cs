using java.io;

namespace data;

public class LevelUpTableData : BaseData
{
	private static int uniqueId_;

	public int buildingLevel { get; private set; }

	public int itemSlotLevel { get; private set; }

	public int tourismMoney { get; private set; }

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
