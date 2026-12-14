using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class FollowSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	[NotSerialized]
	private Subset subset_;

	[NotSerialized]
	private List<Entity> removeList_;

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

	public static void InitTracks(Entity e)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
