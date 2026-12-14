using System.Collections.Generic;

public static class IDictionaryExtension
{
	public static TValue GetValue<TKey, TValue>(this IDictionary<TKey, TValue> source, TKey key)
	{
		return default;
	}

	public static bool IsEmpty<TKey, TValue>(this IDictionary<TKey, TValue> source)
	{
		return false;
	}
}
