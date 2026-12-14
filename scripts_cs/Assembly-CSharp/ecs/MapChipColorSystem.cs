using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

[NotSerialized]
public class MapChipColorSystem : BaseSystem, IInitSystem, ISystem, ILateUpdateSystem
{
	private HashSet<Entity> coloredEntities_;

	private Subset subset_;

	private BaseSystem currentSystem_;

	private int oldTimeZoneColor_;

	private bool dirty_;

	private int forceUpdateFrame_;

	private int loopCounter_;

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

	public void SetMapChipColors(bool force)
	{
	}

	private void SetColor(IEnumerable<Entity> entities, int r, int g, int b, int a = 255)
	{
	}

	private void SetColor(Entity e, int r, int g, int b, int a = 255)
	{
	}

	public void ClearColoredEntities()
	{
	}

	public void OnSystemEnabled(BaseSystem system)
	{
	}

	public void OnSystemDisabled(BaseSystem system)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	private void OnCameraTouchDrag(Vector2D<int> pos)
	{
	}

	private void OnCameraTouchPinch(int scale)
	{
	}

	private void OnCameraTouchMove(int addX, int addY)
	{
	}

	private void OnScreenOrientate(int orientation)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void ForceUpdate(int frames = 1)
	{
	}
}
