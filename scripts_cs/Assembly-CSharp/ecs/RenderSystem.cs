using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class RenderSystem : BaseSystem, IInitSystem, ISystem, ILateUpdateSystem
{
	public const int UI_RENDER_DEPTH = 999999;

	public const int UI_INSIDE_ALPHA_DEPTH = 99999;

	private MapComponent map_;

	private int[] displayLayers_;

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
}
