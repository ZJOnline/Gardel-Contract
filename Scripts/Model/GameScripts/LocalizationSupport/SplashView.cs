using ETModel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashView : MonoBehaviour
{
    public List<SplashItem> SplashItemList;

    public SplashItem removeSplashItem;
    public async ETTask Play()
    {
        await SplashCorout();
    }
    private void Awake()
    {
        if (Defines.Splash&& removeSplashItem!=null)
        {
            removeSplashItem.gameObject.SetActive(false);
            SplashItemList.Remove(removeSplashItem);
        }
 
    }


    async ETTask SplashCorout()
    {
        foreach (var splashItem in SplashItemList)
        {
            if (splashItem != null)
                splashItem.gameObject.SetActive(false);
        }

        foreach (var splashItem in SplashItemList)
        {
            if (splashItem!=null)
            {
                splashItem.gameObject.SetActive(true);
                await splashItem.BeginPlay();
            }
        }
    }
}
