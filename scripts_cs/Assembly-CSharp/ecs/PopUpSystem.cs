using System.Collections.Generic;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class PopUpSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem, IDrawSystem, IDrawable, IPausable
{
	private static List<object[]> stackDataList_;

	public const int DATA_STR_TEXT = 0;

	public const int DATA_INT_CHARA_ID = 1;

	public const int DATA_INT_SP_CHARA_ID = 2;

	public const int DATA_INT_FRAME = 3;

	public const int DATA_INT_END_TIME = 4;

	public const int DATA_INT_TALK_CHARA_ID = 5;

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

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public static bool ExsitPopup()
	{
		return false;
	}

	public static void DrawPopUp(Graphics g, string text, int charaId, int spCharaId, int charaframe, int animeFrame, int maxFrame, int talkCharaId)
	{
	}

	public static void DrawPopUpMessage(Graphics g, string text, int charaId, int spCharaId, int charaframe, int ofsY = 0, int talkCharaId = -1)
	{
	}

	public static void AddPopup(string text, int charaId = -1, int spCharaId = -1, int maxFrame = 80, int talkChara = -1)
	{
	}

	public static void InsertPopup(string text, int charaId = -1, int spCharaId = -1, int maxFrame = 80, int talkChara = -1)
	{
	}

	public static void RemovePopup()
	{
	}

	public void Pause(bool pauseStatus)
	{
	}

	public static void DrawComment(Graphics g, string text, int charaId, int charaframe, int ofsY = 0, string subText = "")
	{
	}

	public static void DrawTopAnnounce(Graphics g, string text)
	{
	}
}
