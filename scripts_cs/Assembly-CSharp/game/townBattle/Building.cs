using data;
using kairo.unity.ecs;

namespace game.townBattle;

public class Building
{
	public const int STATE_WAITING = 0;

	public const int STATE_CHARGING = 1;

	public const int STATE_ATTACKING = 2;

	public const int STATE_DEFEATING = 3;

	public const int STATE_DEAD = 4;

	public const int STATE_STOPPING = 5;

	public const int SUB_STATE_NONE = 0;

	public const int SUB_STATE_DAMAGING = 1;

	public const int SUB_STATE_EVADING = 2;

	private const int MAX_ATTACK_CHARGE = 6000;

	private const int PARAMETAR_HP_MAX = 99999;

	private const int PARAMETAR_ATK_MAX = 50000;

	public int MapChipDataId { get; private set; }

	public int Level { get; set; }

	public int Hp { get; set; }

	public int Frame { get; set; }

	public int SubFrame { get; set; }

	public int AttackUpRate { get; set; }

	public int AttackSpeedUpRate { get; set; }

	public bool IsSkillUsed { get; set; }

	public int RemainingStopFrames { get; set; }

	public int MaxHp => 0;

	public int Attack => 0;

	public int Defense => 0;

	public int AttackSpeed => 0;

	public int State { get; private set; }

	public int SubState { get; private set; }

	public int LandPrice { get; private set; }

	public int BuyPrice { get; private set; }

	public int Popularity { get; private set; }

	public int TotalVisitors { get; private set; }

	public int YearlyProfit { get; private set; }

	public int BuildingDataId => 0;

	public int Rank => 0;

	public int TownType { get; private set; }

	public BuildingData BuildingData => null;

	public MapChipData MapChipData => null;

	public int HpRate => 0;

	public int AttackChargeRate => 0;

	public bool IsAlive => false;

	public bool IsDead => false;

	public bool IsStopping => false;

	public long EntityId { get; private set; }

	public bool[] lottedArray { get; private set; }

	private int AttackCharge { get; set; }

	public Building(Entity entity, int townType)
	{
	}

	public Building(int mapChipDataId, int level, int landPrice, int buyPrice, int popularity, int totalVisitors, int yearlyProfit, int townType, long entityId)
	{
	}

	public void Init()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void ChangeSubState(int subState)
	{
	}

	public void AddAttackCharge()
	{
	}

	public void FullAttackCharge()
	{
	}

	public void ResetAttackCharge()
	{
	}

	public static int CalcMaxHp(int landPrice, int yearlyProfit)
	{
		return 0;
	}

	public static int CalcAttack(int buyPrice, int yearlyProfit)
	{
		return 0;
	}

	public static int CalcDefense(int totalVisitors)
	{
		return 0;
	}

	public static int CalcAttackSpeed(int popularity, int yearlyProfit)
	{
		return 0;
	}

	private static int CalcMonthlyProfit(int yearlyProfit)
	{
		return 0;
	}

	public static byte[] SerializeBuildingData(Building[] building)
	{
		return null;
	}

	public static Building[] DeserializeBuildingData(byte[] b_data)
	{
		return null;
	}
}
