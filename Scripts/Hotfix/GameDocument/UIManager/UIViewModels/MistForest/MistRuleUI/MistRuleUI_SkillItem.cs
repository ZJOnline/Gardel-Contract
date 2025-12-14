/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/19 17:35:15
* 文件名：MistRuleUI_SkillItem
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
    public enum MistSkillType
    {
        /// <summary>
        /// 传送
        /// </summary>
        Transfer = 1,
        /// <summary>
        /// 寻宝猎人
        /// </summary>
        TreasureHunter = 2,
        /// <summary>
        /// 复活
        /// </summary>
        Reborn = 3
    }
    /// <summary>
    ///  迷雾森林技能item
    /// </summary>
    public class MistRuleUI_SkillItem : UIControllerBase, IUIPool<MistSkillData>
    {
        [UIFieldInit("icon")]
        public CImage icon_Image;
        [UIFieldInit("icon")]
        public ButtonEx icon_ButtonEx;
        [UIFieldInit("skillName")]
        public GameClass.UI.LocalizationText skillName_LocalizationText;
        [UIFieldInit("skillName")]
        public UnityEngine.UI.ContentSizeFitter skillName_ContentSizeFitter;
        [UIFieldInit("skillName")]
        public UnityEngine.UI.Outline skillName_Outline;
        [UIFieldInit("cd")]
        public GameClass.UI.LocalizationText cd_LocalizationText;
        [UIFieldInit("cd")]
        public ETHotfix.CountDownPlayerCtrl cd_CountDownPlayerCtrl;
        [UIFieldInit("cd")]
        public UnityEngine.UI.ContentSizeFitter cd_ContentSizeFitter;
        [UIFieldInit("skillStack")]
        public UnityEngine.UI.Text skillStack;



        protected override void OnAwake()
        {
            icon_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            switch ((MistSkillType)m_data.Cfg.type)
            {
                case MistSkillType.Transfer:
                    GameDocument.Instance.UIManager.ShowUI<MistForestMinimapView>().OpenTeleporter();
                    break;
                case MistSkillType.TreasureHunter:
                    GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.UseMistVipSkill(m_data.Proto.SkillId, string.Empty);
                    GameDocument.Instance.UIManager.ShowUI<MistForestMinimapView>();
                    break;
                case MistSkillType.Reborn:
                    break;
                default:
                    break;
            }

        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.UseMistSkill, OnUseMistSkill);
        }


        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.UseMistSkill, OnUseMistSkill);
        }
        MistSkillData m_data;

        private void OnUseMistSkill(object obj,object isUse)
        {
            if ((obj is int id) && (id == m_data.Proto.SkillId))
            {
                SetView();
            }
        }

        private void SetView()
        {
            if (m_data.Proto.ExpireTimestamp == 0)
            {
                cd_CountDownPlayerCtrl.Hide();
            }
            else
            {
                cd_CountDownPlayerCtrl.Show();
                cd_CountDownPlayerCtrl.SetEndTime(m_data.Proto.ExpireTimestamp, (s) =>
                {
                    return TimeSpan.FromMilliseconds(s).ToMinuteSecondString();
                });
                icon_ButtonEx.interactable = m_data.Proto.ExpireTimestamp < CommonTools.CurrentTimestamp;
            }
            icon_Image.SetSprite(m_data.Cfg.icon);
            skillName_LocalizationText.text = GameDocument.Instance.StrLib[m_data.Cfg.name];
            if (m_data.Proto.SkillStack > 1)
            {
                skillStack.text = m_data.Proto.SkillStack.ToString();
            }
            icon_ButtonEx.interactable = m_data.Proto.SkillStack > 0;
            skillStack.gameObject.SetActive(m_data.Proto.SkillStack > 1);
        }

        public void PoolSetData(MistSkillData data)
        {
            m_data = data;
            SetView();
        }
    }
}