using UnityEngine;
using kairo.unity.ecs;

namespace ext.bsp;

public class BspObject : IBspObject
{
	private BspKey key_;

	private Rect rect_;

	public Entity entity { get; private set; }

	public BspObject(Entity e)
	{
	}

	public BspObject(Entity entity, Rect rect)
	{
	}

	public BspKey GetBspKey()
	{
		return null;
	}

	public bool GetBspRect(out Rect rect)
	{
		rect = default;
		return false;
	}

	public void SetBspKey(BspKey key)
	{
	}

	public void UpdateRect(int x, int y, int width, int height)
	{
	}
}
