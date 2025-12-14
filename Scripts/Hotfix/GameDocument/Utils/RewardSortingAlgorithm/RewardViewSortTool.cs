/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/22 13:51:40
* 文件名：RewardViewSortTool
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
    /// RewardView排序工具
    /// </summary>
    public static class RewardViewSortTool
    {
        static List<RewardView> tempRewards = new List<RewardView>();
        static List<RewardTypeEnum> sortRewardTypes;
        public static List<RewardTypeEnum> SortRewardTypes
        {
            get
            {
                if (sortRewardTypes == null)
                {
                    sortRewardTypes = new List<RewardTypeEnum>();
                    var array = Enum.GetValues(typeof(RewardTypeEnum));
                    foreach (int item in array)
                    {
                        sortRewardTypes.Add((RewardTypeEnum)item);
                    }
                    sortRewardTypes = sortRewardTypes.OrderBy(s =>
                    {
                        switch (s)
                        {
                            case RewardTypeEnum.RteNull:
                                break;
                            case RewardTypeEnum.RteGold://3
                                return 3;
                            case RewardTypeEnum.RteDiamond:
                                break;
                            case RewardTypeEnum.RteItem:
                                break;
                            case RewardTypeEnum.RtePetFragment:
                                break;
                            case RewardTypeEnum.RteRune://4
                                return 4;
                            case RewardTypeEnum.RtePet://1   
                                return 1;
                            case RewardTypeEnum.RteAvatar:
                                break;
                            case RewardTypeEnum.RteVipexp:
                                break;
                            case RewardTypeEnum.RteExp:
                                break;
                            case RewardTypeEnum.RteCoupon:
                                break;
                            //case RewardTypeEnum.RteMistIntegral:
                            //    break;
                            case RewardTypeEnum.RteAvatarBorder:
                                break;
                            case RewardTypeEnum.RteVoidStone:
                                break;
                            case RewardTypeEnum.RteTheWarItem:
                                break;
                            case RewardTypeEnum.RteGem://2
                                return 2;
                        }
                        return int.MaxValue;
                    }).ToList();
                }
                return sortRewardTypes;
            }
        }
        public static List<RewardView> SortList(List<RewardView> rewardViews)
        {
            tempRewards.Clear();
            List<RewardView> rewards = new List<RewardView>();
            foreach (var item in rewardViews)
            {
                tempRewards.Add(item);
            }
            RewardSortingFactory.Init(rewardViews, (s) =>
            {
                tempRewards.Remove(s);
            });
            var dic = tempRewards.GroupBy((s) => s.Type).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var type in SortRewardTypes)
            {
                var sortList = RewardSortingFactory.GetRewardSorts(type);
                if (sortList != null)
                {
                    foreach (var sort in sortList)
                    {
                        rewards.AddRange(sort.SortList);
                    }
                }
                if (dic.ContainsKey(type))
                {
                    var item = dic[type];
                    rewards.AddRange(item);
                }
            }

            return rewards;
        }
    }
}