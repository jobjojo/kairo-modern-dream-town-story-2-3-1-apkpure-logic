using java.io;
using kairo.unity.util;

namespace kairo.unity.math;

public struct Vector3(float x, float y, float z) : ISerializable
{
	public static Vector3 zero;

	public float x = 0f;

	public float y = 0f;

	public float z = 0f;

	public float magnitude => 0f;

	public Vector3 normalized => default;

	public static Vector3 operator -(Vector3 a, Vector3 b)
	{
		return default;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
