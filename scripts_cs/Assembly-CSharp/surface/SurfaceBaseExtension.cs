using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using kairo.unity.surface;

namespace surface;

public static class SurfaceBaseExtension
{
	[CompilerGenerated]
	private sealed class _003CEnumerateComponents_003Ed__0 : IEnumerable<TouchComponent>, IEnumerable, IEnumerator<TouchComponent>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private TouchComponent _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private SurfaceBase source;

		public SurfaceBase _003C_003E3__source;

		private int _003Ci_003E5__2;

		TouchComponent IEnumerator<TouchComponent>.Current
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
		public _003CEnumerateComponents_003Ed__0(int _003C_003E1__state)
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
		IEnumerator<TouchComponent> IEnumerable<TouchComponent>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[IteratorStateMachine(typeof(_003CEnumerateComponents_003Ed__0))]
	public static IEnumerable<TouchComponent> EnumerateComponents(this SurfaceBase source)
	{
		return null;
	}
}
