using kairo.unity.attribute;
using kairo.unity.ecs;

namespace ecs;

[NotSerialized]
public class ButtonComponent : IComponent
{
	public int id;

	public int value;

	public bool dynamic;

	public bool autoDestroy;

	public int scale;

	public string text;

	public int textOffsetX;

	public int textOffsetY;

	public bool enable;
}
