using System.Collections.Generic;
using java.io;
using kairo.unity.ecs;

namespace ecs;

public class TerritoryComponent : IComponent
{
	public List<int> mapChipDataIds;

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
