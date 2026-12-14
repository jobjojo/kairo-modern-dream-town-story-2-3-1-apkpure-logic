using System;
using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class BingoSystem : BaseSystem, IInitSystem, ISystem
{
	[NonSerialized]
	public bool[][] bingoComplete_;

	[Bytes(1, 2)]
	public bool[] bingoFind_;

	public const int ONE_BINGO_SHEET_COUNT = 16;

	public const int BINGO_LINE_COLUMN1 = 0;

	public const int BINGO_LINE_COLUMN2 = 1;

	public const int BINGO_LINE_COLUMN3 = 2;

	public const int BINGO_LINE_COLUMN4 = 3;

	public const int BINGO_LINE_ROW1 = 4;

	public const int BINGO_LINE_ROW2 = 5;

	public const int BINGO_LINE_ROW3 = 6;

	public const int BINGO_LINE_ROW4 = 7;

	public const int BINGO_LINE_CROSS1 = 8;

	public const int BINGO_LINE_CROSS2 = 9;

	public const int BINGO_LINE_COMPLETE = 10;

	public void Init(World world)
	{
	}

	public List<int[]> BingoCheckUpdate(int[][][] bingoSheet)
	{
		return null;
	}

	public bool[][] GetBingoSheet()
	{
		return null;
	}

	public int GetPageBingoCount(int page)
	{
		return 0;
	}

	public static JobData[] GetBingoJobList()
	{
		return null;
	}

	public bool Find(int jobId)
	{
		return false;
	}

	public bool IsFind(int jobId)
	{
		return false;
	}

	public void check()
	{
	}

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
