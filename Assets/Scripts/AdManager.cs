
using UnityEngine;
using GoogleMobileAds.Api;

public class AdManager : MonoBehaviour
{
    private BannerView _bannerView;
    //private static InterstitialAd _interstitialAd;
    public static AdManager Instance;
    private void Awake()
    {
        Instance = this;
        MobileAds.Initialize(initStatus => { });
        RequestBanner();
    }
    
    private void RequestBanner()
    {
        string adUnitId = "ca-app-pub-8655665610583649/5266473424"; //work
                                                                    //"ca-app-pub-3940256099942544/6300978111"; //test

        _bannerView = new BannerView(adUnitId, AdSize.Banner, AdPosition.Top);
        AdRequest adRequest = new AdRequest();
        _bannerView.LoadAd(adRequest);
    }
    
}