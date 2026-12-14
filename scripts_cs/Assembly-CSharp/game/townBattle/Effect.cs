using System;
using ext.util;

namespace game.townBattle;

public class Effect
{
	public int Type { get; set; }

	public int X0 { get; set; }

	public int Y0 { get; set; }

	public int X1 { get; set; }

	public int Y1 { get; set; }

	public int X { get; set; }

	public int Y { get; set; }

	public int Value { get; set; }

	public int MaxFrame { get; set; }

	public int Frame { get; set; }

	public int SebId { get; set; }

	public int ImgId { get; set; }

	public int loopCount { get; set; }

	public int MaxLoopCount { get; set; }

	public int ActionFrame { get; set; }

	public int RenderMode { get; set; }

	public int Alpha { get; set; }

	public int Color { get; set; }

	public Rect ClipRect { get; set; }

	public int Scale { get; set; }

	public Action Action { get; set; }
}
