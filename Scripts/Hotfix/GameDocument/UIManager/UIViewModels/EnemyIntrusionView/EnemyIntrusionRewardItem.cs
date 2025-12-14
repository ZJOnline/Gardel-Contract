using ETHotfix;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;

public class EnemyIntrusionRewardItem : UIControllerBase
{
    [UIFieldInit("RewardImg")]
    public Image RewardImg;
    [UIFieldInit("ImageBtn")]
    public Button ImageBtn;

    public Action<EnemyIntrusionRewardItem> action;
    public int RewardIndex;
    public int PosIndex;
    protected override void OnAwake()
    {
        ImageBtn.onClick.Add(() =>
        { action?.Invoke(this); });
    }
    public void SetData(RewardView reward, int index)
    {
        if (reward != null)
        {
            var imgStr = GameDocument.Instance.EnemyIntrusionManager.Paramconfig.transitionrandompoolimage;
            var randImg = imgStr.Split('|');
            var rand=UnityEngine.Random.Range(0, randImg.Length);
            RewardIndex = index;
            if (randImg.Length>0)
            {
                RewardImg.SetSprite(randImg[rand],true);
            }
            else
            {
                RewardImg.SetSprite(reward.Icon,true);
            }
           
        }
    }
}
