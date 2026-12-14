using kairo.unity.ai.behaviortree;
using kairo.unity.ai.behaviortree.node.actions;
using kairo.unity.ecs;

namespace ai.behaviortree.actions;

public class SelectRandomPositionRadius : ActionNode
{
	public int Radius { get; set; }

	public SelectRandomPositionRadius()
	{
	}

	public SelectRandomPositionRadius(int radius)
	{
	}

	public override BehaviorNodeStatus Execute(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}
}
