using java.io;

namespace data;

public class AnimalData : BaseData
{
	public const int EFFECT_TYPE_LAND_PRICE = 0;

	public const int EFFECT_TYPE_MOVE_UP = 1;

	public const int EFFECT_TYPE_GOOD_LIVE = 2;

	public const int EFFECT_TYPE_STAMINA_UP = 3;

	public const int EFFECT_TYPE_IQ_UP = 4;

	public const int EFFECT_TYPE_LEAN_UP = 5;

	public const int EFFECT_TYPE_CHARM_UP = 6;

	public const int EFFECT_TYPE_TALENT = 7;

	private static int uniqueId_;

	public string name { get; private set; }

	public string res { get; private set; }

	public int img { get; private set; }

	public int effectType { get; private set; }

	public int effectValue { get; private set; }

	public int walkRate { get; private set; }

	public string text { get; private set; }

	public string GetText()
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
