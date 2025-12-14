using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("ExploreFinishView", EnumUIType.Window)]
    public partial class ExploreFinishView : UIViewModelBase
    {
        public StrLib strLib;
        private ExploreOver exploreOvers;
        private PatrolManager manager;
        protected override void OnAwake()
        {
            strLib = GameDocument.Instance.StrLib;
            manager = GameDocument.Instance.PatrolManager;
            backExplore_ButtonEx.onClick.Add(() =>
            {
                if (manager.PlayerStatus.Reward.ToList().Count > 0)
                {
                    ShowAwardView.Invoke(manager.GetHalfAwards(), () =>
                    {
                        manager.PatrolFinish();
                        GetResEffectView.Invok(manager.GetHalfAwards());
                    }, GameDocument.Instance.StrLib[607], GameDocument.Instance.StrLib[995]);
                    ShowAwardView.DisableClickMask();
                }
                else
                {
                    manager.PatrolFinish();
                }
            });
            endBackExplore_ButtonEx.onClick.Add(() =>
            {
                ShowAwardView.Invoke(manager.GetHalfAwards(), () =>
                {
                    manager.PatrolFinish();
                    GetResEffectView.Invok(manager.GetHalfAwards());
                }, GameDocument.Instance.StrLib[607], GameDocument.Instance.StrLib[1065]);
                ShowAwardView.DisableClickMask();
            });
            scroll_ButtonEx.onClick.Add(() =>
            {
                switch (exploreOvers)
                {
                    case ExploreOver.UseScrollTime:
                        manager.PatrolReborn();
                        break;
                    case ExploreOver.UseDiamond:
                        manager.PatrolPurchase((isSucress) => { if (isSucress) Hide(); });
                        break;
                    case ExploreOver.FreeReborn:
                        manager.PatrolReborn();
                        break;
                }

            });
            timeroll_ConsumeBar.SetCfgInfo(manager.PatrolConfig.challengeagain, true, true);
            diamond_ConsumeBar.SetCfgInfo(manager.PatrolConfig.timeroll, true, true);
            explore1_ConsumeBar.SetCfgInfo(manager.PatrolConfig.challengeagain, true, true);
            endText.text = string.Format(strLib[992], GameDocument.Instance.GameConfig.patrolfailrewardrate / 10);
        }
        protected override void OnClickMask()
        {


        }
        protected override void OnShow()
        {
            manager.patroBeDefeated += Hide;
            manager.PatrolFinishHandles += Hide;

        }

        protected override void OnHide()
        {
            manager.patroBeDefeated -= Hide;
            manager.PatrolFinishHandles -= Hide;
        }
        public void ExploreFinish(ExploreOver exploreOver)
        {
            exploreOvers = exploreOver;
            switch (exploreOver)
            {
                case ExploreOver.UseScrollTime:
                    end.SetActive(false);
                    normal.SetActive(true);
                    explore1_ConsumeBar.gameObject.SetActive(true);
                    explore2.transform.gameObject.SetActive(false);
                    infoText.text = string.Empty;

                    tip.text = string.Format(strLib[926], GameDocument.Instance.GameConfig.patrolfailrewardrate / 10);
                    btnText.text = strLib[1984];
                    break;
                case ExploreOver.UseDiamond:
                    end.SetActive(false);
                    normal.SetActive(true);
                    explore1_ConsumeBar.gameObject.SetActive(false);
                    explore2.transform.gameObject.SetActive(true);
                    infoText.text = string.Empty;
                    tip.text = string.Format(strLib[1983], GameDocument.Instance.GameConfig.patrolfailrewardrate / 10);
                    btnText.text = strLib[1984];
                    break;
                case ExploreOver.FreeReborn:
                    end.SetActive(false);
                    normal.SetActive(true);
                    explore1_ConsumeBar.gameObject.SetActive(false);
                    explore2.transform.gameObject.SetActive(false);
                    infoText.text = string.Format(strLib[923], manager.PlayerStatus.FreeReborn);
                    tip.text = string.Format(strLib[1982], GameDocument.Instance.GameConfig.patrolfailrewardrate / 10); 
                    btnText.text = strLib[1984];
                    break;
                case ExploreOver.End:
                    end.SetActive(true);
                    normal.SetActive(false);
                    break;

            }
        }
    }

    public enum ExploreOver
    {
        /// <summary>
        /// 使用卷轴复活
        /// </summary>
        UseScrollTime,
        /// <summary>
        /// 使用钻石复活
        /// </summary>
        UseDiamond,
        /// <summary>
        /// 免费重生
        /// </summary>
        FreeReborn,
        /// <summary>
        /// 没有重生机会了
        /// </summary>
        End
    }
}