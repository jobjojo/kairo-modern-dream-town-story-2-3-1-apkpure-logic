using ext.util;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class StageSelectForm : MyFormBase
{
	private delegate void ScrollListElementRenderMethod(Graphics g, int index, int x, int y);

	private const int STATE_SELECTING = 0;

	private const int STATE_LOADING = 1;

	private int state_;

	private int select_;

	private int scrollValue_;

	private int frame_;

	private ScrollList scrollList_;

	private static bool transition;

	private ScrollListElementRenderMethod ScrollListElementRender;

	public override string ToString()
	{
		return null;
	}

	public StageSelectForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void DrawScrollingBg(Graphics g)
	{
	}

	private void DrawStage(Graphics g, int index, int x, int y)
	{
	}

	private void DrawScrollList(Graphics g, int x, int y)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override void OnOrientationChange()
	{
	}
}
