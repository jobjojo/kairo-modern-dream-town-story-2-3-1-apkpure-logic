using kairo.unity.ai.behaviortree;
using kairo.unity.ai.behaviortree.node.actions;
using kairo.unity.ecs;

namespace ai.behaviortree.actions;

public class Pickup : ActionNode
{
	public string SubjectKey { get; set; }

	public Pickup()
	{
	}

	public Pickup(string subjectKey)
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
}
