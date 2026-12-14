using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class AnimationSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private Subset subset_;

	private ResourceManager[] resourceManagers_;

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

	public void CheckResourceManagers()
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public static void SyscAnimationFrame(Entity eBase, Entity eTarget)
	{
	}
}
