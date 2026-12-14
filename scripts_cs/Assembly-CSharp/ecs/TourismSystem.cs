using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;
using system;

namespace ecs;

public class TourismSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IPausable
{
	private static readonly long[] NET_TOWN_APPER_HUMAN_FUKIDASHI_FLAGS;

	[NotSerialized]
	public List<object[]> tourCustomer_;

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

	public bool AppearTourismCustomer(int evnetSetting, Vector2D<int> apperPos = null, int wait = 0)
	{
		return false;
	}

	private bool LotCreateTourismCustomer(List<Entity> list, Vector2D<int> apperPos, int wait)
	{
		return false;
	}

	private bool LotCreateTourismCustomer(Entity buil)
	{
		return false;
	}

	public bool CreateTourismCustomer(bool rush = false)
	{
		return false;
	}

	private void _CreateTourismCustomer(List<Entity> buils, List<int> charaIds, int evDataId, Vector2D<int> apperPos)
	{
	}

	private void _CreateTourismCustomer(List<Entity> buils, GameNetwork.activeChara_t netdata, int evDataId, int charaNum, Vector2D<int> apperPos, int wait = 0)
	{
	}

	private void _CreateTourismCustomer(Entity buil, GameNetwork.activeChara_t netdata, int evDataId, int charaNum, Vector2D<int> apperPos, int wait = 0)
	{
	}

	private void _CreateTourismCustomer(Entity buil, int charaid, int evDataId, int charaNum, Vector2D<int> apperPos, int wait = 0)
	{
	}

	public void UpdateTourismCustomer()
	{
	}

	public void Pause(bool pauseStatus)
	{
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
