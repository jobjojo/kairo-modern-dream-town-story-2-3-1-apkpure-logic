using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using kairo.unity.util;

namespace ecs;

public class FollowComponent : IComponent
{
	public struct Track(float x, float y, float z, int dir) : ISerializable
	{
		public Vector3 pos = default;

		public int dir = 0;

		public void Serialize(OutputStream stream)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	public const int MAX_TRACKS_NUM = 8;

	public Entity target;

	[NotSerialized]
	public Track[] tracks;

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
