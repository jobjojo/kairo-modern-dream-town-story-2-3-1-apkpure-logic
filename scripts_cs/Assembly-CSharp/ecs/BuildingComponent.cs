using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class BuildingComponent : IComponent
{
	public const int STATE_NONE = 0;

	public const int STATE_CHAR_ATTRACT = 1;

	public const int STATE_REPAIRING = 2;

	public const int STATE_LEVELING = 3;

	[Bytes(1, 4)]
	public int facilityState;

	public List<int> equipItem;

	public List<int> inviteList;

	public const int BONUS_KEY_EFFECT_ID = 0;

	public const int BONUS_KEY_EFFECT_VAL = 1;

	public List<int[]> addBonusParam;

	public long repairFinishTimeSeconds;

	[NotSerialized]
	public long levelUpFinishTimeSeconds;

	[NotSerialized]
	public bool inviteMovinLower;

	[NotSerialized]
	public List<long> effectList;

	[NotSerialized]
	public List<object> netTownPoint;

	[NotSerialized]
	public List<Entity> enemy;

	public int additionlExpenses;

	[NotSerialized]
	public bool netTownCalcFlag_;

	public bool isRepairing => false;

	public bool isLeveling => false;

	public bool isUnUse => false;

	public long remainingRepairSeconds => 0L;

	public long remainingLevelUpSeconds => 0L;

	public bool isDoneNetCalc => false;

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
