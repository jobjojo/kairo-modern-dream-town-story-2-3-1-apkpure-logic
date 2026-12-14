using System.Collections.Generic;
using data;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class QueueSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	public const int QUEUETYPE_HOME = 0;

	public const int QUEUETYPE_WAIT_TRAIN = 1;

	public const int QUEUETYPE_VISIT = 2;

	public const int QUEUETYPE_ELEVATOR = 3;

	public const int QUEUETYPE_ACTION = 4;

	public const int QUEUETYPE_CHAT = 5;

	public const int TARGETTYPE_MODEL = 0;

	public const int TARGETTYPE_POINT = 1;

	private static Subset subset_;

	private int frame_;

	private List<Entity> removingEntities_;

	private bool someoneSearchedBuildingsInSameFrame_;

	public const int NET_TOWN_BT_ACTION_MAX = 8;

	private int[] getOrderPosition_tmp;

	public const int EFFECT_USE_MONEY = 0;

	public const int EFFECT_SAVE_MONEY = 1;

	public const int EFFECT_STATUDY_POINT = 2;

	public const int EFFECT_STATUS_POINT = 3;

	public const int EFFECT_BIG_USE_MONEY = 4;

	public const int EFFECT_BIG_SAVE_MONEY = 5;

	public const int EFFECT_JOB_POINT = 6;

	public const int EFFECT_PART_TIME = 7;

	public const int EFFECT_FAVORABILITY = 8;

	public const int EFFECT_NET_POINT = 9;

	public const int EFFECT_BIG_NET_POINT = 10;

	public const int EFFECT_EVOLUTION = 11;

	public const int EFFECT_STAR = 12;

	public const int EFFECT_TICKET = 13;

	public const int EFFECT_WORKING = 14;

	public const int EFFECT_TICKET_GAUGE = 15;

	public const int EFFECT_STUDENT_DISCOUNT = 16;

	public const int EFFECT_STUDYING = 17;

	public const int EFFECT_EXPLOSIVE_BUY = 18;

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private bool Script(Entity ent)
	{
		return false;
	}

	private bool updateQueue(Entity ent)
	{
		return false;
	}

	public int GetLastQueueIndex(int xi, int yi, int type)
	{
		return 0;
	}

	public int[] GetOrderPosition(Entity ent, int xi, int yi, int dir, int index)
	{
		return null;
	}

	private bool OnArrivedAtQueue(Entity ent)
	{
		return false;
	}

	public void DreamComeTrue(Entity buil, Entity hum, int addWait)
	{
	}

	public void MeetExe(MapChipData mapChip, Entity human1, Entity human2)
	{
	}

	public void CreateTownEffect(int xi, int yi, int type, int val, int val2, int paramType, int wait, Entity humanEnt, Entity buildingEnt, bool couple = false)
	{
	}
}
