using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class CullingSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private Subset subset_;

	private HashSet<Entity> entities_;

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}
}
