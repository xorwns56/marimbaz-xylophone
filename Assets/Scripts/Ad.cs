using UnityEngine;
using GoogleMobileAds.Api;
using UnityEngine.Events;

public class Ad : MonoBehaviour
{
    public enum RewardedAdState
    {
        NotLoaded,
        Loaded,
        Loading
    }
    private RewardedAd rewardedAd;
    private RewardedAdState rewardedAdState;
    private InterstitialAd interstitialAd;
    private string rewardedAdUnitId = "ca-app-pub-3940256099942544/5224354917"; //테스트용광고ID
    private string interstitialAdUnitId = "ca-app-pub-3940256099942544/1033173712";

    public static Ad Instance;
    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        MobileAds.Initialize(initStatus => { });
        CreateAndLoadRewardedAd();
        CreateAndLoadInterstitialAd();
    }

    private void CreateAndLoadRewardedAd()
    {
        rewardedAdState = RewardedAdState.Loading;
        rewardedAd = new RewardedAd(rewardedAdUnitId);
        rewardedAd.OnAdClosed += (sender, args) => { CreateAndLoadRewardedAd(); };
        rewardedAd.OnAdFailedToLoad += (sender, args) => { rewardedAd = null; rewardedAdState = RewardedAdState.NotLoaded; };
        rewardedAd.OnAdFailedToShow += (sender, args) => { rewardedAd = null; rewardedAdState = RewardedAdState.NotLoaded; };
        rewardedAd.OnAdLoaded += (sender, args) => { rewardedAdState = RewardedAdState.Loaded; };
        AdRequest request = new AdRequest.Builder().Build();
        rewardedAd.LoadAd(request);
    }

    public RewardedAdState GetRewardedAdState()
    {
        return rewardedAdState;
    }

    public void ShowRewardedAd(UnityAction onUserEarnedRewardAction)
    {
        if (rewardedAdState == RewardedAdState.Loading) return;
        else if (rewardedAdState == RewardedAdState.NotLoaded)
        {
            CreateAndLoadRewardedAd();
            return;
        }
        rewardedAd.OnUserEarnedReward += (sender, args) => { onUserEarnedRewardAction(); };
        rewardedAd.Show();
    }

    private void CreateAndLoadInterstitialAd()
    {
        interstitialAd = new InterstitialAd(interstitialAdUnitId);
        interstitialAd.OnAdClosed += (sender, args) => { interstitialAd.Destroy(); CreateAndLoadInterstitialAd(); };
        interstitialAd.OnAdFailedToLoad += (sender, args) => { interstitialAd.Destroy(); interstitialAd = null; };
        AdRequest request = new AdRequest.Builder().Build();
        interstitialAd.LoadAd(request);
    }

    public void ShowInterstitialAd()
    {
        if (interstitialAd == null || !interstitialAd.IsLoaded())
        {
            if (interstitialAd == null) CreateAndLoadInterstitialAd();
            return;
        }
        interstitialAd.Show();
    }
}
