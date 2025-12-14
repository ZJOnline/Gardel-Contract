/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/22 13:53:13
* 文件名：RewardSortingFactory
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
    public static class RewardSortingFactory
    {
        /// <summary>
        /// 这里填新增加的排序算法
        /// </summary>
        static List<RewardSortingAlgorithm> rewardSorts = new List<RewardSortingAlgorithm>()
        {
            new RewardPetSort() ,new RewardAdvancedSoulSort(),new RewardSoulStoneSort()
        };

        /// <summary>
        /// key 插入位置 value 排序算法
        /// </summary>
        static Dictionary<RewardTypeEnum, List<RewardSortingAlgorithm>> rewardSortDic;
        public static List<RewardSortingAlgorithm> GetRewardSorts(RewardTypeEnum rewardType)
        {
            if (rewardSortDic.TryGetValue(rewardType, out var list))
                return list;
            return null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="rewardViews"></param>
        /// <param name="removeAction"></param>
        public static void Init(List<RewardView> rewardViews, Action<RewardView> removeAction)
        {
            if (rewardSortDic == null)
            {
                rewardSortDic = new Dictionary<RewardTypeEnum, List<RewardSortingAlgorithm>>();
                foreach (var item in rewardSorts)
                {
                    var insertPos = item.InsertPos;
                    if (!rewardSortDic.ContainsKey(item.InsertPos))
                    {
                        rewardSortDic.Add(insertPos, new List<RewardSortingAlgorithm>());
                    }
                    rewardSortDic[insertPos].Add(item);
                }
                var keys = rewardSortDic.Keys.ToList();
                foreach (var type in keys)
                {
                    rewardSortDic[type] = rewardSortDic[type].OrderByDescending((s) => s.OrderWeight).ToList();
                }
            }
            else
            {
                foreach (var it in rewardSorts)
                {
                    it.Init();
                }
            }

            foreach (var item in rewardViews)
            {
                foreach (var it in rewardSorts)
                {
                    if (it.TryAddReward(item))
                    {
                        removeAction?.Invoke(item);
                    }
                }
            }
        }
    }
}