using java.io;
using kairo.unity.util;

namespace parameter;

public class Parameter : ISerializable
{
	private int id_;

	private int value_;

	private int minValue_;

	private int maxValue_;

	public int id => 0;

	public int value => 0;

	public int minValue => 0;

	public int maxValue => 0;

	public string name => null;

	public int rate => 0;

	public Parameter()
	{
	}

	public Parameter(int id, int value, int minValue, int maxValue)
	{
	}

	public int Add(int value)
	{
		return 0;
	}

	public int AddMaxValue(int value)
	{
		return 0;
	}

	public int AddValueAndMax(int value)
	{
		return 0;
	}

	public int Sub(int value)
	{
		return 0;
	}

	public int SubMaxValue(int value)
	{
		return 0;
	}

	public int SubValueAndMax(int value)
	{
		return 0;
	}

	public int Set(int value)
	{
		return 0;
	}

	public int SetMaxValue(int value, bool check = false)
	{
		return 0;
	}

	public int SetMinValue(int value, bool check = false)
	{
		return 0;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
