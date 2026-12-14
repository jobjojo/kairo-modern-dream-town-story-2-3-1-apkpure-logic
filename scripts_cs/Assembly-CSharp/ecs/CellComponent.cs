using System.Collections.Generic;
using ext.bsp;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class CellComponent : IComponent
{
	[Bytes(2, 4)]
	public int xi;

	[Bytes(2, 4)]
	public int yi;

	public Entity parent;

	public List<Entity> children;

	[NotSerialized]
	public BspObject bspObject;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
