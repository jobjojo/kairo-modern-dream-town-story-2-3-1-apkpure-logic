using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class TrophyGetDrawSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	private int loopCounter_;

	private int prodctionFrame_;

	private List<int> stackProcTropy_;

	private const int PRODCTION_TIME = 100;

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

	public void CehckTrophyReceivable()
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw(Graphics g, int x, int y)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}

	public void AddAllTropiesToStackProcTrophy()
	{
	}
}
