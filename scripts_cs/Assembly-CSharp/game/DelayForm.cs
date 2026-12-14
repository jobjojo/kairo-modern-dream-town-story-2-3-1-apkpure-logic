using kairo.unity.attribute;
using kairo.unity.form;

namespace game;

[NotSerialized]
public class DelayForm
{
	public FormBase Form;

	public int Delay;

	public DelayForm(FormBase form, int delay)
	{
	}
}
