using System.Collections.Generic;
using form;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class ConstructionSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	private static Subset subset_;

	public const int BUILD_BASE_GROUND_ID = 17;

	public const int STEP_MAX = 5;

	public SubForm dialog_;

	private Entity crrent_;

	private int loopCounter_;

	private static int ranomChipNumber;

	private static List<int[]> ranomChipList;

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

	public void Pause(bool pauseStatus)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public static int GetConstructionChipId(int chipid)
	{
		return 0;
	}

	public static int GetRandomChipId(int id)
	{
		return 0;
	}

	public static int GetRandomChipFixId(int id)
	{
		return 0;
	}

	public HashSet<Entity> GetConstructionList()
	{
		return null;
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}

	public bool ConstructionTimeDone(int x, int y)
	{
		return false;
	}

	public void debugConstructionTime()
	{
	}

	public static int GetBuildNum(int buildId)
	{
		return 0;
	}
}
