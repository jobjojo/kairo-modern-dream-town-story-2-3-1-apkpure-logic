using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class ItemCreateSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	[Bytes(8, 2)]
	public long[] itemCreate_;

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

	public int GetRestTime(int itmId)
	{
		return 0;
	}

	public void ExeItemCreate(int itmId)
	{
	}

	public bool IsCreating(int itmId)
	{
		return false;
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
