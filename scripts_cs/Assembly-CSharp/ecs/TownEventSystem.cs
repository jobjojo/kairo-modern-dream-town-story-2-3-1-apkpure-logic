using System;
using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class TownEventSystem : BaseSystem, IInitSystem, ISystem
{
	[NonSerialized]
	private static int[] townProject_;

	public List<int[]> townProjectStack_;

	public const int TOWN_STACK_KEY_ID = 0;

	public const int TOWN_STACK_KEY_PERIOD = 1;

	public const int TOWN_STACK_KEY_EFF_VAL1 = 2;

	public const int TOWN_STACK_KEY_EFF_VAL2 = 3;

	public const int TOWN_STACK_KEY_EFF_VAL3 = 4;

	public void Init(World world)
	{
	}

	public bool CheckOpenTownProject(int dataId)
	{
		return false;
	}

	public int GetOpenTownProjectCount()
	{
		return 0;
	}

	public int[] GetTownProjectData(int dataId)
	{
		return null;
	}

	public bool HappenTownProject(int dataId)
	{
		return false;
	}

	public void UpdateTownProject(bool changeMonth = true)
	{
	}

	private void UpdateTownProjectStatus()
	{
	}

	public static int GetTownEventEffect(int effect)
	{
		return 0;
	}

	public static bool IsOpenTownProject()
	{
		return false;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
