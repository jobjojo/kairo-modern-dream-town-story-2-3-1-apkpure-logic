using java.io;
using kairo.unity.ecs;

namespace game;

public class TownEffectPoint
{
	public const int POINT_TYPE_BUY_MONEY = 0;

	public const int POINT_TYPE_SALARY_MONEY = 1;

	public const int POINT_TYPE_PART_TIME_MONEY = 2;

	public const int POINT_TYPE_STATUDY_POINT = 3;

	public const int POINT_TYPE_STATUS_POINT = 4;

	public const int POINT_TYPE_JOB_POINT = 5;

	public const int POINT_TYPE_FAVORABILITY = 6;

	public const int POINT_TYPE_NET_POINT = 7;

	public const int POINT_TYPE_EVOLUTION = 8;

	public const int POINT_TYPE_TICKET = 9;

	public int type_;

	public int subType_;

	public int value_;

	public Entity humanEnt_;

	public Entity buildingEnt_;

	private bool destroyed_;

	public bool IsDestroyed
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public TownEffectPoint()
	{
	}

	public TownEffectPoint(int type, int value, Entity targetHumanEnt, Entity targetBuildingEnt)
	{
	}

	public TownEffectPoint(int type, int subType, int value, Entity targetHumanEnt, Entity targetBuildingEnt)
	{
	}

	public void Execute()
	{
	}

	public bool IsEnable()
	{
		return false;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
