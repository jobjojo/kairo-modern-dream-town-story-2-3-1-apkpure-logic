using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class EffectSystem : BaseSystem, IUpdateSystem, ISystem, IInitSystem, IDynamicDrawSystem, IDrawable, IPausable
{
	private Subset subset_;

	private static Vector2D<int> screenPos_;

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

	private void UpdateNormalEffect(Entity e)
	{
	}

	private void UpdateDamageNumEffect(Entity e)
	{
	}

	private void UpdateTimeEffect(Entity e)
	{
	}

	private void UpdatePointGet(Entity e)
	{
	}

	private void UpdateFrameDelete(Entity e)
	{
	}

	public bool NeedsDrawDynamic()
	{
		return false;
	}

	public void DrawDynamic(Graphics g)
	{
	}

	private void DrawNormalEffect(Graphics g, Entity e)
	{
	}

	private void DrawDamageNumEffect(Graphics g, Entity e)
	{
	}

	private void DrawTimeEffect(Graphics g, Entity e)
	{
	}

	public void DrawNumberEffect(Graphics g, Entity e)
	{
	}

	public void DrawYenNumberEffect(Graphics g, Entity e)
	{
	}

	public void DrawPointGet(Graphics g, Entity e)
	{
	}

	private void DrawStatusUp(Graphics g, Entity e)
	{
	}

	private void DrawJobPointUp(Graphics g, Entity e)
	{
	}

	private void DrawFavorability(Graphics g, Entity e)
	{
	}

	private void DrawEvoPointUp(Graphics g, Entity e)
	{
	}

	private void DrawWorking(Graphics g, Entity e)
	{
	}

	private void DrawTicketGauge(Graphics g, Entity e)
	{
	}

	private void DrawStudying(Graphics g, Entity e)
	{
	}

	private void DrawNetTicket(Graphics g, Entity e)
	{
	}

	private Vector2D<int> ToScreenPos(PositionComponent pos)
	{
		return null;
	}

	public void Pause(bool pauseStatus)
	{
	}
}
