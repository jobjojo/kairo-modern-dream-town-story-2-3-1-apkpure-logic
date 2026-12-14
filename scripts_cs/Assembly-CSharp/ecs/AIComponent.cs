using java.io;
using kairo.unity.ai.behaviortree;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class AIComponent : IComponent
{
	[NotSerialized]
	public BehaviorTree behaviorTree;

	[NotSerialized]
	public Blackboard blackboard;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
