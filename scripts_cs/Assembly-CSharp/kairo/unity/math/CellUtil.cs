using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace kairo.unity.math;

public static class CellUtil
{
	[CompilerGenerated]
	private sealed class _003CGetRect_003Ed__1 : IEnumerable<Vector2D<int>>, IEnumerable, IEnumerator<Vector2D<int>>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Vector2D<int> _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private bool excludeCorner;

		public bool _003C_003E3__excludeCorner;

		private int width;

		public int _003C_003E3__width;

		private int height;

		public int _003C_003E3__height;

		private int xi;

		public int _003C_003E3__xi;

		private int yi;

		public int _003C_003E3__yi;

		private int _003Cdy_003E5__2;

		private int _003Cdx_003E5__3;

		Vector2D<int> IEnumerator<Vector2D<int>>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CGetRect_003Ed__1(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<Vector2D<int>> IEnumerable<Vector2D<int>>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static List<Vector2D<int>> GetRange(int xi, int yi, int width, int height, int dir = 2)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGetRect_003Ed__1))]
	public static IEnumerable<Vector2D<int>> GetRect(int xi, int yi, int width, int height, bool excludeCorner = false)
	{
		return null;
	}

	public static IEnumerable<Vector2D<int>[]> GetRange(int xi, int yi, int range)
	{
		return null;
	}

	private static void Visit4Cells(IList<Vector2D<int>[]> cells, int sx, int sy, int xi, int yi, int range)
	{
	}

	public static int MeasureManhattanDistance(int xi1, int yi1, int xi2, int yi2)
	{
		return 0;
	}
}
