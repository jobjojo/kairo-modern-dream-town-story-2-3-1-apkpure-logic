using System;
using System.Collections.Generic;
using java.lang;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class TitleForm : MyFormBase, JRunnable
{
	private const int STATE_LOADING = 0;

	private const int STATE_FADE_IN = 1;

	private const int STATE_MENU = 2;

	private const int STATE_START = 3;

	private const int STATE_FADE_OUT = 4;

	private const int STATE_AD = 5;

	private const int STATE_PERMISSION = 6;

	private const int STATE_PERMISSION_ERR = 7;

	private static readonly int[][] SOFT_LABELS;

	private const int MENU_START = 0;

	private static readonly string[] TITLE_NAMES;

	private const int RESTITLE_SEB_BUTTON = 0;

	private const int RESTITLE_SEB_KARIOMAN = 1;

	private const int RESTITLE_SEB_CHARA_WALK_RIGHT = 2;

	private const int RESTITLE_SEB_ICON_DATATRANSFER = 3;

	private const int RESTITLE_SEB_MIGRATION = 4;

	private const int RESTITLE_SEB_FINGER_R = 5;

	private const int RESTITLE_SEB_KARIOMAN_TALK = 6;

	private const int RESTITLE_IMG_BACK = 0;

	private const int RESTITLE_IMG_LOGO = 1;

	private const int RESTITLE_IMG_BACK_OBJ1 = 2;

	private const int RESTITLE_IMG_BACK_OBJ2 = 3;

	private const int RESTITLE_IMG_BACK_OBJ3 = 4;

	private const int RESTITLE_IMG_BACK_OBJ4 = 5;

	private const int RESTITLE_IMG_FACILITY1 = 6;

	private const int RESTITLE_IMG_FACILITY2 = 7;

	private const int RESTITLE_IMG_FACILITY3 = 8;

	private const int RESTITLE_IMG_FACILITY4 = 9;

	private const int RESTITLE_IMG_FACILITY5 = 10;

	private const int RESTITLE_IMG_FACILITY6 = 11;

	private const int RESTITLE_IMG_FRONT_OBJ1 = 12;

	private const int RESTITLE_IMG_FRONT_OBJ2 = 13;

	private const int RESTITLE_IMG_FRONT_OBJ3 = 14;

	private const int RESTITLE_IMG_MID_OBJ1 = 15;

	private const int RESTITLE_IMG_MID_OBJ2 = 16;

	private const int RESTITLE_IMG_NEAR_OBJ1 = 17;

	private const int RESTITLE_IMG_CLOUD1 = 19;

	private const int RESTITLE_IMG_CLOUD2 = 20;

	private const int RESTITLE_IMG_CLOUD3 = 21;

	private const int RESTITLE_IMG_CLOUD4 = 22;

	private const int RESTITLE_IMG_HUMAN_1 = 25;

	private const int RESTITLE_IMG_HUMAN_2 = 26;

	private const int RESTITLE_IMG_HUMAN_3 = 27;

	private const int RESTITLE_IMG_HUMAN_4 = 28;

	private const int RESTITLE_IMG_HUMAN_5 = 29;

	private const int DLGID_START_NEW_GAME = 99;

	private const int DLGID_EXIT = 98;

	private const int DLGID_SITE = 97;

	private const int DLGID_SAVE_RESTORE = 96;

	private const int DLGID_MIG_CANCEL = 95;

	private const int DLGID_ACCOUNT_DELETE_1 = 94;

	private const int DLGID_ACCOUNT_DELETE_2 = 93;

	private const int DLGID_ACCOUNT_DELETE_3 = 92;

	private const int DLGID_PERMISSION = 100;

	private const int DLGID_DEBUG_DELETE = 999;

	private const int DLGID_DEBUG_START = 1000;

	private int state_;

	private int selMenu_;

	private int select_;

	private int select2_;

	public ResourceManager resTitle_;

	private int frame_;

	private int loopCounter_;

	private long logoTouchBegin_;

	private const int MOVEDATA_ID = 0;

	private const int MOVEDATA_X = 1;

	private const int MOVEDATA_Y = 2;

	private static readonly int[] CLOUD_LIST;

	private static readonly int[] FACILITY_LIST;

	private static readonly int[] FRONT_LIST;

	private List<float[]> cloudObj;

	private List<float[]> facilityObj;

	private List<float[]> frontObj;

	private int intervalHuman;

	private int intervalFacility;

	private int intervalFront;

	private const int HUMAN_ID = 0;

	private const int HUMAN_X = 1;

	private const int HUMAN_Y = 2;

	private const int HUMAN_FRAME = 3;

	private const int HUMAN_SEB = 4;

	private List<float[]> humanData;

	private const float MOVE_SPEED_CLOUD = 0.75f;

	private const float MOVE_SPEED_BACK = 1.5f;

	private const float MOVE_SPEED_MIDDLE = 1.5f;

	private const float MOVE_SPEED_HUMAN = 1.6f;

	private const float MOVE_SPEED_NEAR = 3f;

	private float moveBackValue;

	private float moveMidValue;

	private float moveNearValue;

	private const int KAIRO_X = 0;

	private const int KAIRO_Y = 1;

	private const int KAIRO_FRAME = 2;

	private const int KAIRO_STATE = 3;

	private string[] kairoComment_;

	private static bool InitMoveObjectFlag_;

	private float[] kariroData;

	private const int THMODE_START = 0;

	private const int THMODE_AD = 1;

	private const int THMODE_PERMISSION = 2;

	private const int THSTATE_NONE = -1;

	private const int THSTATE_RUN = 0;

	private const int THSTATE_SUCCEED = 1;

	private const int THSTATE_FAILURE = 2;

	private JThread thread_;

	private int thMode_;

	private int thState_;

	private object thArguments_;

	private object thResult_;

	private Exception thException_;

	private string thError_;

	private bool restoreTry_;

	private bool isNewGame_;

	private int loadCnt_;

	private int migrationSelect_;

	private long migrationCheckTime_;

	private int migrationButtonFrame_;

	public bool migrationReboot_;

	private string buildTimeStr_;

	public bool permissionCheck_;

	private long realtime_;

	public override string ToString()
	{
		return null;
	}

	public TitleForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public bool LoadingInit()
	{
		return false;
	}

	private void LoadResource()
	{
	}

	public override bool Update()
	{
		return false;
	}

	private bool _update()
	{
		return false;
	}

	internal void ShowDialog(string text, string buttons)
	{
	}

	private void DebugModeSetting()
	{
	}

	public void InitMoveObject()
	{
	}

	public void updateMoveObject()
	{
	}

	private void ChangeState(int state)
	{
	}

	public void SetSoftLabel()
	{
	}

	public void ThreadStart(int thMode, object arg = null)
	{
	}

	public void ThreadInterrupt()
	{
	}

	public void Run()
	{
	}

	private void StartGame()
	{
	}

	private void ContinueGame()
	{
	}

	private void LoadGame(byte[] data = null)
	{
	}

	private void NewGame()
	{
	}

	public void PlayBgm()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	public void CheckMakeDialogPermission()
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
