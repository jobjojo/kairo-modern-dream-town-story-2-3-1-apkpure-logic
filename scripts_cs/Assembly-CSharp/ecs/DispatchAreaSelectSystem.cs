using ext.util;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class DispatchAreaSelectSystem : BaseCursorSystem, IUpdateSystem, ISystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	public const int DISPATCH_AREA_RANGE = 5;

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	private void DrawButton(int cx, int cy)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawDispatchArea(Graphics g, int cx, int cy)
	{
	}

	private void DrawExplainBox(Graphics g, int cx, int cy)
	{
	}

	private bool CheckDispatch()
	{
		return false;
	}

	protected override Rect GetDragRect()
	{
		return null;
	}
}
