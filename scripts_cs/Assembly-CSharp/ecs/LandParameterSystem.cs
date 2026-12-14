using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class LandParameterSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	public struct CombinationNode
	{
		public int dataId;

		public int[][] buildings;
	}

	private struct FindNode
	{
		public int id;

		public int xi;

		public int yi;

		public int dir;

		public List<object> nodes;
	}

	[NotSerialized]
	private MapComponent map_;

	[NotSerialized]
	private Subset builing_;

	[NotSerialized]
	public Dictionary<string, CombinationNode> combination_;

	private const int COMBI_DATA_KEY_ID = 0;

	private const int COMBI_DATA_KEY_X = 1;

	private const int COMBI_DATA_KEY_Y = 2;

	private const int PRODUCTION_DELAY_TIME = 1;

	private const int COMBI_PRO_DELAY_TIME = 40;

	[NotSerialized]
	private List<int[]> effectList_;

	[NotSerialized]
	private Dictionary<string, int> effectListCnt_;

	private const int EFFECT_TYPE_OMEN = 0;

	private const int EFFECT_TYPE_COMBI = 1;

	private const int EFFECT_TYPE_LAND_PRICE_CHNGE = 2;

	private const int EFFECT_TYPE_GOOD_LIVE_CHNGE = 3;

	private const int EFFECT_TYPE_STATUS_UP = 4;

	private const int EFFECT_TYPE_PRIME = 5;

	private const int EFFECT_DATA_KEY_WAIT = 0;

	private const int EFFECT_DATA_KEY_BUILD_ID = 1;

	private const int EFFECT_DATA_KEY_X = 2;

	private const int EFFECT_DATA_KEY_Y = 3;

	private const int EFFECT_DATA_KEY_VALUE = 4;

	private const int EFFECT_DATA_KEY_TYPE = 5;

	private const int SEARCH_AREA_MAX = 2;

	private static Dictionary<string, List<object[]>> updateParameter_;

	private const int UPD_DATA_KEY_TYPE = 0;

	private const int UPD_DATA_KEY_VALUE = 1;

	private const int UPD_DATA_KEY_HAPPEN = 2;

	private const int UPD_DATA_KEY_EFFECT = 3;

	private const int TYPE_COUNT_COMBINATION = 9;

	private const int NORMAL_SET_MODE = 0;

	private const int CONSTRUCTION_MODE = 1;

	private const int ITEM_EQUIP_MODE = 2;

	private const int SHOP_LV_UP_MODE = 3;

	private const int NET_TOWN_UPDATE = 4;

	private const int SET_MODE_MINE_CONNECT = 0;

	private const int SET_MODE_AROUND_CONNECT = 1;

	private const int SET_MODE_MINE_AREA = 2;

	private const int SET_MODE_AROUND_AREA = 3;

	private static bool enableEffect_;

	[NotSerialized]
	private int townCalcMode_;

	public const int TROWN_CALC_MODE_NORMAL = 0;

	public const int TROWN_CALC_MODE_NET_NORMAL_TOWN = 1;

	public const int TROWN_CALC_MODE_NET_BATTLE_TOWN = 2;

	public const int TROWN_CALC_MODE_EXPERT_ONLY = 3;

	public const int TROWN_CALC_MODE_DISABLE = 4;

	public static readonly Dictionary<int, int[][]> ROAD_EFFECT_TABLE;

	public bool isNormalCalc
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool isNormalNetCalc
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool isBattleNetCalc
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool isExpertCalc
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool isDisableCalc
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public void Init(World world)
	{
	}

	public void SetCalcMode(int val)
	{
	}

	public int GetCalcMode()
	{
		return 0;
	}

	public void CheckPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void _OnPlaceMapChips(List<Entity> entities, int mode = 0)
	{
	}

	private void CombinationRemoveCheck(List<Entity> entities, int mode, bool destruct = false)
	{
	}

	private int CheckCombinationHappen(Entity entity)
	{
		return 0;
	}

	public void UpdateTourismPorts(List<Entity> entities)
	{
	}

	public void UpdateTourismPortsAll()
	{
	}

	public static int CalcLandPrice(int xi, int yi, MapChipData mapChip, int dir)
	{
		return 0;
	}

	public static List<int[]> GetAroundBuilding(int xi, int yi, MapChipData mapChip)
	{
		return null;
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void AddEffectList(int type, int id, int xi, int yi, int value)
	{
	}

	private void OnDestructMapChips(List<Entity> entities)
	{
	}

	public void ExeReplaceMapChips(List<Entity> entities)
	{
	}

	private void OnReplaceMapChips(List<Entity> entities)
	{
	}

	private void OnBuildingEqiup(Entity entities)
	{
	}

	private void OnShopLevelUp(List<Entity> entities)
	{
	}

	private void OnBuildingBonus(List<Entity> entities)
	{
	}

	public static void OnCheckChip(Entity entity)
	{
	}

	public static void OnCheckChip(List<Entity> entities)
	{
	}

	private static void SearchNode(FindNode findNode, int limit, bool corner, int mode, int count = 0, HashSet<long> exsits_ = null)
	{
	}

	private static void SearchAreaBuilding(FindNode findNode, int area)
	{
	}

	private void UpdateBuildingData(int setMode, int targetXi, int targetYi, int mode, bool priceEffect = false, bool combiEffect = false, List<long> nonCheckChip = null)
	{
	}

	private void UpdatePopDatas(int targetXi, int targetYi, int length, bool Effect = false)
	{
	}

	private void AddUpdatePram(int effectChipId, int targetXi, int targetYi, string fromTag, bool effect = false)
	{
	}

	private void AddUpdatePop(int targetXi, int targetYi, string fromTag, bool effect = false)
	{
	}

	private void AddDefaultPram(int effectChipId, int targetXi, int targetYi, string fromTag, bool effect = false)
	{
	}

	private void AddUpdatePramCombi(int combiId, int targetXi, int targetYi, string fromTag, bool priceEffect = false, bool combiEffect = false)
	{
	}

	private int UpdatePram(int targetXi, int targetYi, int type, int value)
	{
		return 0;
	}

	private int _UpdateParam(Entity chip, int type, int value)
	{
		return 0;
	}

	public string CreateTag2(int id, int xi, int yi)
	{
		return null;
	}

	public int[] ParseTag2(string tag)
	{
		return null;
	}

	public void ResetParameter(Entity ent)
	{
	}

	public static bool CheckConnectedRoad(Entity buil)
	{
		return false;
	}

	private void AddCombinationData(int combiid, FindNode node, FindNode node1, FindNode node2)
	{
	}

	private string CreateCombiTag(int combiid, FindNode node, FindNode node1, FindNode node2)
	{
		return null;
	}

	private int CheckCombination(int id1, int id2, int id3)
	{
		return 0;
	}

	public static int[] GetSelfCombinationId(int xi, int yi, int witdh, int height)
	{
		return null;
	}

	public static int[] GetExsitCombinationIds()
	{
		return null;
	}

	public static bool GetExsitCombination(int id)
	{
		return false;
	}

	public static List<string> GetSelfCombinationKey(int xi, int yi)
	{
		return null;
	}

	public List<string> GetMyHappenCombinationKey(int xi, int yi)
	{
		return null;
	}

	public int GetUpdateParamValue(Entity ent, int effect, int value, bool connectedRoad = true)
	{
		return 0;
	}

	public static void EnableEffect()
	{
	}

	public static void DisableEffect()
	{
	}

	public static Dictionary<string, CombinationNode> GetCombinationData()
	{
		return null;
	}

	public void CreateEffect(int combiId, int xi, int yi, int type, int value)
	{
	}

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
