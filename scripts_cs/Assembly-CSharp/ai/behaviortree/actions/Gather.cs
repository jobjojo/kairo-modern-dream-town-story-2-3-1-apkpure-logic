using kairo.unity.ai.behaviortree;
using kairo.unity.ai.behaviortree.node.actions;
using kairo.unity.ecs;

namespace ai.behaviortree.actions;

public class Gather : ActionNode
{
	public override BehaviorNodeStatus OnStart(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}

	public override BehaviorNodeStatus Execute(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}
}
