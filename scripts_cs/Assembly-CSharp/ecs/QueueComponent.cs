using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class QueueComponent : IComponent
{
	[Bytes(1, 4)]
	public int targetType_;

	[Bytes(2, 4)]
	public int targetXi_;

	[Bytes(2, 4)]
	public int targetYi_;

	[Bytes(2, 4)]
	public int targetModelId_;

	[Bytes(2, 4)]
	public int queueModelId_;

	[Bytes(1, 4)]
	public int queueType_;

	[Bytes(2, 4)]
	public int queueXi_;

	[Bytes(2, 4)]
	public int queueYi_;

	[Bytes(1, 4)]
	public int queueDirection_;

	[Bytes(2, 4)]
	public int queueIndex_;

	public bool queueing_;

	[Bytes(2, 4)]
	public int queueWiatFrame_;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
