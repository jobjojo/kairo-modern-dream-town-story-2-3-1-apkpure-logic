using kairo.unity.ai.behaviortree;
using kairo.unity.ai.behaviortree.node.actions;
using kairo.unity.ecs;

namespace ai.behaviortree.actions;

public class SetFurniturePosition : ActionNode
{
	public int DataId { get; set; }

	public SetFurniturePosition()
	{
	}

	public SetFurniturePosition(int dataId)
	{
	}

	public override BehaviorNodeStatus Execute(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}
}
