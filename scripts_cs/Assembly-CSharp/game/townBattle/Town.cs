namespace game.townBattle;

public class Town
{
	public const int MAX_BUILDINGS = 5;

	public const int TYPE_PLAYER = 0;

	public const int TYPE_RIVAL = 1;

	public int Type { get; private set; }

	public string Name { get; private set; }

	public int CharaDataId { get; private set; }

	public Building[] Buildings { get; private set; }

	public int CharaSebId { get; set; }

	public Town(int type, string townName, int charaImgId, Building[] buildings)
	{
	}

	public bool IsDefeated()
	{
		return false;
	}
}
