using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class IndustyStackSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private long[][] industyStackData_;

	public const int INDUSTY_KEY_TIME = 0;

	public const int INDUSTY_KEY_DATAID = 1;

	public const int INDUSTY_KEY_FAC1 = 2;

	public const int INDUSTY_KEY_FAC2 = 3;

	public const int INDUSTY_KEY_FAC3 = 4;

	public const int INDUSTY_KEY_EX_VAL = 5;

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

	public int GetRestTime(int num)
	{
		return 0;
	}

	public void AddIndustyStack(int num, long[] data)
	{
	}

	public bool FinishIndustyStack(int num)
	{
		return false;
	}

	public bool IsOpen(int num)
	{
		return false;
	}

	public bool IsSetting(int num)
	{
		return false;
	}

	public long[][] GetInsustyStack()
	{
		return null;
	}

	public long[] GetInsustyStack(int num)
	{
		return null;
	}

	public void SetEmpty(int num)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}
}
