using System.Collections.Generic;
using ext.bsp;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class CellCullingSystem : BaseSystem, IInitSystem, ISystem, ILateUpdateSystem
{
	private const int BSP_WIDTH = 72;

	private const int BSP_HEIGHT = 45;

	private MapComponent map_;

	private Dictionary<int, List<Entity>> entities_;

	private BspMap<BspObject> bspMap_;

	public void Init(World world)
	{
	}

	public bool NeedsLateUpdate()
	{
		return false;
	}

	public void LateUpdate()
	{
	}

	private void AddCellEntity(Entity entity, int componentType, IComponent component)
	{
	}

	private void RemoveCellEntity(Entity entity, int componentType, IComponent component)
	{
	}

	private void ChangeCellEntity(Entity entity, int oldCellIndex)
	{
	}

	public void AddEntity(Entity entity, int xi, int yi)
	{
	}

	public int GetCellKey(CellComponent c)
	{
		return 0;
	}

	public int GetCellKey(int xi, int yi)
	{
		return 0;
	}

	public static int GetCellKey(MapComponent map, int xi, int yi)
	{
		return 0;
	}

	private void OnCellChange(Entity e, int oldCellIndex)
	{
	}

	private void UpdateBspObject(Entity e)
	{
	}
}
