using System.Collections.Generic;
using ext.util;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

public class TrainSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private const int TRAIN_LENGTH = 24;

	private const int TRAINS_NUM = 3;

	private const int TRAIN_SPEED = 6;

	private const float TRAIN_ACCEL = 0.05f;

	private const float TRAIN_DECEL = 0.06f;

	private const int TRAIN_RESPAWN_INTERVAL_FRAME = 400;

	private const int STATION_DATA_ID = 134;

	[NotSerialized]
	private List<Entity> trains_;

	[NotSerialized]
	private List<int[]> respawnParams_;

	[NotSerialized]
	private Rect stationRect_;

	[NotSerialized]
	private int loopCounter_;

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void OnPlaceMapChips(List<Entity> entities)
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
