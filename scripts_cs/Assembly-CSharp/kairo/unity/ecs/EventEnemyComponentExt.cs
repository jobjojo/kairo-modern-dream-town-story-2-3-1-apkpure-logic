using data;
using ecs;

namespace kairo.unity.ecs;

public static class EventEnemyComponentExt
{
	public static bool ActionNumOver(this EventEnemyComponent eventEnemy)
	{
		return false;
	}

	public static bool CollisionOver(this EventEnemyComponent eventEnemy)
	{
		return false;
	}

	public static EventMapObstructData GetChara(this EventEnemyComponent eventEnemy)
	{
		return null;
	}

	public static void ChangeState(this EventEnemyComponent eventEnemy, int state)
	{
	}

	public static void RemoveAllCommands(this EventEnemyComponent eventEnemy)
	{
	}

	public static void RemoveCommandAt(this EventEnemyComponent eventEnemy, int index)
	{
	}

	public static void RemoveCommand(this EventEnemyComponent eventEnemy, int scr)
	{
	}

	public static void AddCommand(this EventEnemyComponent eventEnemy, int[] command, bool first = false)
	{
	}

	public static void AddCommandFirst(this EventEnemyComponent eventEnemy, int[] command)
	{
	}

	public static void AddCommandLast(this EventEnemyComponent eventEnemy, int[] command)
	{
	}

	public static void InsertCommand(this EventEnemyComponent eventEnemy, int[] command, int index)
	{
	}

	public static void AddCommandMove(this EventEnemyComponent eventEnemy, int x, int y, int rapid = 0, bool first = false)
	{
	}

	public static void AddCommandMoveRoute(this EventEnemyComponent eventEnemy, int x, int y, int rapid = 0, bool first = false)
	{
	}

	public static void AddCommandRemove(this EventEnemyComponent eventEnemy, bool first = false)
	{
	}

	public static void AddCommandWait(this EventEnemyComponent eventEnemy, int wait, bool stopAnimation, bool first = false)
	{
	}

	public static void InsertCommandWait(this EventEnemyComponent eventEnemy, int wait, bool stopAnimation, int index)
	{
	}

	public static void AddCommandDir(this EventEnemyComponent eventEnemy, int dir, bool first = false)
	{
	}

	public static void AddCommandFukidashi(this EventEnemyComponent eventEnemy, int fukiId, int fukiTime = 20, bool first = false)
	{
	}

	public static void InsertCommandFukidashi(this EventEnemyComponent eventEnemy, int fukiId, int index, int fukiTime = 20)
	{
	}

	public static void AddCommandRotate(this EventEnemyComponent eventEnemy, int dir, bool first = false)
	{
	}

	public static void InsertCommandRotate(this EventEnemyComponent eventEnemy, int dir, int index)
	{
	}

	public static void AddCommandState(this EventEnemyComponent eventEnemy, int state)
	{
	}

	public static void AddCommandFlagOn(this EventEnemyComponent eventEnemy, int bits, bool first = false)
	{
	}

	public static void AddCommandFlagOff(this EventEnemyComponent eventEnemy, int bits, bool first = false)
	{
	}

	public static void AddCommandReturn(this EventEnemyComponent eventEnemy, int reason)
	{
	}

	public static void AddCommandAction(this EventEnemyComponent eventEnemy)
	{
	}

	public static void AddCommandMotion(this EventEnemyComponent eventEnemy, int type, int maxFrame, bool first = false)
	{
	}

	public static void AddCommandClear(this EventEnemyComponent eventEnemy, bool first = false)
	{
	}

	public static bool HaveMyHome(this EventEnemyComponent eventEnemy)
	{
		return false;
	}
}
