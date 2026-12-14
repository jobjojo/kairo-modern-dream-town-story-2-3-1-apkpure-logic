using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class RandomWalkSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private Subset subset_;

	private int frame_;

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

	public void Pause(bool pauseStatus)
	{
	}
}
