namespace system.lineup.ui;

public class LineupManager
{
	internal static LineupManager instance_;

	private string appliLinkUrl_;

	private LineupData[] lineupList_;

	private int[] showCount_;

	internal LineupData[] showLineups_;

	internal LineupManager()
	{
	}

	public static LineupManager GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public void Load(byte[] data)
	{
	}

	public byte[] Write()
	{
		return null;
	}

	private void LoadLineupList(byte[] data)
	{
	}

	public void Start(int num)
	{
	}

	public void UnloadImage()
	{
	}

	public bool CheckShowableLineup()
	{
		return false;
	}

	public LineupData[] GetShowableLineups()
	{
		return null;
	}

	private static void PutPreferences(string key, byte[] data)
	{
	}

	private static byte[] GetPreferences(string key)
	{
		return null;
	}

	private static bool ExistPreferences(string key)
	{
		return false;
	}
}
