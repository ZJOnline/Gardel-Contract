/* ========================================================================
* RewardView 排序算法
* 
* 作者：zxl 时间：2021/12/21 20:26:07
* 文件名：RewardOrder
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

    /// <summary>
    /// 奖励类排序算法
    /// </summary>
    public class RewardSortingAlgorithm
    {
        protected List<RewardView> RewardViews = new List<RewardView>();
        /// <summary>
        /// 插入位置
        /// </summary>
        public virtual RewardTypeEnum InsertPos { get; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public virtual int OrderWeight { get; }
        public virtual bool TryAddReward(RewardView reward)
        {
            RewardViews.Add(reward);
            return true;
        }
        public virtual List<RewardView> SortList { get => RewardViews; }
        public void Init()
        {
            RewardViews.Clear();
        }

    }
    /// <summary>
    /// 进阶之魂
    /// </summary>
    public class RewardAdvancedSoulSort : RewardSortingAlgorithm
    {
        public override RewardTypeEnum InsertPos => RewardTypeEnum.RteGem;
        public override int OrderWeight => 0;
        public override bool TryAddReward(RewardView reward)
        {
            if (reward.Type == RewardTypeEnum.RteItem && GameDocument.Instance.PetAdvanceManager.SortAdvanceSoulIds.Contains(reward.Id))
            {
                RewardViews.Add(reward);
                return true;
            }
            return false;
        }
        public override List<RewardView> SortList
        {
            get
            {
                var list = GameDocument.Instance.PetAdvanceManager.SortAdvanceSoulIds;
                return RewardViews.OrderBy((s) => list.IndexOf(s.Id)).ToList();
            }
        }
    }
    /// <summary>
    /// 灵魂石
    /// </summary>
    public class RewardSoulStoneSort : RewardSortingAlgorithm
    {
        public override RewardTypeEnum InsertPos => RewardTypeEnum.RteGold;
        public override int OrderWeight => 0;
        public override bool TryAddReward(RewardView reward)
        {
            if (reward.Type == RewardTypeEnum.RteItem && reward.Id == (int)ItemIDEnum.SoulStone)
            {
                RewardViews.Add(reward);
                return true;
            }
            return false;
        }
        public override List<RewardView> SortList
        {
            get
            {
                return RewardViews;
            }
        }
    }
    /// <summary>
    /// 灵魂石
    /// </summary>
    public class RewardPetSort : RewardSortingAlgorithm
    {
        public override RewardTypeEnum InsertPos => RewardTypeEnum.RtePet;
        public override int OrderWeight => 0;
        public override bool TryAddReward(RewardView reward)
        {
            if (reward.Type == RewardTypeEnum.RtePet)
            {
                RewardViews.Add(reward);
                return true;
            }
            return false;
        }
        public override List<RewardView> SortList
        {
            get
            {
                RewardViews = RewardViews.OrderByDescending((s) =>
                {
                    if (s.ExtraParameter is IPetDisplay pet)
                    {
                        return pet.GetPetSortRarityWeight();
                    }
                    return GameDocument.Instance.PetViewManager.GetPetCfgWeight(s.Id);
                }).ToList();
                return RewardViews;
            }
        }
    }
}