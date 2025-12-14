/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/27 10:50:05
* 文件名：ConsumeBarWithOriPrice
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
    /// 带有原价的消耗条
    /// </summary>
    public class ConsumeBarWithOriPrice : UIControllerBase
    {
        [UIFieldInit("icon")]
        public CImage icon;
        [UIFieldInit("originalPrice")]
        public GameClass.UI.LocalizationText originalPrice;
        [UIFieldInit("currentPrice")]
        public GameClass.UI.LocalizationText currentPrice;

        public void SetData(List<int> currentPrice,List<int> originalPrice) {
            RewardView currentRewardView = new RewardView(currentPrice);
            RewardView originalRewardView = new RewardView(originalPrice);
            icon.SetSprite(currentRewardView.Icon);
            this.originalPrice.text = originalRewardView.Num.ToKMString();
            this.currentPrice.text = currentRewardView.Num.ToKMString();
        }
    }
}