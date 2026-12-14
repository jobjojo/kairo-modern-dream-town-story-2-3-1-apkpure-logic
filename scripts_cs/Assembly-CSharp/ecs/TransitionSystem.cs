using form;
using kairo.unity.attribute;
using kairo.unity.ecs;
using kairo.unity.ui;

namespace ecs;

[NotSerialized]
public class TransitionSystem : BaseSystem
{
	public delegate void DelegateFunction();

	public class TransitionForm : MyFormBase
	{
		private int frame_;

		private int maxFrame_;

		public int type_;

		public bool changeScene_;

		public int baseColor_;

		public int process_;

		public const int PROCESS_BEFORE = 0;

		public const int PROCESS_AFTER = 1;

		public DelegateFunction func_;

		public DelegateFunction finishFunc_;

		private const int CURTAIN_PRODUCION_TIME = 60;

		private const int FALL_PRODUCION_TIME = 80;

		private const int DIAGONAL_PRODUCION_TIME = 120;

		private const int CIRCLE_PRODUCION_TIME = 120;

		public override string ToString()
		{
			return null;
		}

		public TransitionForm()
			: base(0)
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

		public override void Draw(Graphics g)
		{
		}

		public bool UpdateProdcutin()
		{
			return false;
		}

		private void ExeFunction()
		{
		}

		public void DrawCurtain(Graphics g)
		{
		}

		public void DrawFall(Graphics g)
		{
		}

		public void DrawDiagonal(Graphics g)
		{
		}

		public void DrawCircle(Graphics g)
		{
		}

		public void DrawDiagonalRight(Graphics g)
		{
		}
	}

	public const int TRANSITION_CURTAIN = 1;

	public const int TRANSITION_FALL = 2;

	public const int TRANSITION_DIAGONAL = 3;

	public const int TRANSITION_CIRCLE = 4;

	public const int TRANSITION_DIAGONAL_R = 5;

	public bool NeedsDraw()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void Draw(Graphics g, int x, int y)
	{
	}

	public static void MakeTransition(int type, DelegateFunction func, bool changeScene = false, int baseColor = -16777216)
	{
	}

	public static void MakeTransition(int type, DelegateFunction func, DelegateFunction finishFunc, bool changeScene = false, int baseColor = -16777216)
	{
	}
}
