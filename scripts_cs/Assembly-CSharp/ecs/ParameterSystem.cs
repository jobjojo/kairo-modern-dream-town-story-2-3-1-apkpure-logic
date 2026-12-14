using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class ParameterSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private Dictionary<int, ParameterComponent> parameters_;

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

	private void OnDropoff(Entity entity)
	{
	}
}
