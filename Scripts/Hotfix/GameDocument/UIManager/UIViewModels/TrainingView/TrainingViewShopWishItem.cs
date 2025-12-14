using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    /// <summary>
    /// 祝福抽卡-废弃
    /// </summary>
    public class TrainingViewShopWishItem : UIControllerBase, IUIPool<TrainLuckCard>
    {
        [UIFieldInit("WishBtn1")]
        public CImage WishBtn1_Image;
        [UIFieldInit("WishBtn1")]
        public ButtonEx WishBtn1_ButtonEx;
        [UIFieldInit("WishBtn2")]
        public CImage WishBtn2_Image;
        [UIFieldInit("WishBtn2")]
        public ButtonEx WishBtn2_ButtonEx;
        [UIFieldInit("consumeBar1")]
        public ETHotfix.ConsumeBar consumeBar1_ConsumeBar;
        [UIFieldInit("consumeBar1")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar1_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar1")]
        public UnityEngine.UI.ContentSizeFitter consumeBar1_ContentSizeFitter;
        [UIFieldInit("consumeBar1")]
        public SimpleRaycast consumeBar1_SimpleRaycast;
        [UIFieldInit("consumeBar2")]
        public ETHotfix.ConsumeBar consumeBar2_ConsumeBar;
        [UIFieldInit("consumeBar2")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar2_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar2")]
        public UnityEngine.UI.ContentSizeFitter consumeBar2_ContentSizeFitter;
        [UIFieldInit("consumeBar2")]
        public SimpleRaycast consumeBar2_SimpleRaycast;
        [UIFieldInit("WishRemainText")]
        public UnityEngine.UI.Text WishRemainText;
        [UIFieldInit("FreeCdTimeText")]
        public GameClass.UI.LocalizationText FreeCdTimeText;
        [UIFieldInit("WishDescText")]
        public GameClass.UI.LocalizationText WishDescText;
        [UIFieldInit("FreeText")]
        public GameClass.UI.LocalizationText FreeText;

        private TrainLuckCard data;
        private TrainingManager mgr;
        private Timer freeCdTimer;
        private Timer closeCdTimer;

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            
            WishBtn1_ButtonEx.onClick.AddListener(OnClickWish1);
            WishBtn2_ButtonEx.onClick.AddListener(OnClickWish2);
        }

        // protected override void OnShow()
        // {
        //     
        // }

        protected override void OnHide()
        {
            closeCdTimer = null;
            freeCdTimer = null;
        }

        private void OnClickWish2()
        {
            mgr.ReqTrainWishRoll(data.Type,1);
        }

        private void OnClickWish1()
        {
            mgr.ReqTrainWishRoll(data.Type,0);
        }

        private void SetFreeStatus(bool isFree)
        {
            FreeText.gameObject.SetActiveEx(isFree);
            consumeBar1_ConsumeBar.gameObject.SetActiveEx(!isFree);
            FreeCdTimeText.gameObject.SetActiveEx(!isFree);
        }

        private void OnUpdateCloseCdTimer()
        {
            var cd = data.CloseTime - CommonTools.ServerTime.DateTimeToTimestamp();
            if (cd < 0)
            {
                mgr.ShopWishClose(data.Type);
                return;
            }
                
            var t = TimeSpan.FromMilliseconds(cd).ToAutoDayOrHMS();
            FreeCdTimeText.text = GameDocument.Instance.StrLib[9440].Format(t);            
        }
        private void CloseCdTime()
        {
            if (data.CloseTime == -1)
            {
                return;
            }
            
            if (closeCdTimer != null)
            {
                closeCdTimer?.TryKill();
                closeCdTimer = null;
            }

            FreeCdTimeText.gameObject.SetActiveEx(true);
            
            var remainTime = data.CloseTime - CommonTools.ServerTime.DateTimeToTimestamp();
            if (remainTime <= 0)
            {
                mgr.ShopWishClose(data.Type);
                return;
            }

            OnUpdateCloseCdTimer();
            
            closeCdTimer = Timer_Repeat(data.CloseTime, 1, OnUpdateCloseCdTimer, () =>
            {
                mgr.ShopWishClose(data.Type);
            });
        }

        private void OnUpdateFreeCdTimer()
        {
            var cd = data.PreFreeTime - CommonTools.ServerTime.DateTimeToTimestamp();
            if (cd < 0)
            {
                freeCdTimer?.TryKill();
                freeCdTimer = null;
                    
                SetFreeStatus(true);
                return;
            }

            var t = TimeSpan.FromMilliseconds(cd).ToAutoDayOrHMS();
            FreeCdTimeText.text = GameDocument.Instance.StrLib[9436].Format(t);            
        }
        private void FreeCdTime()
        {
            if (data.PreFreeTime == -1)
            {
                SetFreeStatus(false);
                return;
            }
            if (freeCdTimer != null)
            {
                freeCdTimer?.TryKill();
                freeCdTimer = null;
            }
            var remainTime = data.PreFreeTime - CommonTools.ServerTime.DateTimeToTimestamp();
            if (remainTime <= 0)
            {
                SetFreeStatus(true);
                return;
            }
            
            SetFreeStatus(false);
            OnUpdateFreeCdTimer();
            freeCdTimer = Timer_Repeat(data.PreFreeTime, 1, OnUpdateFreeCdTimer, () =>
            {
                freeCdTimer?.TryKill();
                freeCdTimer = null;
                SetFreeStatus(true);
            });
        }
        
        public void PoolSetData(TrainLuckCard data)
        {
            this.data = data;
            var cfg = LogicConfigManager.Instance.TrainingLuckCard_id[data.Type];
            WishDescText.text = GameDocument.Instance.StrLib[cfg.desc];
            
            if (data.LuckTime > 0)
            {
                if (data.LuckTime > 1)
                {
                    WishRemainText.text = GameDocument.Instance.StrLib[9435].Format(data.LuckTime);
                }
                else
                {
                    WishRemainText.text = GameDocument.Instance.StrLib[9439];
                }
            }
            else
            {
                WishRemainText.gameObject.SetActiveEx(false);
            }
            
            consumeBar1_ConsumeBar.SetCfgInfo(cfg.cost1);
            consumeBar2_ConsumeBar.SetCfgInfo(cfg.cost3);

            FreeCdTime();
            CloseCdTime();
        }
    }
}