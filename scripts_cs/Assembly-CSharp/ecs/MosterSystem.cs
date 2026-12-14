using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class MosterSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private Subset subset_;

	private MapComponent map_;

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
}
