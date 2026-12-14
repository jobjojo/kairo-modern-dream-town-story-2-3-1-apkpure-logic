using System.Collections.Generic;

namespace kairo.unity.ai.behaviortree;

public class Blackboard
{
	private readonly Dictionary<object, object> dictionary_;

	public object this[object key]
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public void Add(object key, object value)
	{
	}

	public bool Remove(object key)
	{
		return false;
	}

	public void Clear()
	{
	}

	public bool Contains(object key)
	{
		return false;
	}

	public T GetValue<T>(object key)
	{
		return default;
	}

	public int GetIntOrDefault(object key, int defaultValue)
	{
		return 0;
	}

	public bool GetBoolOrDefault(object key, bool defaultValue = false)
	{
		return false;
	}

	public object GetValue(object key)
	{
		return null;
	}

	public void SetValue(object key, object value)
	{
	}
}
