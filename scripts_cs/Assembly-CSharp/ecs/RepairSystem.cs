using form;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

public class RepairSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	private const int REPAIR_SKIPABLE_MIN_SECONDS = 60;

	[NotSerialized]
	private int loopCounter_;

	[NotSerialized]
	private SubForm dialog_;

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

	public bool FinishRepair(Entity entity)
	{
		return false;
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}

	public static long CalcRepairSeconds(int buildingRank)
	{
		return 0L;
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
