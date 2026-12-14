using kairo.unity.ai.behaviortree;
using kairo.unity.ai.behaviortree.node.actions;
using kairo.unity.ecs;

namespace ai.behaviortree.actions;

public class SetHomePosition : ActionNode
{
	public override BehaviorNodeStatus Execute(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}
}
