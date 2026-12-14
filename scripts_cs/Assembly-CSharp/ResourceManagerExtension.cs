using kairo.unity.surface;
using kairo.unity.ui;

public static class ResourceManagerExtension
{
	private class AnimationTransform
	{
		public int x;

		public int y;

		public int scaleX;

		public int scaleY;

		public int angle;
	}

	private static AnimationTransform animationTrans_;

	public static object Easing { get; private set; }

	public static void DrawScaledSeb(this ResourceManager source, Graphics g, int x, int y, int sebId, int scale)
	{
	}

	public static void DrawScaledSeb(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int scale)
	{
	}

	public static void DrawScaledSeb(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int layer, int scale, int imgId, int anchor = 17)
	{
	}

	public static int DrawNum(this ResourceManager source, Graphics g, long value, int x, int y, int seb, int anchor = 17, int padding = 0, int scale = 100, int animeFrame = -1, byte sign = 1)
	{
		return 0;
	}

	public static int DrawNum(this ResourceManager source, Graphics g, string value, int x, int y, int seb, int anchor = 17, int padding = 0, int scale = 100, int animeFrame = -1, byte sign = 1)
	{
		return 0;
	}

	public static void DrawRepeatSeb(this ResourceManager source, Graphics g, int sebId, int frame, int x, int y, int width, int height)
	{
	}

	public static void DrawRepeatImage(this ResourceManager source, Graphics g, Image img, int x, int y, int width, int height)
	{
	}

	public static void DrawRepeatImageW(this ResourceManager source, Graphics g, Image img, int x, int y, int width, int sy, int maxHeight)
	{
	}

	public static void DrawRepeatSebH(this ResourceManager source, Graphics g, int sebId, int x, int y, int height, int sx, int margin = 0)
	{
	}

	public static void DrawRepeatImageH(this ResourceManager source, Graphics g, int imgId, int x, int y, int height, int sx, int sy, int sw, int sh, int margin = 0)
	{
	}

	public static void DrawSebEx(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame = -1, int scale = 100, int anchor = 17)
	{
	}

	public static int DrawSebImg(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int imgId = -1, int layer = -1, int scale = 100, int anchor = 17)
	{
		return 0;
	}

	private static AnimationTransform UpdateImageAnimation(this ResourceManager source, int imgId)
	{
		return null;
	}

	private static AnimationTransform PopOut(int frame)
	{
		return null;
	}

	private static AnimationTransform SwingUpDown(int frame)
	{
		return null;
	}

	public static int[][] LoadImageAnimationInfos(this ResourceManager source)
	{
		return null;
	}

	public static void DrawTouchButton(this ResourceManager source, Graphics g, int id, int x, int y, int sebId, int frame, int value, int anchor = 17, bool dynamic = false, TouchOption option = null, int scale = 100, int touchAnchor = 17)
	{
	}

	public static short[] DrawButton(this ResourceManager source, Graphics g, int id, int x, int y, int sebId, int frame, int value, int anchor = 17, int scale = 100, int alignment = 34)
	{
		return null;
	}
}
