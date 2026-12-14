using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class AstarVisualizeSystem : BaseSystem, IDynamicDrawSystem, IDrawable
{
	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public override void OnEnabled()
	{
	}

	public override void OnDisabled()
	{
	}
}
