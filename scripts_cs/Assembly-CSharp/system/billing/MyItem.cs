using java.io;
using system.billing.ui;

namespace system.billing;

public class MyItem : BillingItem
{
	public bool CheckEnabled()
	{
		return false;
	}

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
