using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;

namespace data;

public class CharaData : BaseData
{
	public const int GENDER_MALE = 0;

	public const int GENDER_FEMALE = 1;

	public const int AGE_CHILDREN = 0;

	public const int AGE_ADULT = 1;

	public const int AGE_ELDERLY = 2;

	public const int FLAG_FIRST_OPEN = 1;

	public const int FLAG_TOURISM = 2;

	public const int FLAG_EVOLUTION_NOT = 4;

	public const int FLAG_FIRST_LIVE = 8;

	public const int FLAG_HERO_ENABLE = 16;

	public const int PARAM_KEY_STAMINA = 0;

	public const int PARAM_KEY_IQ = 1;

	public const int PARAM_KEY_LEAN = 2;

	public const int PARAM_KEY_CHARM = 3;

	public const int PARAM_KEY_TALENT = 4;

	public const int PARAM_KEY_MOVE_SPD = 5;

	public const int PARAM_KEY_MOVE_AREA = 6;

	public const int PARAM_KEY_SAVING_MONEY = 7;

	public const int PARAM_KEY_VEHICLE_KEEP = 8;

	public const int MOVIN_COND_KEY_RANK = 0;

	public const int MOVIN_COND_KEY_GOOD_LIVE = 1;

	public const int MOVIN_COND_KEY_LAND_PRICE = 2;

	public int charaRank_;

	public int evolution_;

	public int evoPoint_;

	public const int NEED_EVOLUTION_POINT = 100;

	public const int NEED_CONTEST_MASTER = 5;

	public int charaAge_;

	public int touristState_;

	public const int TOURIST_OK = 0;

	public const int TOURIST_NG = 1;

	public const int CHARA_ID_ASSIST = 0;

	public const int CHARA_ID_HERO_M = 1;

	public const int CHARA_ID_HERO_F = 2;

	public string familyName_;

	public string firstName_;

	public bool dreamFinishJob_;

	public bool[] dreamFinishPlace_;

	[NotSerialized]
	public Dictionary<string, int> dearPoint_;

	private bool invitePresent_;

	public List<int> getTreasureList_;

	public List<int> charaHaveVehicle_;

	private int EnergyMax_;

	private int IQ_;

	private int Lean_;

	private int Charm_;

	private int Talent_;

	private int MoveSpeed_;

	private int ActArea_;

	private int VehicleKeep_;

	public const int HAVE_VEHICLE_MAX = 8;

	[NotSerialized]
	public List<int> contestClear_;

	[NotSerialized]
	public int[] eventClothes_;

	private static int uniqueId_;

	public int rank
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int img
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public int age
	{
		get
		{
			return 0;
		}
		private set
		{
		}
	}

	public bool IsHero
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool IsGetInvitePresent
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public string baseFamilyName { get; private set; }

	public string baseFirstName { get; private set; }

	public int category { get; private set; }

	public int gender { get; private set; }

	public int baseAge { get; private set; }

	public string res { get; private set; }

	public int baseImg { get; private set; }

	public int baseRank { get; private set; }

	public int[] param { get; private set; }

	public int[] moveInCond { get; private set; }

	public int[] moveInCost { get; private set; }

	public int joinReward { get; private set; }

	public int evolutionId { get; private set; }

	public int tourismCondRank { get; private set; }

	public int tourismCondBuilding { get; private set; }

	public int tourismCondPrice { get; private set; }

	public int dreamJob { get; private set; }

	public int[] dreamPlace { get; private set; }

	public int firstJob { get; private set; }

	public string text { get; private set; }

	public string moveInComment { get; private set; }

	public override void NewGame()
	{
	}

	public void ChangeTouristState(int state)
	{
	}

	public string GetPlayerCharaName()
	{
		return null;
	}

	public string GetDefaultName()
	{
		return null;
	}

	public static string GetAgeName(int age)
	{
		return null;
	}

	public static string GetGenderName(int gender, bool kanji = false)
	{
		return null;
	}

	public void AddStatus(int status, int addVal)
	{
	}

	public int GetCharaParameter(int status)
	{
		return 0;
	}

	public static int ConvStatusKeyToParamKey(int status)
	{
		return 0;
	}

	public static int ConvParamKeyToStatusKey(int param)
	{
		return 0;
	}

	public static string GetStatusName(int status)
	{
		return null;
	}

	public void RankUp(int add)
	{
	}

	public int GetImage(bool orignal = false)
	{
		return 0;
	}

	public int GetAge(bool orignal = false)
	{
		return 0;
	}

	public void EvolutionHumanData(int afterId)
	{
	}

	public void InvitePresentDone()
	{
	}

	public bool AddEvolutionPoint(int add)
	{
		return false;
	}

	public void AddClearContest(int id)
	{
	}

	public int GetClearContestCount()
	{
		return 0;
	}

	public bool IsContestMaster()
	{
		return false;
	}

	public static int CalcMoveinSubstitute(int charaId)
	{
		return 0;
	}

	public string GetMoveInComment()
	{
		return null;
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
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
