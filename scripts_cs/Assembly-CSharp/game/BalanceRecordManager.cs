using System.Collections.Generic;

namespace game;

public class BalanceRecordManager
{
	private static BalanceRecordManager instance_;

	private Dictionary<BalanceRecordPeriod, BalanceRecord> balanceRecords_;

	private int[] profits_;

	static BalanceRecordManager()
	{
	}

	private BalanceRecordManager()
	{
	}

	public static BalanceRecordManager GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public void AddIncome(BalanceRecordPeriod period, BalanceRecordType type, long income)
	{
	}

	public long GetIncome(BalanceRecordPeriod period, BalanceRecordType type)
	{
		return 0L;
	}

	public void ResetIncome(BalanceRecordPeriod period)
	{
	}

	public long ComputeIncomeSubtotal(BalanceRecordPeriod period)
	{
		return 0L;
	}

	public void AddExpense(BalanceRecordPeriod period, BalanceRecordType type, long expense)
	{
	}

	public long GetExpense(BalanceRecordPeriod period, BalanceRecordType type)
	{
		return 0L;
	}

	public void ResetExpense(BalanceRecordPeriod period)
	{
	}

	public long ComputeExpenseSubtotal(BalanceRecordPeriod period)
	{
		return 0L;
	}

	public long ComputeTotal(BalanceRecordPeriod period)
	{
		return 0L;
	}

	public void RecordProfit(int month)
	{
	}

	public int GetProfit(int month)
	{
		return 0;
	}

	public void ResetProfits()
	{
	}

	public byte[] Serialize()
	{
		return null;
	}

	public void Deserialize(byte[] data)
	{
	}
}
