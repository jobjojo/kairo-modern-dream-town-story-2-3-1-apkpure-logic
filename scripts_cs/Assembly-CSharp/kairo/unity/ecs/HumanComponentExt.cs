using data;
using ecs;

namespace kairo.unity.ecs;

public static class HumanComponentExt
{
	public static CharaData GetChara(this HumanComponent human)
	{
		return null;
	}

	public static bool IsMarried(this HumanComponent human)
	{
		return false;
	}

	public static void ChangeState(this HumanComponent human, int state)
	{
	}

	public static void RemoveAllCommands(this HumanComponent human)
	{
	}

	public static void RemoveCommandAt(this HumanComponent human, int index)
	{
	}

	public static void RemoveCommand(this HumanComponent human, int scr)
	{
	}

	public static void AddCommand(this HumanComponent human, int[] command, bool first = false)
	{
	}

	public static void AddCommandFirst(this HumanComponent human, int[] command)
	{
	}

	public static void AddCommandLast(this HumanComponent human, int[] command)
	{
	}

	public static void InsertCommand(this HumanComponent human, int[] command, int index)
	{
	}

	public static void AddCommandMove(this HumanComponent human, int x, int y, int rapid = 0, bool first = false)
	{
	}

	public static void AddCommandMoveRoute(this HumanComponent human, int x, int y, int rapid = 0, bool first = false)
	{
	}

	public static void AddCommandRemove(this HumanComponent human, bool first = false)
	{
	}

	public static void AddCommandWait(this HumanComponent human, int wait, bool stopAnimation, bool first = false)
	{
	}

	public static void InsertCommandWait(this HumanComponent human, int wait, bool stopAnimation, int index)
	{
	}

	public static void AddCommandDir(this HumanComponent human, int dir, bool first = false)
	{
	}

	public static void AddCommandFukidashi(this HumanComponent human, int fukiId, int fukiTime = 20, bool first = false)
	{
	}

	public static void InsertCommandFukidashi(this HumanComponent human, int fukiId, int index, int fukiTime = 20)
	{
	}

	public static void AddCommandQueue(this HumanComponent human, int time)
	{
	}

	public static void AddCommandRotate(this HumanComponent human, int dir, bool first = false)
	{
	}

	public static void InsertCommandRotate(this HumanComponent human, int dir, int index)
	{
	}

	public static void AddCommandState(this HumanComponent human, int state)
	{
	}

	public static void AddCommandFlagOn(this HumanComponent human, int bits, bool first = false)
	{
	}

	public static void AddCommandFlagOff(this HumanComponent human, int bits, bool first = false)
	{
	}

	public static void AddCommandReturn(this HumanComponent human, int reason)
	{
	}

	public static void AddCommandAction(this HumanComponent human)
	{
	}

	public static void AddCommandReturnQueue(this HumanComponent human, bool first = false)
	{
	}

	public static void AddCommandLeave(this HumanComponent human, int comment = -1, int motion = -1, int time = 30, bool first = false)
	{
	}

	public static void AddCommandMotion(this HumanComponent human, int type, int maxFrame, bool first = false)
	{
	}

	public static void AddCommandReturnOneStep(this HumanComponent human, bool first = false)
	{
	}

	public static void AddCommandClear(this HumanComponent human, bool first = false)
	{
	}

	public static void ClearScript(this HumanComponent human)
	{
	}

	public static void AddCommandQueueRemove(this HumanComponent human, bool first = false)
	{
	}

	public static void AddCommandOnVehicle(this HumanComponent human, bool first = false)
	{
	}

	public static void AddCommandOffVehicle(this HumanComponent human, bool first = false)
	{
	}

	public static void AddCommandStandChatting(this HumanComponent human, int humanIdHigh, int humanIdLow, int frame, bool isFavorite, bool isCharmUp, bool isBalloon, bool first = false)
	{
	}

	public static void AddCommandAnimation(this HumanComponent human, int sebId, int oldSebId = -1, bool first = false)
	{
	}

	public static void AddCommandMeet(this HumanComponent human, int humanIdHigh, int humanIdLow, int x, int y, bool first = false)
	{
	}

	public static void AddCommandGoRendezvous(this HumanComponent human, bool first = false)
	{
	}

	public static bool CheckHome(this HumanComponent human)
	{
		return false;
	}

	public static bool isTourism(this HumanComponent human)
	{
		return false;
	}

	public static bool isNetAppaerBuildGoEnable(this HumanComponent human)
	{
		return false;
	}

	public static int DreamClearCount(this HumanComponent human)
	{
		return 0;
	}

	public static bool DreamCompleted(this HumanComponent human)
	{
		return false;
	}

	public static void ChangeHuman(this HumanComponent human, int id, int[] frontResIds = null, int[] frontImgIds = null, int[] backResIds = null, int[] backImgIds = null)
	{
	}

	public static string GetName(this HumanComponent human)
	{
		return null;
	}
}
