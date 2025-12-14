using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;

public class AdUnityAdsListener : IUnityAdsListener
{
    public event Action OnUnityAdsReadyEvent;
    public event Action OnUnityAdsDidErrorEvent;
    public event Action OnUnityAdsDidStartEvent;
    public event Action<ShowResult> OnUnityAdsDidFinishEvent;


    public AdUnityAdsListener(string gameID, string myPlacementId)
    {
        if (!Advertisement.isSupported)
        {
            Debug.LogWarning("Unity Ads is not supported on the current runtime platform.");
        }
        else if (Advertisement.isInitialized)
        {
            Debug.LogWarning("Unity Ads is already initialized.");
        }
        else if (string.IsNullOrEmpty(gameID))
        {
            Debug.LogError("The game ID value is not set. A valid game ID is required to initialize Unity Ads.");
        }
        else
        {
            Advertisement.Initialize(gameID, true);
            Advertisement.AddListener(this);
            Advertisement.Load(myPlacementId);
        }
    }


    private IEnumerator LogWhenUnityAdsIsInitialized()
    {
        float initStartTime = Time.time;

        do yield return new WaitForSeconds(0.1f);
        while (!Advertisement.isInitialized);

        Debug.Log(string.Format("Unity Ads was initialized in {0:F1} seconds.", Time.time - initStartTime));
        yield break;
    }
    public bool IsReady(string placementId)
    {
        return Advertisement.IsReady(placementId);
    }

    public void ShowAd(string placementId)
    {
        if (IsReady(placementId))
        {
            Advertisement.Show(placementId);
        }
    }

    #region Ad回调
    public void OnUnityAdsReady(string placementId)
    {
        Debug.Log($"OnUnityAdsReady{placementId}");
        OnUnityAdsReadyEvent?.Invoke();
    }

    public void OnUnityAdsDidError(string message)
    {
        Debug.LogError($"OnUnityAdsDidError{message}");
        OnUnityAdsDidErrorEvent?.Invoke();
    }

    public void OnUnityAdsDidStart(string placementId)
    {
        Debug.Log($"OnUnityAdsDidStart{placementId}");
        OnUnityAdsDidStartEvent?.Invoke();
    }

    public void OnUnityAdsDidFinish(string placementId, ShowResult showResult)
    {
        OnUnityAdsDidFinishEvent?.Invoke(showResult);
    }
    #endregion
}
