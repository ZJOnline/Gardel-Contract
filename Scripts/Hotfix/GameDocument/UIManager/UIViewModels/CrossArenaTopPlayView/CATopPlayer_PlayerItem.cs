/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/23 17:53:15
* 文件名：CATopPlayer_PlayerItem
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
    /// 【本类功能简述】
    /// </summary>
    public class CATopPlayer_PlayerItem : UIControllerBase
    {
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("score")]
        public UnityEngine.UI.Text score;
        [UIFieldInit("power")]
        public UnityEngine.UI.Text power;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;


        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetData(CrossArenaTopPlayDB playerInfo)
        {
            PlayerHeadItem.SetInfo(playerInfo.BorderId,playerInfo.Head,0,playerInfo.PlayerId);
            score.text = playerInfo.Grade.ToString();
            power.text = playerInfo.Power.ToKMString();
            Name.text = playerInfo.Name;
        }
    }
}