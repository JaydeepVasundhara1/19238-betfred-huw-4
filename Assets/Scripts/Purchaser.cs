
using System;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Purchaser : MonoBehaviour
	//, IStoreListener

{
	private static IStoreController m_StoreController;

	private static IExtensionProvider m_StoreExtensionProvider;

	private static string kRemoveAdsAndExtraLevelsID = "removeadsandextralevels";

	public static string kProductIDNonConsumable = "nonconsumable";

	public static string kProductIDSubscription = "subscription";

	private static string kProductNameAppleSubscription = "com.unity3d.subscription.new";

	private static string kProductNameGooglePlaySubscription = "com.atikagames.plumber";

	private void Start()
	{
		if (m_StoreController == null)
		{
			InitializePurchasing();
		}
        PlayerPrefs.SetInt("BoughtRemoveAdsAndExtraLevels", 1);

    }

	public void InitializePurchasing()
	{
		if (!IsInitialized())
		{
			ConfigurationBuilder configurationBuilder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
			configurationBuilder.AddProduct(kRemoveAdsAndExtraLevelsID, ProductType.NonConsumable);
			//UnityPurchasing.Initialize(this, configurationBuilder);
		}
	}

	private bool IsInitialized()
	{
		return m_StoreController != null && m_StoreExtensionProvider != null;
	}

	public void BuyRemoveAdsAndExtraLevels()
	{
		BuyProductID(kRemoveAdsAndExtraLevelsID);
	}

	public void BuyNonConsumable()
	{
		BuyProductID(kProductIDNonConsumable);
	}

	public void BuySubscription()
	{
		BuyProductID(kProductIDSubscription);
	}

	private void BuyProductID(string productId)
	{
		if (IsInitialized())
		{
			Product product = m_StoreController.products.WithID(productId);
			if (product != null && product.availableToPurchase)
			{
				UnityEngine.Debug.Log($"Purchasing product asychronously: '{product.definition.id}'");
				m_StoreController.InitiatePurchase(product);
			}
			else
			{
				UnityEngine.Debug.Log("BuyProductID: FAIL. Not purchasing product, either is not found or is not available for purchase");
			}
		}
		else
		{
			UnityEngine.Debug.Log("BuyProductID FAIL. Not initialized.");
		}
	}

	public void RestorePurchases()
	{
		if (!IsInitialized())
		{
			UnityEngine.Debug.Log("RestorePurchases FAIL. Not initialized.");
		}
		else if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXPlayer)
		{
			UnityEngine.Debug.Log("RestorePurchases started ...");
			IAppleExtensions extension = m_StoreExtensionProvider.GetExtension<IAppleExtensions>();
			extension.RestoreTransactions(delegate(bool result)
			{
				UnityEngine.Debug.Log("RestorePurchases continuing: " + result + ". If no further messages, no purchases available to restore.");
			});
		}
		else
		{
			UnityEngine.Debug.Log("RestorePurchases FAIL. Not supported on this platform. Current = " + Application.platform);
		}
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		UnityEngine.Debug.Log("OnInitialized: PASS");
		m_StoreController = controller;
		m_StoreExtensionProvider = extensions;
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
		UnityEngine.Debug.Log("OnInitializeFailed InitializationFailureReason:" + error);
	}

	public static bool HasRemovedAds()
	{
		return PlayerPrefs.GetInt("BoughtRemoveAdsAndExtraLevels", 0) == 1;
	}

	public static bool HasExtraLevels()
	{
		return PlayerPrefs.GetInt("BoughtRemoveAdsAndExtraLevels", 0) == 1;
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
	{
		if (string.Equals(args.purchasedProduct.definition.id, kRemoveAdsAndExtraLevelsID, StringComparison.Ordinal))
		{
			UnityEngine.Debug.Log($"ProcessPurchase: PASS. Product: '{args.purchasedProduct.definition.id}'");
			//FirebaseAnalytics.LogEvent("purchase_removeadsandextralevels", "ok", 1.0);
			PlayerPrefs.SetInt("BoughtRemoveAdsAndExtraLevels", 1);
			Transform transform = Neiko.LoadUI("ThankBuyDialog");
			transform.Find("Ok").GetComponent<Button>().onClick.AddListener(delegate
			{
				CameraScene.ChangeScene(SceneManager.GetActiveScene().name);
			});
		}
		else
		{
			UnityEngine.Debug.Log($"ProcessPurchase: FAIL. Unrecognized product: '{args.purchasedProduct.definition.id}'");
			//FirebaseAnalytics.LogEvent("failedpurchase_removeadsandextralevels", "ok", 1.0);
		}
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
	{
		//FirebaseAnalytics.LogEvent("failedpurchase2_removeadsandextralevels", "ok", 1.0);
		UnityEngine.Debug.Log($"OnPurchaseFailed: FAIL. Product: '{product.definition.storeSpecificId}', PurchaseFailureReason: {failureReason}");
	}
}
