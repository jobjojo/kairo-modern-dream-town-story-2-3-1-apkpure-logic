using System.Collections.Generic;
using UnityEngine.Purchasing;
using java.lang;
using system;
using system.billing.util;

namespace ext.billing.ui;

public abstract class BillingManagerBase : IStoreListener, JRunnable
{
	private enum PurchaseFlowState
	{
		None = 0,
		Run = 1,
		Cancel = 2,
		Complete = 3,
		Faild = 4
	}

	public enum RestoreFlowState
	{
		None = 0,
		Run = 1,
		Complete = 2,
		Faild = 3
	}

	public const int VERSION = 101;

	private static IStoreController m_StoreController;

	private static IExtensionProvider m_StoreExtensionProvider;

	private static List<Receipt> receipts_;

	private static KairoService ks_;

	public static string TICKET_PRODUCT;

	private static PurchaseFlowState purchaseFlowState_;

	private static Purchase ProcessPurchaseResult_;

	public static RestoreFlowState restoreFlowState_;

	public void OnInitializeFailed(InitializationFailureReason error)
	{
	}

	public void OnInitializeFailed(InitializationFailureReason error, string message)
	{
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product i, PurchaseFailureReason p)
	{
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
	}

	public void Run()
	{
	}

	public void Init(string[][] dat, string ticketProduct, string[] subscription)
	{
	}
}
