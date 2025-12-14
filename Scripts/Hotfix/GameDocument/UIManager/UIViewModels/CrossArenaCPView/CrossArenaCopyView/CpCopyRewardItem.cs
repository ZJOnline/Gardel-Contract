/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/10 15:46:16
* 文件名：CpCopyRewardItem
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class CpTeamRewardData : IStagePoint
    {
        List<Reward> rewards = new List<Reward>();

        public int Index { get; private set; }

        public IList<Reward> Rewards => rewards;

        public int Point { get; private set; }
        public CpTeamRewardCfg Cfg { get; private set; }
        public CpTeamRewardData(CpTeamRewardCfg cfg, int index)
        {
            this.Cfg = cfg;
            Index = index;
            foreach (var item in cfg.rewards)
            {
                rewards.Add(new Reward() { RewardType = (RewardTypeEnum)item[0], Id = item[1], Count = item[2] });
            }
            Point = cfg.needscore;
        }
    }
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public class CpCopyRewardItem : UIControllerBase, IUIPool<IStagePoint>
    {
        [UIFieldInit("CopyStarItem")]
        public UnityEngine.UI.HorizontalLayoutGroup CopyStarItem_HorizontalLayoutGroup;
        [UIFieldInit("CopyStarItem")]
        public UnityEngine.UI.ContentSizeFitter CopyStarItem_ContentSizeFitter;
        [UIFieldInit("CopyStarItem")]
        public ETHotfix.CopyStarItem CopyStarItem_CopyStarItem;
        [UIFieldInit("HasGetAward")]
        public UnityEngine.GameObject HasGetAward;
        [UIFieldInit("CpCopyRewardItem")]
        public ButtonEx CpCopyRewardItem_ButtonEx;
        [UIFieldInit("icon")]
        public CImage icon;
        [UIFieldInit("btnBg")]
        public CImage btnBg;



        List<GameManager.TreasureChestShowItemData> TreasureChestShowItemDatas = new List<TreasureChestShowItemData>();

        CrossArenaCPManager manager;
        CpTeamRewardCfg m_data;
        bool canGetAward;
        Color balckColor = new Color(0.67f, 0.67f, 0.67f);

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
            CpCopyRewardItem_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            if (canGetAward)
            {
                ReqGetAward();
            }
            else
            {
                TreasureChestFloatTipView.PopTreasureChest(Input.mousePosition, TextAnchor.UpperCenter, Vector2.zero, TreasureChestShowItemDatas, 0, null);
            }
        }

        private void ReqGetAward()
        {
            manager.ReqClaimCpScoreReward(m_data.id);
        }

        protected override void OnShow()
        {
            manager.GetRewardAction += Manager_GetRewardAction;
        }
        protected override void OnHide()
        {
            manager.GetRewardAction -= Manager_GetRewardAction;
        }


        private void Manager_GetRewardAction(int obj)
        {
            if (obj == m_data.id)
            {
                RefreshView();
            }
        }

        private void RefreshView()
        {
            CopyStarItem_CopyStarItem.SetStar(m_data.needscore);
            bool hasGet = manager.ClaimedRewardId.Contains(m_data.id);
            HasGetAward.gameObject.SetActive(hasGet);
            if (hasGet)
            {
                icon.SetUIGray();
                CpCopyRewardItem_ButtonEx.interactable = false;
                btnBg.color = balckColor;
                icon.color = balckColor;
            }
            else
            {
                btnBg.color = Color.white;
                icon.color = Color.white;
                if (m_data.needscore <= manager.TeamStar)
                {
                    icon.Recovery();
                }
                else
                {
                    icon.SetUIGray();
                }
                CpCopyRewardItem_ButtonEx.interactable = true;
            }
        }
        public void PoolSetData(IStagePoint iPoint)
        {
            if (iPoint is CpTeamRewardData data)
            {
                m_data = data.Cfg;
                RefreshView();
                canGetAward = false;
                TreasureChestShowItemDatas.Clear();

                foreach (var it in data.Rewards)
                {
                    TreasureChestShowItemDatas.Add(new TreasureChestShowItemData((int)it.RewardType, it.Id, it.Count, TreasureChestTag.None, it.Count, it.Count));
                }
                if (manager.TeamStar >= data.Point)
                {//能够领取
                    canGetAward = true;
                }
                else
                {
                }
            }
        }
    }
}