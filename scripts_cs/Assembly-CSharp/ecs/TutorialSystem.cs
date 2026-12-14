using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.surface;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class TutorialSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	private List<int> dispIdList_;

	private int loopCounter_;

	public const int TUTORIAL_POPUP_WIDTH = 240;

	public const int TUTORIAL_POPUP_HEIGHT = 20;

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

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void DrawTutorialPop(Graphics g, string text, int spCharaId, int tutorialId, int ofsY = 0)
	{
	}

	public static bool IsDisplayTutorial()
	{
		return false;
	}

	public void Pause(bool pauseStatus)
	{
	}

	private void OnButtonTouch(TouchEvent e)
	{
	}
}
