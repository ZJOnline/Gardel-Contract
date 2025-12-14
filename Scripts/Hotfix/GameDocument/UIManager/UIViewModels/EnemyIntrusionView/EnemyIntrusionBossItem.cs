using ETHotfix;
using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
public class EnemyIntrusionBossItem : UIControllerBase
{
    [UIFieldInit("IntegralText")]
    public Text IntegralText;
    [UIFieldInit("HeadImage")]
    public Image HeadImage;
    [UIFieldInit("HeadImage")]
    public Button HeadImageBtn;

    [UIFieldInit("HeadImage")]
    public CircleImageSetter headImgset;
 
    [UIFieldInit("BossDi")]
    public Image BossDi;
    public Action<EnemyIntrusionBossItem> action;
    public BossInfo boss;
    protected override void OnAwake()
    {
        HeadImageBtn.onClick.Add(() => { action?.Invoke(this); });
    }
    public void SetData(BossInfo info, string head)
    {
        boss = info;
        IntegralText.text =$"{GameDocument.Instance.StrLib[info.ShowName]}";
        HeadImage.SetSprite(head);
        headImgset.RefreshCircleShader();
        BossDi.SetSprite(info.res);
    }
}
