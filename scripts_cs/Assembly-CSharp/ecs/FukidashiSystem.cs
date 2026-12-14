using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class FukidashiSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	private static Balloon balloon_;

	private Subset subset_;

	static FukidashiSystem()
	{
	}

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

	public static void updateDispInfo(Entity e)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	public static void DrawFukidashi(Graphics g, string text, int x, int y, int color, int fontSize = -1, int space = 0)
	{
	}

	public Entity SearchFukidashi(Entity parent)
	{
		return null;
	}

	public void Pause(bool pauseStatus)
	{
	}
}
