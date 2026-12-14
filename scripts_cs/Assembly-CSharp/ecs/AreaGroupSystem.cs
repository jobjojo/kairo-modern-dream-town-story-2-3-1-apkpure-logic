using System;
using System.Collections.Generic;
using data;
using ext.util;
using form;
using java.io;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class AreaGroupSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	public const int HIDE_LAND_DATA_CHIP_ID = 159;

	[NonSerialized]
	private MapChipData hideSmokeData_;

	[NonSerialized]
	private Subset subset_;

	[NonSerialized]
	internal SubForm dialog_;

	[NonSerialized]
	private List<int[]> createList;

	private const int CREATE_KEY_X = 0;

	private const int CREATE_KEY_Y = 1;

	private const int CREATE_KEY_FRAME = 2;

	[NonSerialized]
	private Rect[] rectList_;

	[NonSerialized]
	private int selectGroupNum_;

	[NonSerialized]
	private int selectGroupNumOld_;

	[NonSerialized]
	private List<Entity> entities_;

	private const int STATE_NORMAL = 1;

	private const int STATE_OPEN = 2;

	private const int STATE_OPEN_END = 3;

	private const int STATE_COMPLETE = 4;

	private const int STATE_DESTRUCT = 5;

	[NonSerialized]
	private int state_;

	[NonSerialized]
	private int procFrame_;

	[NonSerialized]
	private Vector2D<int> oldCameraPos;

	[NonSerialized]
	private int oldHour;

	private int[] destructObstacleCount_;

	private int[] destructBigObstacleCount_;

	private const int DLGID_START = 2000;

	private const int DLGID_RETRY = 1000;

	private List<int[]> confetti_;

	private List<int[]> balloon_;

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

	public void ChangeState(int state)
	{
	}

	private void OnCellChange(Entity entity)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawDayOfWeekBar(Graphics g, GroupAreaData groupAreaData, int x, int y)
	{
	}

	private void DrawLine(Graphics g, int xPos, int yPos, int width, int height, int seb)
	{
	}

	public void SelectGroupArea(int value, bool areaTouch = false)
	{
	}

	public void updateChips(bool all = false)
	{
	}

	private void OpenProduction()
	{
	}

	private void DestructProduction()
	{
	}

	public void AddDestructObstacleCount(int num, int val = 1)
	{
	}

	public int GetDestructObstacleCount(int num)
	{
		return 0;
	}

	public int GetDestructObstacleTotalCount()
	{
		return 0;
	}

	public void AddDestructBigObstacleCount(int num, int val = 1)
	{
	}

	public int GetDestructBigObstacleCount(int num)
	{
		return 0;
	}

	public int GetDestructBigObstacleTotalCount()
	{
		return 0;
	}

	public void StartChallenge(int num)
	{
	}

	public void RetryChallenge(int num)
	{
	}

	public void ResetChallenge(int num)
	{
	}

	public void ComplateChallenge(int num)
	{
	}

	public void CheckChallengeDate()
	{
	}

	public static bool IsChallengingArea(int xi, int yi)
	{
		return false;
	}

	public static bool ExistChallengeArea()
	{
		return false;
	}

	public static GroupAreaData GetChallengeArea()
	{
		return null;
	}

	public int[] RestChallengeTime(GroupAreaData groupArea)
	{
		return null;
	}

	public static void CheckAndAddPoint(int xi, int yi, int type, int add)
	{
	}

	public static void CheckAndAddPoint(int groupId, int type, int add)
	{
	}

	private bool CheckDayOfWeek(GroupAreaData area)
	{
		return false;
	}

	public void InitConfetti()
	{
	}

	public void UpdateConfetti()
	{
	}

	public void DrawConfetti(Graphics g)
	{
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}

	public void debugAllOpen()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
