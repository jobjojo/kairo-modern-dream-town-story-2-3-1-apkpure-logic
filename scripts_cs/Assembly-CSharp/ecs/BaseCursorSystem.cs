using ext.util;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

[NotSerialized]
public abstract class BaseCursorSystem : BasePauseSystem, IInitSystem, ISystem
{
	protected Vector2D<int> cursorLocation { get; private set; }

	public virtual void Init(World world)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}

	protected virtual void OnCursorCellChange(Vector2D<int> oldLoc, Vector2D<int> newLoc)
	{
	}

	private void OnCameraTouch(Vector2D<int> pos)
	{
	}

	protected abstract Rect GetDragRect();
}
