namespace kairo.unity.ecs;

public abstract class EntityLite : Entity
{
	internal EntityLite(long id, EntityManager entityManager)
		: base(0L, null)
	{
	}

	internal EntityLite(EntityManager entityManager)
		: base(0L, null)
	{
	}

	protected abstract bool SetComponent(int componentType, IComponent component);
}
