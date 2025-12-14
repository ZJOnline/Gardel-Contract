using ETHotfix;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using Excel;
using ETHotfix.Proto;

public class GrowingUpFunctionItem : UIControllerBase, ILoopListItem<GrowthItemData>
{
    [UIFieldInit("CommItem")]
    public CommItem commItem;
    [UIFieldInit("OkBtn")]
    public ButtonEx OkBtn;
    [UIFieldInit("DescText")]
    public Text DescText;
    [UIFieldInit("TargetText")]
    public Text TargetText;

    [UIFieldInit("ReceivedGo")]
    public GameObject ReceivedGo;
    [UIFieldInit("Text")]
    public Text btnText;
    [UIFieldInit("Item")]
    public CanvasGroup group;

    //public Action<GrowingUpFunctionItem, int> Action;

    private int missionID;
    private bool canGetReward;

    private Image BtnImg;

    protected override void OnAwake()
    {
        OkBtn.onClick.Add(() =>
        {
            if(canGetReward)
                GameDocument.Instance.MissionManager.ClaimGrowthTrackReward(missionID);
        });

        BtnImg = OkBtn.GetComponent<Image>();
    }

    public void SetData(GrowthItemData data)
    {
        missionID = data.missionID;
        canGetReward = false;
        commItem.SetRewardView(CommonTools.GetRewardView(data.missionCfg.finishreward)[0]);
        TargetText.text = GameDocument.Instance.StrLib[data.missionCfg.missionname];
        DescText.text = string.Format(GameDocument.Instance.StrLib[data.missionCfg.missiondesc], data.missionCfg.targetcount);

        if (data.missionSt != null)
        {
            switch (data.missionSt.Status)
            {
                case MissionStatusEnum.MseFinished:
                    group.alpha = 1;
                    OkBtn.gameObject.SetActive(true);
                    ReceivedGo.SetActive(false);
                    BtnImg.Recovery();
                    btnText.color = Color.white;
                    btnText.text = GameDocument.Instance.StrLib[205];
                    canGetReward = true;
                    break;
                case MissionStatusEnum.MseFinishedAndClaim:
                    OkBtn.gameObject.SetActive(false);
                    ReceivedGo.SetActive(true);
                    group.alpha = 0.5f;
                    break;
                case MissionStatusEnum.MseUnFinished:
                    group.alpha = 1f;
                    OkBtn.gameObject.SetActive(true);
                    ReceivedGo.SetActive(false);
                    BtnImg.SetUIGray();
                    btnText.color = new Color(0.8f, 0.8f, 0.8f, 1);
                    btnText.text = GameDocument.Instance.StrLib[2408];
                    break;
            }
        }
        else
        {
            group.alpha = 1f;
            OkBtn.gameObject.SetActive(true);
            ReceivedGo.SetActive(false);
            BtnImg.SetUIGray();
            btnText.color = new Color(0.8f, 0.8f, 0.8f, 1);
            btnText.text = GameDocument.Instance.StrLib[2408];
        }
    }
}
