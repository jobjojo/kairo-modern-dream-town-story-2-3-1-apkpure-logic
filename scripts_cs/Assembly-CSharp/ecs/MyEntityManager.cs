using kairo.unity.ecs;

namespace ecs;

public class MyEntityManager : EntityManager
{
	public MyEntityManager(int componentTypesCount)
		: base(0)
	{
	}

	protected override Entity Create(int type, long id)
	{
		return null;
	}
}
