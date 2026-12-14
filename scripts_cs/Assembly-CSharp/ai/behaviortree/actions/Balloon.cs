using kairo.unity.ai.behaviortree;
using kairo.unity.ai.behaviortree.node.actions;
using kairo.unity.ecs;

namespace ai.behaviortree.actions;

public class Balloon : ActionNode
{
	public int BalloonId { get; set; }

	public int MaxFrame { get; set; }

	public Balloon()
	{
	}

	public Balloon(int balloonId)
	{
	}

	public Balloon(int balloonId, int maxFrame)
	{
	}

	public override BehaviorNodeStatus Execute(Entity entity)
	{
		return BehaviorNodeStatus.Ready;
	}
}
