using System.Collections.Generic;
using java.io;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;
using kairo.unity.util;

namespace ecs;

[NotSerialized]
public class BanSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable
{
	public struct banGameBorder_t
	{
		public SecureInt id;

		public SecureInt minuteTime;

		public SecureInt borderMoney;

		public SecureInt borderLimit;

		public SecureInt borderRank;
	}

	public struct banDaiaBorder_t
	{
		public SecureInt id;

		public SecureInt googleDisp;

		public SecureInt kairoDisp;

		public SecureInt tapjoyDisp;

		public SecureInt borderDaia;
	}

	public struct banLogList_t(int _id, int _playTime, int _money, int _point, int _townRank, int _dispGoogle, int _dispKairoClub, int _dispTapJoy, int _daia, long _now)
	{
		public int id = 0;

		public int playTime = 0;

		public int money = 0;

		public int point = 0;

		public int townRank = 0;

		public int dispGoogle = 0;

		public int dispKairoClub = 0;

		public int dispTapJoy = 0;

		public int daia = 0;

		public long nowDate = 0L;
	}

	private static SecureInt ban_;

	private static SecureInt sendBan_;

	public static readonly List<banGameBorder_t> banList;

	public static readonly List<banDaiaBorder_t> banList2;

	public static List<banLogList_t> banLog_;

	private int frame_;

	public static bool IsBan
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static bool IsSendBan
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public void Init(World world)
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	private void BanExe()
	{
	}

	private void AddBanLog(banLogList_t play)
	{
	}

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public static bool GetBanState()
	{
		return false;
	}

	public static void BanRelease()
	{
	}

	public static void SetSendBanFlag()
	{
	}

	public static byte[] SerializeBanLog()
	{
		return null;
	}

	public static void DeserializeBanLog(ByteArrayInputStream stream)
	{
	}
}
