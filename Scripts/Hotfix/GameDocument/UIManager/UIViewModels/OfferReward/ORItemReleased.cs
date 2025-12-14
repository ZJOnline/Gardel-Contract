using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using Excel;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using System.Linq;
using GPCommon;

namespace ETHotfix
{
    public class ORItemReleased : UIControllerBase, ILoopListItem<OfferRewardData>
    {
        [UIFieldInit("ImageGrade")]
        public CImage ImageGrade;
        [UIFieldInit("StarArray")]
        public List<CImage> StarArray;
        [UIFieldInit("ItemArray")]
        public List<ETHotfix.CommItem> ItemArray;
        [UIFieldInit("ORBossInfo")]
        public ETHotfix.ORBossInfo ORBossInfo;
        [UIFieldInit("TextTime")]
        public GameClass.UI.LocalizationTextEx TextTime;
        [UIFieldInit("ButtonDone")]
        public CImage ButtonDone_Image;
        [UIFieldInit("ButtonDone")]
        public ButtonEx ButtonDone_ButtonEx;
        [UIFieldInit("ButtonNotDone")]
        public CImage ButtonNotDone_Image;
        [UIFieldInit("ButtonNotDone")]
        public ButtonEx ButtonNotDone_ButtonEx;
        [UIFieldInit("TextNum")]
        public GameClass.UI.LocalizationTextEx TextNum;

        private GPCommon.Timer timer;

        private OfferRewardData data;

        protected override void OnAwake()
        {
            ButtonDone_ButtonEx.onClick.Add(async () =>
            {
                _ = await GameDocument.Instance.OfferRewardManager.Send_CS_OfferRewardGet(data.Id);
            });
        }

        public void SetData(OfferRewardData _data)
        {
            data = _data;
            //ImageGrade.color = data.Grade.GetQualityColor();
            //星级
            for (int i = 0; i < StarArray.Count; i++)
            {
                if (i < data.Star)
                {
                    StarArray[i].gameObject.SetActive(true);
                }
                else
                {
                    StarArray[i].gameObject.SetActive(false);
                }
            }
            //奖励
            var rewards = data.Boss.Reward.ToList();
            for (int i = 0; i < ItemArray.Count; i++)
            {
                if (i < rewards.Count)
                {
                    ItemArray[i].gameObject.SetActive(true);
                    ItemArray[i].SetData(new RewardView(rewards[i]));
                }
                else
                {
                    ItemArray[i].gameObject.SetActive(false);
                }
            }
            //boss信息处理
            ORBossInfo.SetData(data.Boss);
            TextNum.text = data.WinCount + "/3";
            //倒计时
            if (timer != null)
            {
                timer.TryKill();
            }
            TimeSpan ts = CommonTools.TimestampToDateTime(data.EndTime) - CommonTools.ServerTime;
            TextTime.text = ts.ToStr();
            timer = GPCommon.Timer.EndlessRepeat(1, () =>
            {
                ts = CommonTools.TimestampToDateTime(data.EndTime) - CommonTools.ServerTime;
                TextTime.text = ts.ToStr();
                if(ts.TotalSeconds <= 0)
                {
                    SetTimeStateShow();
                    timer.TryKill();
                }
            });

            SetTimeStateShow();
        }

        private void SetTimeStateShow()
        {
            if (data.Endtype == 1)
            {
                ButtonDone_ButtonEx.gameObject.SetActive(true);
                ButtonNotDone_ButtonEx.gameObject.SetActive(false);
            }
            else if (CommonTools.CurrentTimestamp < data.EndTime)
            {
                ButtonDone_ButtonEx.gameObject.SetActive(false);
                ButtonNotDone_ButtonEx.gameObject.SetActive(true);
                ButtonNotDone_ButtonEx.interactable = false;
            }
            else
            {
                ButtonDone_ButtonEx.gameObject.SetActive(true);
                ButtonNotDone_ButtonEx.gameObject.SetActive(false);
            }
        }

        protected override void OnHide()
        {
            timer.TryKill();
        }
    }
}
