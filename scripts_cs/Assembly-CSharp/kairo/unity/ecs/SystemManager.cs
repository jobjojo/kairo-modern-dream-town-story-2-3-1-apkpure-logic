using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using java.io;
using java.lang;
using kairo.unity.ui;

namespace kairo.unity.ecs;

public class SystemManager
{
	private class ThreadData
	{
		public JThread Thread;

		public int TimeIndex;
	}

	public delegate void SystemEventHandler(BaseSystem system);

	[CompilerGenerated]
	private SystemEventHandler m_OnSystemEnabled;

	[CompilerGenerated]
	private SystemEventHandler m_OnSystemDisabled;

	private List<BaseSystem> systems_;

	private List<IInitSystem> initSystems_;

	private List<IUpdateSystem> updateSystems_;

	private List<ILateUpdateSystem> lateUpdateSystems_;

	private List<IAsyncUpdateSystem> asyncUpdateSystems_;

	private List<IDrawSystem> drawSystems_;

	private List<IDynamicDrawSystem> dynamicDrawSystems_;

	private List<IPausable> pausableSystems_;

	private Dictionary<Type, BaseSystem> systemDictionary_;

	private Dictionary<Type, ThreadData> threadTable_;

	private int timeIndex_;

	private bool isRunningAsyncUpdate_;

	private static readonly object threadTableLock_;

	private Exception threadError_;

	private List<string> systemNames_;

	public List<string> processTimeStrs_;

	private Stopwatch stopwatch_;

	public int Count => 0;

	public event SystemEventHandler OnSystemEnabled
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public event SystemEventHandler OnSystemDisabled
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void Add(BaseSystem system)
	{
	}

	public void AddSystems(params BaseSystem[] systems)
	{
	}

	public void Init(World world, ref int loadCnt)
	{
	}

	public void StartAsyncUpdate()
	{
	}

	public void StopAsyncUpdate()
	{
	}

	public void Update(int frameCount)
	{
	}

	public void LateUpdate()
	{
	}

	public void Draw(Graphics g)
	{
	}

	public void DynamicDraw(Graphics g)
	{
	}

	private void Draw<T>(Graphics g, List<T> systems, Action<T> Draw) where T : IDrawable
	{
	}

	public BaseSystem GetSystem(int index)
	{
		return null;
	}

	public void EnableSystem<T>() where T : BaseSystem
	{
	}

	public void EnableSystem(params Type[] systemType)
	{
	}

	public void DisableSystem<T>() where T : BaseSystem
	{
	}

	public void DisableSystem(params Type[] systemType)
	{
	}

	public T GetSystem<T>() where T : BaseSystem
	{
		return null;
	}

	public BaseSystem GetSystem(Type systemType)
	{
		return null;
	}

	public bool HasSystem(Type systemType)
	{
		return false;
	}

	public void PauseSystems(bool pauseStatus)
	{
	}

	private int IndexOf(ISystem system)
	{
		return 0;
	}

	private string GetSystemName(ISystem system)
	{
		return null;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
