using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class VehicleSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	public const int VEHICLE_ON_OFF_TIME = 30;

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

	public void Pause(bool pauseStatus)
	{
	}

	public override void OnDeserialized()
	{
	}
}
