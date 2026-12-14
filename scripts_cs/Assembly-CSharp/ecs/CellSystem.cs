using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class CellSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private Subset subset_;

	private MapComponent map_;

	private List<Entity> cellChangedEntities_;

	public static bool AddChild(Entity parent, Entity child)
	{
		return false;
	}

	public static void DestroyChildren(Entity parent)
	{
	}

	public static bool DestroyChild(Entity parent, Entity child)
	{
		return false;
	}

	public static bool RemoveChild(Entity parent, Entity child)
	{
		return false;
	}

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
