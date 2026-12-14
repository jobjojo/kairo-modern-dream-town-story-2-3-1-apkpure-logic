using System.Collections.Generic;
using java.io;

namespace game;

public class BalanceRecord
{
	public Dictionary<BalanceRecordType, long> incomes_;

	public Dictionary<BalanceRecordType, long> expenses_;

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
