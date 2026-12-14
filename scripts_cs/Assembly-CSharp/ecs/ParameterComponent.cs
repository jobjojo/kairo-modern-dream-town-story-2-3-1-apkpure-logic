using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;
using parameter;

namespace ecs;

public class ParameterComponent : IComponent
{
	public ParamSet paramSet;

	public int count => 0;

	public Parameter this[int id] => null;

	public Dictionary<int, Parameter>.KeyCollection keys => null;

	public Dictionary<int, Parameter>.ValueCollection values => null;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
