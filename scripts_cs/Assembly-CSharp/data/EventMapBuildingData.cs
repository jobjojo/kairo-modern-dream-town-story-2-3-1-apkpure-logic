using java.io;

namespace data;

public class EventMapBuildingData : BaseData
{
	public const int EFFECT_CATEGORY_PORT = 0;

	public const int EFFECT_CATEGORY_VISIT = 1;

	public const int EFFECT_CATEGORY_OBSTRUCT = 2;

	public const int EFFECT_CATEGORY_RENDEZVOUS = 3;

	public const int EFFECT_CATEGORY_ROAD = 4;

	public const int EFFECT_CATEGORY_ORNAMENT = 5;

	public const int EFFECT_TYPE_ADD_MEMBER = 0;

	public const int EFFECT_TYPE_PARAM_IQ_UP = 1;

	public const int EFFECT_TYPE_PARAM_LEAN_UP = 2;

	public const int EFFECT_TYPE_PARAM_CHARM_UP = 3;

	public const int EFFECT_TYPE_PARAM_TALENT_UP = 4;

	public const int EFFECT_TYPE_PARAM_RANDOM_UP = 5;

	public const int EFFECT_TYPE_PARAM_ALL_UP = 6;

	public const int EFFECT_TYPE_BEAST_TRAP = 7;

	public const int FLAG_INIT_HAVE = 1;

	public const int FLAG_NOT_SEND = 2;

	private static int uniqueId_;

	public bool isParamUpEffect
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public int playTown { get; private set; }

	public int chipId { get; private set; }

	public int effectCategory { get; private set; }

	public int effectType { get; private set; }

	public int condChip1 { get; private set; }

	public int condVal1 { get; private set; }

	public int condChip2 { get; private set; }

	public int condVal2 { get; private set; }

	public int condChip3 { get; private set; }

	public int condVal3 { get; private set; }

	public int condChip4 { get; private set; }

	public int condVal4 { get; private set; }

	public int powerType { get; private set; }

	public int power1 { get; private set; }

	public int power2 { get; private set; }

	public int power3 { get; private set; }

	public int power4 { get; private set; }

	public int power5 { get; private set; }

	public int power6 { get; private set; }

	private bool isParamUp()
	{
		return false;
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
