using java.lang;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class SeasonSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable, JRunnable
{
	private Subset subset_;

	private int loopCount_;

	public const int SEASON_SPRING = 0;

	public const int SEASON_SUMMER = 1;

	public const int SEASON_AUTUMN = 2;

	public const int SEASON_WINTER = 3;

	public const int SEASON_END = 4;

	public static readonly string[] SEASON_STRS;

	private static int currentSeasonResouce_;

	private int[] seasonChange;

	private JThread th_;

	private const int THREAD_STATE_NONE = 0;

	private const int THREAD_STATE_EXE = 1;

	private const int THREAD_STATE_FINISH = 2;

	private int threadState;

	private int changeWaitFrame_;

	private object LockObject_;

	public const int SEASON_RES_TYPE_CHIP = 0;

	public const int SEASON_RES_TYPE_NATURE = 1;

	public const int SEASON_RES_TYPE_BUILD = 2;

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

	public void Run()
	{
	}

	public void ChangeResourceManager(int season, int mode)
	{
	}

	public void ChangeResourceManagerExe(int season, bool sync = true)
	{
	}

	private void _ChangeResourceManagerExe(int season)
	{
	}

	public static int GetSeasonNum(int year, int month)
	{
		return 0;
	}

	public static int GetSeasonResource(int resType, int season)
	{
		return 0;
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool IsLoading()
	{
		return false;
	}

	public static int GetCurrentSeasonResource()
	{
		return 0;
	}

	public void Pause(bool pauseStatus)
	{
	}
}
