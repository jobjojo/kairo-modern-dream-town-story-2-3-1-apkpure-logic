using System.Collections.Generic;
using data;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class VehicleComponent : IComponent
{
	[Bytes(2, 4)]
	public int dataId;

	public List<int[]> scrMoveList;

	[NotSerialized]
	public HumanComponent getOnHuman;

	[NotSerialized]
	public PositionComponent getOnPosition;

	public Entity rider;

	public const int STATE_VEHICLE_ON = 0;

	public const int STATE_VEHICLE_OFF = 1;

	public const int STATE_VEHICLE_MOVE = 2;

	public const int STATE_VEHICLE_UP = 3;

	public const int STATE_VEHICLE_DOWN = 4;

	[Bytes(1, 4)]
	public int state;

	[Bytes(2, 4)]
	public int frame;

	public VehicleData data => null;

	public override void SerializeExtra(OutputStream stream)
	{
	}

	public override void DeserializeExtra(InputStream stream)
	{
	}

	public override void OnDeserialized()
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
