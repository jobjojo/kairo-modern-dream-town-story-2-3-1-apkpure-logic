using UnityEngine;

namespace ext.bsp;

public interface IBspObject
{
	bool GetBspRect(out Rect rect);

	BspKey GetBspKey();

	void SetBspKey(BspKey key);
}
