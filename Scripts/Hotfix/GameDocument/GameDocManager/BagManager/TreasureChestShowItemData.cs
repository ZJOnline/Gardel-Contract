using ETHotfix;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 宝箱item
    /// </summary>
    public class TreasureChestShowItemData
    {
        public RewardView RewardView { get; private set; }
        /// <summary>
        /// 0 不显示标记、 1 显示概率标记、 2 显示必得概率
        /// </summary>
        public TreasureChestTag Tag { get; private set; }
        public long Min;
        public long Max;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="id"></param>
        /// <param name="count"></param>
        /// <param name="tag">0 不显示标记、 1 显示概率标记、 2 显示必得概率</param>
        public TreasureChestShowItemData(int type, int id, int count, TreasureChestTag tag, long min, long max)
        {
            RewardView = new RewardView(type, id, count);
            Tag = tag;
            Min = min;
            Max = max;
        }
        public TreasureChestShowItemData(RewardView rewardView, TreasureChestTag tag, long min, long max)
        {
            RewardView = rewardView;
            Tag = tag;
            Min = min;
            Max = max;
        }
    }


}
