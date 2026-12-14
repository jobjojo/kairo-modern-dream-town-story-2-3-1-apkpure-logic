using java.io;

namespace data;

public class UpgradeBuildingData : BaseData
{
	private static int uniqueId_;

	public const int COND_PARAM_SAVING = 0;

	public const int COND_PARAM_GOOD_LIVE = 1;

	public const int COND_PARAM_LAND_PRICE = 2;

	public const int FLAG_MARRIAGE = 1;

	public int beforBuilding { get; private set; }

	public int afterBuilding { get; private set; }

	public int[] condParam { get; private set; }

	public int[][] termScr { get; private set; }

	public int termJob { get; private set; }

	public int termAnimal { get; private set; }

	public int termVehicle { get; private set; }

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
