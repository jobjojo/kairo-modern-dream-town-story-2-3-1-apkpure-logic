using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.math;

namespace ecs;

[NotSerialized]
public class CameraScrollSystem : BaseSystem, IInitSystem, ISystem, IUpdateSystem
{
	private Vector2D<int> olsCameraPos_;

	private Vector2D<int> targetPos_;

	private int scrollLength_;

	private int scrollFrame_;

	private static bool duringCamera_;

	public void Init(World world)
	{
	}

	public static bool IsScrollingCamera()
	{
		return false;
	}

	public void SetScrollCamera(int targetXi, int targetYi, int scrLen = -1)
	{
	}

	public void ResetScrollCamera()
	{
	}

	public bool NeedsUpdate(int frameCount)
	{
		return false;
	}

	public void Update(int frameCount)
	{
	}

	public bool ScrollCameraEasing(int xi, int yi, int frame, int length = 10)
	{
		return false;
	}

	public bool ScrollCamera(int xi, int yi, float speed = 25f)
	{
		return false;
	}
}
