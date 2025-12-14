/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/28 15:48:20
* 文件名：CpTeamItem_PlayerItem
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
    public class CpTeamItem_PlayerItem : UIControllerBase, IUIPool<CPTeamPlayer>
    {
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("playerName")]
        public TextEx playerName;
        [UIFieldInit("Empty")]
        public CImage Empty;



        public void PoolSetData(CPTeamPlayer data)
        {
            if (data == null)
            {
                PlayerHeadItem.Hide();
                Empty.gameObject.SetActive(true);
            }
            else
            {
                PlayerHeadItem.Show();
                Empty.gameObject.SetActive(false);
                PlayerHeadItem.SetInfo(data.BorderId, data.Header, 0, data.PlayerIdx);
                playerName.text = data.PlayerName;
            }
        }
    }
}