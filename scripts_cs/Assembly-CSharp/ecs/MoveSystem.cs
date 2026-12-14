using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class MoveSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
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

	public void Pause(bool pauseStatus)
	{
	}

	public static bool Move(Entity ent, float x, float y, float rapid = -1f)
	{
		return false;
	}

	public static bool MoveBase(Entity ent, float x, float y, float rapid)
	{
		return false;
	}

	public static float GetMoveSpeed()
	{
		return 0f;
	}
}
