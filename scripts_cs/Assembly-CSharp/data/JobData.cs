using java.io;
using kairo.unity.ecs;

namespace data;

public class JobData : BaseData
{
	private static int uniqueId_;

	public int level_;

	public int masterPoint_;

	public int jobChengeCount_;

	public bool master_;

	public const int FLAG_FIRST_OPEN = 1;

	public const int FLAG_STUDENT = 2;

	public const int FLAG_UNUSE = 4;

	public const int ID_FREETER = 0;

	public const int ID_STUDENT = 3;

	public const int JOB_MAX_LEVEL = 10;

	public string name { get; private set; }

	public int townLevel { get; private set; }

	public int jobChangeCost { get; private set; }

	public int workBonusRate { get; private set; }

	public int workBonusRateMax { get; private set; }

	public int workBonusPointMax { get; private set; }

	public int salary { get; private set; }

	public int salaryMax { get; private set; }

	public int addAuraRate { get; private set; }

	public int[] param { get; private set; }

	public int[] successParam { get; private set; }

	public int[] masterBonus { get; private set; }

	public int[] trasureCond { get; private set; }

	public bool IsMaster
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsStudent
	{
		get
		{
			return false;
		}
		set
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

	public static int CalcJobChangeRate(Entity entHuman, int jobId)
	{
		return 0;
	}

	private int GetSalary(int jobId, int level)
	{
		return 0;
	}

	public int GetSalary()
	{
		return 0;
	}

	public int GetSalary(int level)
	{
		return 0;
	}

	public static int GetSalary(Entity hum)
	{
		return 0;
	}

	public int GetJobPointRate()
	{
		return 0;
	}

	public static int GetStatus(int jobId, int statusKey, int value)
	{
		return 0;
	}

	public bool AddJobPoint(int point)
	{
		return false;
	}

	public void levelUp()
	{
	}

	public void AddJobChangeCount()
	{
	}

	public void Master()
	{
	}

	public static int CalcFullPowerCost(int JobId)
	{
		return 0;
	}

	public static int CalcRestCost(int JobId)
	{
		return 0;
	}

	public bool IsMax()
	{
		return false;
	}

	public static int GetMaxJobLevel()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
