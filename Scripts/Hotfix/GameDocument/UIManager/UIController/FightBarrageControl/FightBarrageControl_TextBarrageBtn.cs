/* ========================================================================
* 【本类功能概述】
* 战斗弹幕文字按钮
* 
* 作者：zxl 时间：2021/8/2 10:20:46
* 文件名：FightBarrageControl_TextBarrageBtn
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
    public class FightBarrageControl_TextBarrageBtn : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("Tip")]
        public GameClass.UI.LocalizationText Tip;
        [UIFieldInit("FightBarrageControl_TextBarrageBtn")]
        public CImage FightBarrageControl_TextBarrageBtn_Image;
        [UIFieldInit("FightBarrageControl_TextBarrageBtn")]
        public ButtonEx FightBarrageControl_TextBarrageBtn_ButtonEx;
        public event System.Action<int> ChoesAction;

        private int m_ContentId;
        protected override void OnAwake()
        {
            FightBarrageControl_TextBarrageBtn_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            ChoesAction?.Invoke(m_ContentId);
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void PoolSetData(int id)
        {
            m_ContentId = id;
            Tip.text = GameDocument.Instance.StrLib[m_ContentId];
        }
    }
}