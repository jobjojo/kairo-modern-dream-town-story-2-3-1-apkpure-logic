using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

public class HumanComponent : IComponent
{
	[NotSerialized]
	public Queue<int[]> path;

	public List<int[]> scripts;

	[Bytes(2, 4)]
	public int dataId;

	[Bytes(1, 4)]
	public int state;

	public int flag;

	[Bytes(1, 4)]
	public int targetType_;

	[Bytes(2, 4)]
	public int targetXi_;

	[Bytes(2, 4)]
	public int targetYi_;

	[Bytes(2, 4)]
	public int targetModelId_;

	[Bytes(1, 1)]
	public int[] frontResIds;

	[Bytes(2, 1)]
	public int[] frontImgIds;

	[Bytes(1, 1)]
	public int[] backResIds;

	[Bytes(2, 1)]
	public int[] backImgIds;

	public Entity auraEffect_;

	[Bytes(1, 4)]
	public int returnQueue;

	[NotSerialized]
	public Vector2D<int> myHouse;

	[Bytes(2, 4)]
	public int actionCount_;

	public Entity relationHuman;

	[NotSerialized]
	public List<int> goneBuldingList;

	[Bytes(2, 4)]
	public int noneRoute;

	[Bytes(2, 4)]
	public int notReach;

	[Bytes(2, 4)]
	public int animalDataId;

	public Entity animalPet;

	[Bytes(2, 4)]
	public int vehicleId;

	[Bytes(2, 4)]
	public int reserveAnyVehicle;

	[Bytes(2, 4)]
	public int reserveRoadVehicle;

	[Bytes(2, 4)]
	public int haveTreasureId;

	public Entity engagement;

	[Bytes(2, 4)]
	public int challengeContest_;

	public bool[] dreamFinishPlaceStack;

	public int nowJobPoint;

	public Entity vehicle;

	[NotSerialized]
	public List<HumanSystem.BuildingInfo> rendezvousStack;

	[NotSerialized]
	public Entity masterEffect_;

	public List<int> haveVehicle;

	public const int REST_NO_ACTIVE = 1;

	public const int REST_MONEY = 2;

	public const int REST_AREA = 4;

	public const int REST_ALREADY = 8;

	public const int REST_NO_OFFICE = 16;

	[NotSerialized]
	public HashSet<Entity> houseEffectList_;

	[NotSerialized]
	public int activeCause_;

	[NotSerialized]
	public HashSet<int> netTownGoingArea_;

	[NotSerialized]
	public HashSet<long> outAreaBuild_;

	[NotSerialized]
	public List<Entity> activeTargetListCache_;

	[NotSerialized]
	public readonly Queue<HumanSystem.BuildingInfo> BuildingQueue;

	public static readonly int[][] CARRY_WALK_RES_IDS;

	public static readonly int[][] CARRY_WAIT_RES_IDS;

	[NotSerialized]
	public Dictionary<string, int> dearPoint_
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public List<int> getTreasureList
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public bool dreamFinishJob
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	public bool[] dreamFinishPlace
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public void On(int bit)
	{
	}

	public void Off(int bit)
	{
	}

	public bool Check(int bit)
	{
		return false;
	}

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
