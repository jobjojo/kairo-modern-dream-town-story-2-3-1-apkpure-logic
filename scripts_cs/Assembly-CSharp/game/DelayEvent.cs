using java.io;
using kairo.unity.attribute;

namespace game;

[NotSerialized]
public class DelayEvent
{
	public int line_;

	public int wait_;

	public int[][] script_;

	public int[] argi_;

	public DelayEvent()
	{
	}

	public DelayEvent(int[][] script, int line, int wait, int[] argi)
	{
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
