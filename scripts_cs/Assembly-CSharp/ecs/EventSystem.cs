using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class EventSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private const int EVENT_CHECK_EVERY_FRAME = 0;

	private const int EVENT_CHECK_AFTER_BUILD = 1;

	private const int EVENT_CHECK_AFTER_HUMAN_MOVE = 2;

	private const int EVENT_CHECK_AFTER_JOB_CHANGE = 3;

	private const int EVENT_CHECK_END = 4;

	private List<int>[] checkingEventIds_;

	private int loopCounter_;

	public int[][] executableEventIds { get; private set; }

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

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnReplaceMapChips(List<Entity> entities)
	{
	}

	private void OnAddHuman(Entity entity)
	{
	}

	private void OnJobChange(Entity entity)
	{
	}

	private void CheckEvents(int checkType, bool allCeck)
	{
	}

	private bool CheckEvent(int id, bool allCheck)
	{
		return false;
	}
}
