using java.io;

namespace data;

public class VehicleData : BaseData
{
	private static int uniqueId_;

	public const int DISP_TYPE_NONE = 0;

	public const int DISP_TYPE_FACE = 1;

	public const int DISP_TYPE_FACE_FIX = 2;

	public const int DISP_TYPE_FULL = 3;

	public const int MOVE_TYPE_GROUND_ROAD_WAY = 0;

	public const int MOVE_TYPE_GROUND_ALL = 1;

	public const int MOVE_TYPE_SKY_ROAD = 2;

	public const int MOVE_TYPE_SKY_DIRECT = 3;

	public const int FLAG_NONE_PRODUCTION = 1;

	public string name { get; private set; }

	public string res { get; private set; }

	public int img { get; private set; }

	public int seb { get; private set; }

	public int dispType { get; private set; }

	public int speed { get; private set; }

	public int moveType { get; private set; }

	public int posX { get; private set; }

	public int posY { get; private set; }

	public int sizeWidth { get; private set; }

	public int sizeHeight { get; private set; }

	public int condArea { get; private set; }

	public int addMoveArea { get; private set; }

	public string text { get; private set; }

	public override BaseData Load(string data)
	{
		return null;
	}

	public string GetText()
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
