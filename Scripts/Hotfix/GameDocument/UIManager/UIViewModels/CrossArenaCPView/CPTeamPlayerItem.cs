/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/16 17:30:18
* 文件名：CPTeamPlayerItem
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
    /// 新擂台赛玩家item
    /// </summary>
    public class CPTeamPlayerItem : UIControllerBase,IUIPool<CPTeamPlayer>
    {
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("playerName")]
        public UnityEngine.UI.Text playerName;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;

        protected override void OnAwake()
        {
        }


        public void PoolSetData(CPTeamPlayer data)
        {
            playerName.text = data.PlayerName;
            BattlePower_Text.text = data.Ability.ToKMString();
            PlayerHeadItem.SetInfo(data.BorderId,data.Header,0,data.PlayerIdx);
        }
    }
}