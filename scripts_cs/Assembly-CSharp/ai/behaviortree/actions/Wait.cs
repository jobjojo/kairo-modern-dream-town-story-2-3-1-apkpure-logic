using kairo.unity.ai.behaviortree;
using kairo.unity.ai.behaviortree.node.actions;
using kairo.unity.ecs;

namespace ai.behaviortree.actions;

public class Wait : ActionNode
{
	public int WaitTime { get; set; }

	public bool ChangeAnime { get; set; }

	public Wait()
	{
	}

	public Wait(int wait)
	{
	}

	public Wait(int wait, bool changeAnime)
	{
	}

	public override BehaviorNodeStatus OnStart(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	public override BehaviorNodeStatus Execute(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	public override string GetPropertiesText()
	{
		return null;
	}
}
