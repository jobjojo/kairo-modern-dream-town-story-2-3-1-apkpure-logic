using form;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ui;
using main;
using surface;

namespace kairo.unity.ecs;

[NotSerialized]
public abstract class BaseSystem
{
	protected static AppData apdat_;

	protected static Canvas canvas_;

	protected static FormManager formMan_;

	protected static GameView view_;

	protected static World world_;

	protected SystemManager systemManager_;

	private bool enabled_;

	private bool paused_;

	public int id { get; set; }

	public bool enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool paused
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	static BaseSystem()
	{
	}

	public static void SetWorld(World world)
	{
	}

	public virtual void OnEnabled()
	{
	}

	public virtual void OnDisabled()
	{
	}

	public virtual void Serialize(OutputStream stream)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}

	public virtual void SerializeExtra(OutputStream stream)
	{
	}

	public virtual void DeserializeExtra(InputStream stream)
	{
	}

	public virtual void OnBeforeSerialize()
	{
	}

	public virtual void OnSerialized()
	{
	}

	public virtual void OnBeforeDeserialize()
	{
	}

	public virtual void OnDeserialized()
	{
	}
}
