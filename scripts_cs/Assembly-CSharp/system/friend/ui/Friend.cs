using java.io;
using kairo.unity.ecs;
using kairo.unity.util;

namespace system.friend.ui;

public class Friend
{
	public SecureString friendId_;

	public SecureString name_;

	public SecureInt state_;

	public SecureInt minute_;

	public SecureInt updated_;

	public SecureString townName_;

	public SecureInt rank_;

	public SecureInt learderId_;

	public SecureInt goldPass_;

	public SecureInt degreeRank_;

	private SecureInt landPriceId_;

	private SecureInt landPricePt_;

	public Entity entChara_;

	public const int STATE_APPLY = 1;

	public const int STATE_APPLY_WAIT = 2;

	public const int STATE_FRIEND = 3;

	public Friend()
	{
	}

	public Friend(string friendId, string name, int state, int minute, int updated)
	{
	}

	public Friend(string friendId, string name, int minute, int leaderid, int rank, int goldpass, int degreerank)
	{
	}

	public Friend(byte[] src)
	{
	}

	public Friend(string src)
	{
	}

	public Friend(string src, bool ext)
	{
	}

	public int GetLandPriceId()
	{
		return 0;
	}

	public int GetLandPricePt()
	{
		return 0;
	}

	private bool EnableLandPrice()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Serialize2(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Deserialize2(InputStream stream)
	{
	}

	public static void SerializeFriendCharacter(OutputStream baos, Entity myChara)
	{
	}

	public static Entity DeserializFriendCharacter(InputStream bais)
	{
		return null;
	}

	public static byte[] SerializeEntityCharacter(Entity myChara)
	{
		return null;
	}

	public static Entity DeserializeEntityCharacter(byte[] b_data)
	{
		return null;
	}
}
