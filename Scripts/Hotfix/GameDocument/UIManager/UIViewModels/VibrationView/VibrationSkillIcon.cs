/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/12 14:03:23
* 文件名：VibrationSkillIcon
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
    /// 
    /// </summary>
    public class VibrationSkillIcon : UIControllerBase, ILoopListItem<VibrationInfo>
    {
        [UIFieldInit("skillIcon")]
        public CImage skillIcon;
        [UIFieldInit("btn")]
        public CImage btn_Image;
        [UIFieldInit("btn")]
        public ButtonEx btn_ButtonEx;
        VibrationInfo m_data;
        int m_petid = 0;
        protected override void OnAwake()
        {
            btn_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            GameDocument.Instance.UIManager.ShowUI<VibrationBuffView>().SetInfo(m_data, m_petid);
        }

        public void SetData(VibrationInfo info)
        {
            m_data = info;
            skillIcon.SetSprite(m_data.Cfg.icon);
        }

        public void SetTargetPetId(int petid)
        {
            m_petid = petid;
        }
    }
}