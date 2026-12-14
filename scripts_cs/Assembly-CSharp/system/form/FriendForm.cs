using System.Collections.Generic;
using ext.util;
using form;
using java.lang;
using java.util;
using kairo.unity.form;
using kairo.unity.surface;
using kairo.unity.ui;
using news;
using system.friend.ui;

namespace system.form;

public class FriendForm : MyFormBase
{
	public static int FORMID_FRIEND;

	public static int TYPE_INPUT_NAME;

	public static int TYPE_RENAME;

	public static int TYPE_FRIEND_LIST;

	public static int TYPE_SEARCH;

	public static int TYPE_APPLY;

	public static int TYPE_APPLY_CONFIRM;

	public static int TYPE_APPROVE;

	public static int TYPE_APPROVE2;

	public static int TYPE_REFUSE;

	public static int TYPE_REFUSE2;

	public static int TYPE_ERROR_MSG;

	public static int TYPE_ABOUT_FRIEND;

	public static int TYPE_PLAY_BONUS1;

	public static int TYPE_PLAY_BONUS2;

	public static int TYPE_NEW_FRIEND_BONUS1;

	public static int TYPE_NEW_FRIEND_BONUS2;

	public static int TYPE_FRIEND_MESSAGE_LIST;

	public static int TYPE_FRIEND_MESSAGE;

	public static int TYPE_FRIEND_MSG_CREATE;

	public static int TYPE_FRIEND_MSG_PARTS;

	public static int TYPE_FRIEND_MSG_SEND_TO;

	public static int TYPE_NAME_AND_KIYAKU;

	public int type_;

	private static int[][] softLabels_;

	private static int PLAY_BONUS_END_FRAME;

	private static int PLAY_BONUS2_END_FRAME;

	private int frame_;

	private int select_;

	private int select2_;

	private int page_;

	private int value1_;

	private int loopCounter_;

	private FriendForm next_;

	private string text_;

	private string text2_;

	private TextLayout textLay_;

	private FriendData friendData_;

	public Friend friend_;

	internal ScrollList scrollList_;

	public Vector ary1_;

	public Vector ary2_;

	public Message message_;

	public int[] list1_;

	private static int FRIEND_LIST_MAX;

	private JThread th_;

	internal static int RESFRIEND_SEB_TRIAL;

	internal static int RESFRIEND_SEB_STUDENT;

	internal static int RESFRIEND_SEB_OBJ01;

	internal static int RESFRIEND_SEB_EXCLAMATION_MARK00;

	internal static int RESFRIEND_SEB_EFFECT00;

	internal static int RESFRIEND_SEB_FOUNDATION;

	internal static int RESFRIEND_SEB_JUMP_ASSIST00;

	internal static int RESFRIEND_SEB_JUMP_ASSIST01;

	internal static int RESFRIEND_SEB_TALK_ASSIST00D;

	internal static int RESFRIEND_SEB_TALK_ASSIST00R;

	internal static int RESFRIEND_SEB_TALK_ASSIST01D;

	internal static int RESFRIEND_SEB_TALK_ASSIST01R;

	internal static int RESFRIEND_SEB_CLAP_ASSIST00D;

	internal static int RESFRIEND_SEB_CLAP_ASSIST00R;

	internal static int RESFRIEND_SEB_CLAP_ASSIST01D;

	internal static int RESFRIEND_SEB_CLAP_ASSIST01R;

	internal static int RESFRIEND_SEB_TICKET;

	internal static int RESFRIEND_SEB_NUM_TICKET;

	internal static int RESFRIEND_SEB_GET;

	internal static ResourceManager resFriend_;

	private static Dictionary<int, long> lastMailSend_;

	private const int LIMIT_SEND_LIMIT_COUNT = 1;

	private const int LIMIT_SEND_LIMIT_TIME = 60;

	private NewsBanner newsBanner_;

	public static int COLOR_WHITE;

	public static int ColorBlack;

	public static int COLOR_RED;

	public static int COLOR_GREEN;

	public static int COLOR_BLUE;

	public static int COLOR_AQUA;

	private static int[] drawRandomFriend_result;

	public override string ToString()
	{
		return null;
	}

	public FriendForm()
		: base(0)
	{
	}

	public FriendForm(int type)
		: base(0)
	{
	}

	public static FriendForm MakeErrorMsgForm(string msg, string msg_sub)
	{
		return null;
	}

	internal static void LoadResource()
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private bool _update()
	{
		return false;
	}

	public bool UpdateNameInput()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public void _draw(Graphics g)
	{
	}

	private int GetMessageCharacterForFriend(int fromFriendId)
	{
		return 0;
	}

	private Friend GetMessageFriend(int fromFriendId)
	{
		return null;
	}

	private bool CheckEnableSendMail(int friendid)
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public static FriendForm MakeDetailMessageForm(Message msg)
	{
		return null;
	}

	public static FriendForm MakeCreateMe478ssageForm(Friend fr = null)
	{
		return null;
	}

	public static FriendForm MakeCreateMessageWordForm(int number)
	{
		return null;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public string AppendIdComma(string fid)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public void SetSoftLabel(int left, int right)
	{
	}

	public static void DrawLine(Graphics g, int x1, int y1, int x2, int y2, int color)
	{
	}

	public static void DrawDotLine(Graphics g, int x1, int y1, int x2, int y2, int color)
	{
	}

	public static void DrawRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void DrawRect2(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void DrawRect3(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void FillRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void FillRect2(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void FillRect3(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void FillRect4(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3, int color4)
	{
	}

	public static void FillRectShadow(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void DrawObi(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void DrawGradation(Graphics g, int dx, int dy, int sx, int sy, int w, int h, int sr, int sg, int sb, int dr, int dg, int db)
	{
	}

	public static void DrawBonusObi(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding, int anchor)
	{
	}

	public FormBase MakeErrorDialog()
	{
		return null;
	}

	public static FormBase MakeErrorDialog(string msg, string args)
	{
		return null;
	}

	public static int[] DrawRandomFriend(Graphics g, int center, int top)
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
