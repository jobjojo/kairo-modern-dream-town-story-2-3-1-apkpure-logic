using form;
using kairo.unity.surface;
using kairo.unity.ui;

namespace surface;

public class GameFront : SurfaceBase
{
	public enum Fade
	{
		None = 0,
		In = 1,
		Out = 2
	}

	internal static GameFront instance_;

	internal IApplication app_;

	internal Canvas canvas_;

	internal TouchEffectManager effMan_;

	internal FormManager formMan_;

	public Fade fadeMode_;

	public int fadeFrame_;

	public int fadeLength_;

	private int frame_;

	private GameFront()
	{
	}

	public static GameFront GetInstance()
	{
		return null;
	}

	public void SetFade(Fade fade, int length)
	{
	}

	public override void RotateClear()
	{
	}

	protected override void OnTouchEvent(TouchEvent e)
	{
	}

	public override bool IsGameSurface()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}
}
