using System;
using java.lang;
using kairo.unity.ad;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class BootForm : MyFormBase, JRunnable
{
	private const int STATE_BOOT = 0;

	private const int STATE_LOAD = 1;

	private const int STATE_REGIST = 2;

	private const int STATE_ERROR = 3;

	private const int STATE_FINISH = 4;

	private static readonly int[][] SOFT_LABELS;

	private const int RESLOAD_SEB_INDICATOR = 0;

	private const int RESLOAD_SEB_STR = 1;

	private int state_;

	private int frame_;

	private int loop_;

	private int loadMax_;

	private int loadCnt_;

	private byte[] regist_;

	private string error_;

	private long oldUpdateTime_;

	private JThread th_;

	private Exception e_;

	private ResourceManager resLoad_;

	private InterstitialAd interstitial_;

	private int adType_;

	private bool firstBoot_;

	private bool congestion_;

	private int congestionCnt_;

	private float realtime_;

	public BootForm()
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

	private void Load()
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	private void InitApp()
	{
	}

	public void Run()
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}
}
