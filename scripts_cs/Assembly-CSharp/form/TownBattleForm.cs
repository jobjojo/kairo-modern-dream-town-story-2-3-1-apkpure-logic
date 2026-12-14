using System;
using System.Collections.Generic;
using data;
using ext.util;
using game.townBattle;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class TownBattleForm : MyFormBase
{
	private struct Item
	{
		public int DataId;

		public bool Visible;
	}

	private const int STATE_START = 0;

	private const int STATE_BATTLE = 1;

	private const int STATE_SETLLED = 2;

	private const int STATE_RESULT = 3;

	private const int STATE_HP_JUDGMENT = 4;

	private static readonly int[][] SOFT_LABELS;

	private const int RESULT_VICTORY = 0;

	private const int RESULT_DEFEAT = 1;

	private const int RESULT_TIME_OUT = 2;

	private static readonly string[] RESULT_STRS;

	private const long BATTLE_MILLISECONDS = 99990L;

	private const int LIST_X = 0;

	private const int LIST_Y = 1;

	private static readonly int[][] LIST_LAYOUTS;

	private const int BAR_X = 0;

	private const int BAR_Y = 1;

	private const int BAR_NAME_X = 2;

	private const int BAR_NAME_Y = 3;

	private const int BAR_NAME_ANCHOR = 4;

	private const int BAR_CHARA_X = 5;

	private const int BAR_CHARA_Y = 6;

	private const int BAR_CHARA_DIR = 7;

	private static readonly int[][] BAR_LAYOUTS;

	private const int BOX_HP_GAUGE_X = 0;

	private const int BOX_HP_GAUGE_Y = 1;

	private const int BOX_ATTACK_GAUGE_X = 2;

	private const int BOX_ATTACK_GAUGE_Y = 3;

	private const int BOX_RANK_X = 4;

	private const int BOX_RANK_Y = 5;

	private static readonly int[][] BOX_LAYOUTS;

	private const int EFFECT_TYPE_COM = 0;

	private const int EFFECT_TYPE_DAMAGE = 1;

	private const int EFFECT_TYPE_BULLET = 2;

	private const int EFFECT_TYPE_TRAIL = 3;

	private const int EFFECT_TYPE_SUPPORT_ATTACK = 4;

	private const int EFFECT_TYPE_ITEM = 5;

	private const int EFFECT_TYPE_SKILL_USE = 6;

	private const int EFFECT_TYPE_RECOVERY = 7;

	private const int DAMAGE_EFFECT_PARAM_IMG_ID = 0;

	private const int DAMAGE_EFFECT_PARAM_RENDER_MODE = 1;

	private const int DAMAGE_EFFECT_PARAM_ALPHA = 2;

	private static readonly int[][] DAMAGE_EFFECT_PARAMS;

	private const int SUPPORT_ACTIVE_FRAME_LENGTH = 20;

	private const int DLGID_EXIT = 99;

	private const int DLGID_RETRY = 98;

	private static readonly int[] BATTLABLE_FACILITY_TYPES;

	private readonly ItemData[] lotterishItems_;

	private Town[] towns_;

	private int state_;

	private int battleResult_;

	private int select_;

	private int frame_;

	private int loopCounter_;

	private long remainingMilliseconds_;

	private int supportingFrame_;

	private List<Effect> effects_;

	private int rank_;

	private bool isContinuous_;

	private List<Item> gettableItems_;

	private int remainingRetryCount_;

	private static Town PvPTownData_;

	private int oldBoost_;

	public const int ABSENCE_WIN_RATE = 1;

	public const int ABSENCE_LOSE_RATE = -2;

	public static bool isPvP
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override string ToString()
	{
		return null;
	}

	public TownBattleForm(int rank, bool isContinuous = false)
		: base(0)
	{
	}

	public static TownBattleForm PvPTownBattle(Building[] buils, string name, int rank, int leaderId)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	private void InitTown(Town town)
	{
	}

	public static Town[] CreateTowns(int rank, bool pvp)
	{
		return null;
	}

	public static Entity[] ExtractBattlableEntities(IEnumerable<Entity> entities)
	{
		return null;
	}

	private static MapChipData ChooseMapChipData(MapChipData[] mapChipData, int rank, int facilityType = -1)
	{
		return null;
	}

	public override bool Update()
	{
		return false;
	}

	private bool _Update(int frameCount)
	{
		return false;
	}

	public void UpdateBuilding(Building building, int type)
	{
	}

	private void UpdateWaiting(Building building)
	{
	}

	private void UpdateCharging(Building building, int type)
	{
	}

	private void UpdateAttacking(Building building)
	{
	}

	private int CalcDamage(Building attacker, Building target)
	{
		return 0;
	}

	private int GetRestTimeBoost()
	{
		return 0;
	}

	private int CalcDamage(int attack, int defense)
	{
		return 0;
	}

	private bool IsHit(int damage)
	{
		return false;
	}

	private void UpdateDefeating(Building building)
	{
	}

	private void UpdateDead(Building building)
	{
	}

	private void UpdateStopping(Building building)
	{
	}

	private void UpdateDamaging(Building building)
	{
	}

	private void UpdateEvading(Building building)
	{
	}

	private void ChangeState(int state)
	{
	}

	private void Support()
	{
	}

	private bool CanSupport()
	{
		return false;
	}

	private void UseSkill(Building building, int typeSide)
	{
	}

	private void AttackAll(int attack, int typeSide)
	{
	}

	private int GetSupportCostType()
	{
		return 0;
	}

	private int GetSupportCost()
	{
		return 0;
	}

	private TownRankData GetRankData()
	{
		return null;
	}

	private ItemData LotItem(int minRank, int maxRank)
	{
		return null;
	}

	private void Retry()
	{
	}

	private void AddComEffect(int x0, int y0, int imgId, int maxLoopCount = 1, int actionFrame = -1, Action action = null, int x1 = 0, int y1 = 0, int renderMode = 0, int alpha = 255, int color = -1, int delay = 0, Rect clipRect = null, int scale = 100)
	{
	}

	private void AddEffect(int type, int x0, int y0, int value, int maxFrame, int sebId = -1, int imgId = -1, int maxLoopCount = 1, int actionFrame = -1, Action action = null, int x1 = 0, int y1 = 0, int renderMode = 0, int alpha = 255, int color = -1, int delay = 0, Rect clipRect = null, int scale = 100)
	{
	}

	private void UpdateEffect()
	{
	}

	private void OnTakeDamage(Building target, int damage, bool isHit)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void DrawBg(Graphics g)
	{
	}

	private void DrawTownBar(Graphics g, Town town, int x, int y)
	{
	}

	private void DrawSupportButton(Graphics g, int x, int y)
	{
	}

	private void DrawSpeedButton(Graphics g, int x, int y)
	{
	}

	private void DrawBoost(Graphics g, int x, int y)
	{
	}

	private void DrawBuildingList(Graphics g, Town town, int x, int y)
	{
	}

	private void DrawBuildingBox(Graphics g, Town town, Building building, int x, int y, int index)
	{
	}

	private void DrawBuilding(Graphics g, Building building, int x, int y)
	{
	}

	private void DrawItemList(Graphics g)
	{
	}

	private void DrawEffect(Graphics g)
	{
	}

	public static int CalcBuildingPower(Building[] buils)
	{
		return 0;
	}

	public static int PvPBattleRate(int myPower, int targetPower)
	{
		return 0;
	}

	public static int PvPRestTimeBonus(int restTime)
	{
		return 0;
	}

	public static int PvPRestHpBonus(int totalRestHpPer)
	{
		return 0;
	}

	public static int CalcChangePlayerRate(int state, int stage, int vsRate)
	{
		return 0;
	}

	public static void AddPvPTownHistory(long _seqId, int _friendId, string _name, int _rank, int _charaId, int _state, int _changeRate, long _date, bool _attack)
	{
	}

	public static void UpdatelastPvPTownHistoryState(int state, int change = 0)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}
}
