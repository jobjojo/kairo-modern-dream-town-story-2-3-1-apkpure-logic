using System.Collections.Generic;
using ext.util;
using game;
using java.lang;
using java.util;
using kairo.unity.ecs;
using kairo.unity.form;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class GameForm : MyFormBase, JRunnable
{
	private delegate bool UpdateMethod();

	private delegate void DrawMethod(Graphics g);

	public const int MODE_NORMAL = 0;

	public const int MODE_NET_TOWN = 1;

	private static int gameMode_;

	public const int STATE_MAIN = 0;

	public const int STATE_BUILD = 1;

	public const int STATE_BUILD_ROAD = 2;

	public const int STATE_DESTRUCT = 3;

	public const int STATE_CATCH = 4;

	public const int STATE_REPLACE = 5;

	public const int STATE_NET_PLACE_SELECT = 6;

	public const int STATE_AREA_PROC = 7;

	public const int STATE_CAPTURE = 8;

	public const int STATE_CAPTURE_EXE = 9;

	public const int STATE_CAMERA_SCROLL = 10;

	public int state_;

	private static readonly int[][] softLabels_;

	public static int VIEW_X;

	public static int VIEW_Y;

	public static int VIEW_W;

	public static int VIEW_H;

	public int scale_;

	public int pinchScaleValue_;

	public const int PINCH_SACLE_PADDING = 40;

	public const int PINCH_SCALE_MIN_PRIORITY_DRAWING = 50;

	public const int PINCH_SCALE_MIN_PRIORITY_PERFORMANCE = 70;

	private bool isPinch_;

	private int pinchScaleFrame_;

	private const int PinchScaleHideFrame = 40;

	private int scaleMin_;

	private int zoomOutScale_;

	private static Offscreen offscreen_;

	private int updateStaticRenderCount_;

	private int oldWidth_;

	public bool isBuildTrack_;

	public int buildDownX_;

	public int buildDownY_;

	public bool buildLock_;

	public int touchBuildDragFrame_;

	public bool touchSkip_;

	public bool touchCursorRevision_;

	public int touchOffsetXi_;

	public int touchOffsetYi_;

	public const int CURSOR_HIDE_WAIT = 40;

	private int cursorPressCnt_;

	public int cursorHideWait_;

	private Entity catchHuman_;

	private Entity catchMapChip_;

	private bool catchHumanEnable_;

	private int catchFrame_;

	private int catchStartCursorX_;

	private int catchStartCursorY_;

	public int camX_;

	public int camY_;

	public int loopCounter_;

	private int frame_;

	private int frame2_;

	private int oldTime_;

	public int wait_;

	private int errFunc_;

	private int errLine_;

	private List<DelayForm> delayForms_;

	private List<int[]> stackEvents_;

	private BarGraph barGraph_;

	private bool continuityCheckEvent_;

	private Vector<UpdateMethod> updateMethods_;

	private Vector<DrawMethod> drawMethods_;

	public int lightAlpha_;

	public bool skipFrame_;

	private bool isFrontCut_;

	public World world_;

	private int createdHumansCount_;

	private int backScroll_;

	public const int BIRD_MAX_COUNT = 6;

	private Entity[] birds_;

	private Entity loginBonus_;

	private JThread th_;

	private const int THREAD_STATE_NONE = 0;

	private const int THREAD_STATE_LOAD_EXE = 1;

	private const int THREAD_STATE_CONNECT = 2;

	private const int THREAD_STATE_FINISH = 3;

	private int threadState;

	private static bool loadServerData_;

	public bool initFlag_;

	public static bool startEventConnect_;

	public static long lastLoadMapData_;

	public bool switchToNetGame_;

	public bool switchToMainGame_;

	private bool changeWorld_;

	public static int transNetTown_;

	public const int TRANS_NET_SELF = 1;

	public const int TRANS_NET_RECRUIT = 2;

	public const int TRANS_NET_HELPER = 3;

	private int bgmModeStep_;

	private Image.Format offscreenImageFormat_;

	private bool loaded_;

	private int loadingResourcesCount_;

	private static bool displayNews_;

	private static bool displayRanking_;

	private int captureStep_;

	private static bool booted_;

	public static bool enableTouchEvent_;

	private static int loadCnt_;

	private static int loadCntMax_;

	private int autoSaveDispTime_;

	private const int AUTO_SAVE_DISP_TIME = 5;

	private bool netTownBootError_;

	public const int PATCH_ID_EV4_REWARD = 0;

	public const int PATCH_ID_EMPTY_MAPCHIP = 1;

	public const int PATCH_ID_137_NEW_BUILDING = 2;

	public const int PATCH_ID_PVP_BUILDING_RESET = 3;

	public const int PATCH_ID_NEW_CHARA_RENAME = 4;

	public const int PATCH_ID_JOB_MASTER = 5;

	public const int PATCH_ID_JOB_MASTER2 = 6;

	public const int PATCH_ID_DEGREE_CHECK_ID = 7;

	public const int PATCH_DEGREE_CHECK_ID_UPDATE = 8;

	public const int PATCH_DEGREE_CHECK_ID_SARVER = 9;

	public const int PATCH_DEGREE_EXP_OVER_FIX = 10;

	public const int PATCH_PVP_TOWN_BATTLE_LAST_REWARD = 11;

	private int netTownShareBonusDelay_;

	private int netTownKairoPointDelay_;

	public static int netTownBootErrorInspectStep_;

	public static int netTownBootErrorMapId_;

	public static int netTownBootErrorEventId_;

	public static string netTownBootErrorMemberFriendIds_;

	private static int touchCnt;

	private int oldHour_;

	private bool oldActive_;

	private bool dragged_;

	internal Vector3D touchCameraSpeed_;

	internal Vector3D touchCameraDecimal_;

	internal Vector<int[]> touchCameraPoint_;

	internal bool touchDragCamera_;

	internal bool touchBuildDrag_;

	private int[] getScaleRange_tmp;

	private int[] getCellLocation_tmp;

	internal int[][] CHECK;

	private long nextTime_;

	private int fpsCount_;

	private int skipFps_;

	private int fpsAveFocus_;

	private int[] fpsAve_;

	private bool frameSkip_;

	private int aveFps_;

	private int skipCount_;

	private int frameSkipCount_;

	private int[] frameSkipList_;

	private bool captured_;

	private int oldDrawLevel_;

	private bool isCaptureFromShop_;

	private bool isSharing_;

	public static bool Blur
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool isLoaded => false;

	public static bool IsNetMode
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public static bool IsMainMode
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public override string ToString()
	{
		return null;
	}

	public GameForm(int mode, bool changeWorld)
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void StartLoadResources()
	{
	}

	private void LoadResource(object state)
	{
	}

	private void LoadEventMapResource()
	{
	}

	public bool MainInit()
	{
		return false;
	}

	public void Run()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public void SetCursor(int x, int y)
	{
	}

	private void ConnectionStart()
	{
	}

	private void RunConnection()
	{
	}

	private void SwitchToMainGame()
	{
	}

	private void SwitchToNetGame()
	{
	}

	public bool MoveCursor()
	{
		return false;
	}

	public bool MoveCursor(bool key)
	{
		return false;
	}

	public void SetCatchHuman(Entity human)
	{
	}

	public Entity GetCatchHuman()
	{
		return null;
	}

	public void SetCatchMapChip(Entity chip)
	{
	}

	public bool IsCatchingMapChip()
	{
		return false;
	}

	public void ProgressTime(int add, int frameCount)
	{
	}

	public void PlayBgm(bool loading = false)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public void DrawAutoSave(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void DrawOffscreen(Graphics g)
	{
	}

	private void DrawOverlayEffect(Graphics g)
	{
	}

	private void DrawCaptureButton(Graphics g)
	{
	}

	public void UpdateStaticRender(int count = 1)
	{
	}

	public bool IsUpdateStaticRender()
	{
		return false;
	}

	private void GetLayoutMethod(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public void SetRenderTextureFormat(Image.Format format)
	{
	}

	private bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public void ActiveForm()
	{
	}

	public bool CheckWeekRanking()
	{
		return false;
	}

	public void AddDelayForm(FormBase form, int delay = 0)
	{
	}

	public void AddStackEvent(int id)
	{
	}

	public void AddStackEvent(int id, int cameraPosXi, int cameraPosYi)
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

	private void DisposeOffscreen()
	{
	}

	public void ChangeState(int state)
	{
	}

	public bool DestructMode()
	{
		return false;
	}

	public bool ReplaceMode()
	{
		return false;
	}

	public bool NetSelectAreaMode()
	{
		return false;
	}

	public void StartAreaProductionMode()
	{
	}

	public void EndOpenProductionMode()
	{
	}

	private void PreChangeState()
	{
	}

	private void ChangedState()
	{
	}

	public void SetStateSoftLabel(int state)
	{
	}

	public int GetViewOffsetX()
	{
		return 0;
	}

	public int GetViewOffsetY()
	{
		return 0;
	}

	public void ResetOffscreen()
	{
	}

	public void InitOffscreen()
	{
	}

	public static bool StartConnect()
	{
		return false;
	}

	public void CreateLoginBonusBase()
	{
	}

	public void DeleteLoginBonusBase()
	{
	}

	public static void SetTouchEnable(bool val)
	{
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

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public override void OnTopForm()
	{
	}

	public void SetCameraPosition(int x, int y)
	{
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	private void SetScale(int scale)
	{
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	public void SetScaleMin(int scale)
	{
	}

	public void SetZoomOutScale(int scale)
	{
	}

	public int GetGameWidth()
	{
		return 0;
	}

	public int GetGameHeight()
	{
		return 0;
	}

	public static void SetLoadCount(int add, bool abs = false)
	{
	}

	public static void ResetLoadCount()
	{
	}

	public static int GetLoadCount()
	{
		return 0;
	}

	public void MailCheck()
	{
	}

	public void InitFpsBoost()
	{
	}

	public int GetFpsSkipNum()
	{
		return 0;
	}

	public bool CheckFpsBoost()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	private void DrawDebugInfo(Graphics g)
	{
	}

	private void DrawPinchScaleForDebug(Graphics g)
	{
	}

	private void DrawTownProjectDebug(Graphics g)
	{
	}

	public void CaptureMode(bool isFromShop, bool captureDirectly = false, bool sharing = true)
	{
	}

	private void FinishCapture()
	{
	}

	private bool IsCaptureState()
	{
		return false;
	}

	public override bool ProcessEvent(AppEvent evt)
	{
		return false;
	}

	public static void CheckLimitPointOrder()
	{
	}

	public void UpdateNotifyValue()
	{
	}

	public static void PatchUpdate(int patch)
	{
	}

	public void debugResetWorldExe()
	{
	}
}
