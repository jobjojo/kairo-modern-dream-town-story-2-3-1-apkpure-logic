using java.io;

namespace system.friend.ui;

public class Message
{
	public int msgType_;

	public int seqId_;

	public int fromUserId_;

	public int fromFriendId_;

	public string commentId_;

	public string argValue_;

	public int itemId_;

	public int itemValue_;

	public string specialMessage_;

	public long reciveDate_;

	public string exValue_;

	public bool read_;

	public bool receiveItem_;

	public string targetName_;

	public string targetShopName_;

	public int characterId_;

	public const int MESSAGE_TYPE_USER = 1;

	public const int MESSAGE_TYPE_SYSTEM = 2;

	public const int MESSAGE_KEEP_MAX = 100;

	public const int COMMENT_MAX = 3;

	public const string NONE_MSG_ARG = "NONE";

	public const string DELIMITER = "&";

	public const string MY_PLAYER_NAME_TAG = "<myPlayerName>";

	public const string YOU_PLAYER_NAME_TAG = "<youPlayerName>";

	public const string MY_SHOP_NAME_TAG = "<myShopName>";

	public const string YOU_SHOP_NAME_TAG = "<youShopName>";

	public const string AREAID_NAME_ARG_TAG = "arn";

	public const string FEVERID_NAME_ARG_TAG = "fvn";

	public Message()
	{
	}

	public bool InjusticeCheck()
	{
		return false;
	}

	public Message(string datas)
	{
	}

	public static string createSubject(Message ms)
	{
		return null;
	}

	public static string createText(Message ms)
	{
		return null;
	}

	public static string _createText(Message ms, int comment_id, string arg)
	{
		return null;
	}

	public static string ReplaceMessageTag(Message ms, string text)
	{
		return null;
	}

	public static string ConvertArgText(string argStr)
	{
		return null;
	}

	public static void adjustExValue(Message ms)
	{
	}

	public static bool isItemAttachment(Message ms, ref bool alredyRecive)
	{
		return false;
	}

	public bool isSystemMessage()
	{
		return false;
	}

	public static int getGameCommentId(Message ms)
	{
		return 0;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream var_is)
	{
	}

	public static string CreateArgRescueEnd(int areaId, string sosId)
	{
		return null;
	}

	public static string CreateArgRescueRequest(int areaId)
	{
		return null;
	}

	public static string CreateArgFeverRequest(int areaId, int fvId)
	{
		return null;
	}

	public static string appendArgString(string[] str_arr)
	{
		return null;
	}

	public static string checkDelimiter(string str)
	{
		return null;
	}
}
