using System.Collections.Generic;
using ecs;

namespace kairo.unity.ecs;

public static class CellComponentExtension
{
	public static bool HasChildren(this CellComponent cell)
	{
		return false;
	}

	public static Entity SearchChildImageIcon(this CellComponent cell, int res, int seb)
	{
		return null;
	}

	public static List<Entity> SearchChildImageIcons(this CellComponent cell, int res, int seb)
	{
		return null;
	}

	public static Entity SearchChildHasRail(this CellComponent cell)
	{
		return null;
	}

	public static Entity SearchChildHasMapChipOf(this CellComponent cell, int dataId)
	{
		return null;
	}

	public static Entity SearchChildHasNightMapChipOf(this CellComponent cell, int dataId)
	{
		return null;
	}

	public static Entity GetTopChild(this CellComponent cell)
	{
		return null;
	}

	public static Entity SearchChildHasMapChipTypeOf(this CellComponent cell, int[] types)
	{
		return null;
	}

	public static Entity SearchChildHasMapChipTypeOf(this CellComponent cell, int type)
	{
		return null;
	}

	public static Entity SearchChildHasMapChipTypeOf(this CellComponent cell, int type1, int type2, int type3, int type4, int type5, int type6, int type7, int type8, int type9)
	{
		return null;
	}
}
