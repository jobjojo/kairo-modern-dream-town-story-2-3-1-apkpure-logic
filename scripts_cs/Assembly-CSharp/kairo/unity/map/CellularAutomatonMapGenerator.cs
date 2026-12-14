using System;
using System.Collections.Generic;

namespace kairo.unity.map;

public class CellularAutomatonMapGenerator : BaseMapGenerator
{
	public struct chipSet
	{
		public int chip;

		public int group;

		public int build;

		public int x;

		public int y;

		public int dir;
	}

	private static readonly int[] RATES;

	private static Dictionary<string, chipSet> chipset_;

	public int[] SetChipSetData(int width, int height)
	{
		return null;
	}

	public override Map Generate(int width, int height, bool skipSavedData)
	{
		return null;
	}

	private int[][] CreateInitialStates(int width, int height, int margin, Func<int> func)
	{
		return null;
	}

	private int[][] CreateInitialStates(int[][] source, int sxi, int syi, int width, int height, int margin, Func<int, int> func)
	{
		return null;
	}

	private int[][] Simulate(int[][] initialStates, int sxi, int syi, int width, int height, int alive, int immutable, int itelation)
	{
		return null;
	}

	private void CopyStates(int[][] source, int[][] dest, int sxi, int syi, int width, int height)
	{
	}

	private static int GetState(int[][] states, int xi, int yi, int alive, int immutable)
	{
		return 0;
	}

	private static void AdjustState(int[][] states, int xi, int yi, int alive, int dead)
	{
	}

	private static bool CheckNeighborAll(int[][] states, int xi, int yi, Func<int, bool> predicate)
	{
		return false;
	}

	private static bool CheckNeighborAny(int[][] states, int xi, int yi, Func<int, bool> predicate)
	{
		return false;
	}

	private int[] getMapChipData(int dataId)
	{
		return null;
	}

	public void GenerateGroup()
	{
	}

	public void GenerateBuild(bool loaded)
	{
	}

	public static chipSet GetChipSetData(int x, int y)
	{
		return default;
	}
}
