using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class ButtonSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IDynamicDrawSystem
{
	private Subset subset_;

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

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawButtons(Graphics g, bool dynamic)
	{
	}

	private void DrawButton(Graphics g, ResourceManager res, int x, int y, int sebId, int frame, int scale = 100)
	{
	}

	private void OnTouchEvent(TouchEvent e)
	{
	}

	public static void DrawButton(Graphics g, int id, int x, int y, int resId, int sebId, int frame, int value, int anchor, bool dynamic, TouchOption option = null, int scale = 100)
	{
	}
}
