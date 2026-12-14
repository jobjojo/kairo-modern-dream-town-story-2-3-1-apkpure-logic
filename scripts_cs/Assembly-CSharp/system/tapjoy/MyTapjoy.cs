using system.tapjoy.ui;

namespace system.tapjoy;

public class MyTapjoy : Tapjoy
{
	public const int CONTENT_TYPE_OFFERWALL = 0;

	public const int CONTENT_TYPE_MOVIE = 1;

	private const string SDK_KEY = "SiQ7tj5oRN6HIaSkfl7-9gECtiwMSxBKf4TWT86LXCtSzCgvkSk-MaS1gGhk";

	private const string OFFEREALL_NAME = "GetFreeTicket";

	private const string MOVIEAD_NAME = "PlayAd";

	private const string FREEAD_NAME = "FreeAd";

	private const string AND_CPE_ENGAGEMENT_ID_JA = "4a9d1b88-4a09-4a66-83f0-453d29cdb7be";

	private const string AND_CPE_ENGAGEMENT_ID_EN = "2c5c34b8-bbaf-4b21-975a-ba48e2431629";

	private const string IOS_CPE_ENGAGEMENT_ID_JA = "93e248b3-c0fb-44cf-be78-0c8fb4db33ad";

	private const string IOS_CPE_ENGAGEMENT_ID_EN = "5c77ab74-7e73-4deb-b62c-a89cccd8d132";

	public MyTapjoy()
		: base(null, null, log: false)
	{
	}

	public new static MyTapjoy GetInstance()
	{
		return null;
	}

	public string GetEngagementID()
	{
		return null;
	}
}
