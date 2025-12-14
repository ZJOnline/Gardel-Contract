/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/18 21:25:25
* 文件名：Mist_ResurrectionView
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
    /// 迷雾森林
    /// </summary>
    [UIViewModel("Mist_ResurrectionView", EnumUIType.Window)]
    public partial class Mist_ResurrectionView : UIViewModelBase, IUILateUpdator
    {
        public float checkTime = 0.2f;
        private float lastCheckTime;
        long cdEndTime;
        float buffLife;
        bool isEnable = false;
        float startTime;

        ETModel.Proto.MistVipSkillData rebornSkill = null;
        const string rebornCode = "1";
        const string backSaveRegin = "0";
        protected override void OnAwake()
        {
            ReturnSaveRegion_ButtonEx.onClick.Add(OnReturnSaveRegion);
            ResurrectionBtn_ButtonEx.onClick.Add(OnResurrection);
        }
        //原地复活
        private void OnResurrection()
        {
            GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.UseMistVipSkill(rebornSkill.SkillId, rebornCode);
        }

        //返回安全区域
        private void OnReturnSaveRegion()
        {
            ReturnSaveRegion();
        }
        void ReturnSaveRegion()
        {
            GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.UseMistVipSkill(rebornSkill.SkillId, backSaveRegin);
        }
        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.UseMistSkill, OnUseSkill);
        }

        private void OnUseSkill(object obj, object isUse)
        {
            if (isUse is bool useSkill && useSkill)
            {
                if (rebornSkill != null && obj is int skillId && skillId == rebornSkill.SkillId)
                {
                    Hide();
                }
            }
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.UseMistSkill, OnUseSkill);
            isEnable = false;
        }
        public void SetCD(float buffLife)
        {
            rebornSkill = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetSkillByType(MistSkillType.Reborn);
            if (rebornSkill != null)
            {
                cdEndTime = rebornSkill.ExpireTimestamp;
            }
            else
            {
                Debug.LogError("not find reborn skill in GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistVipSkill");
            }
            this.buffLife = buffLife;
            isEnable = true;
            startTime = Time.time;
        }

        public void OnLateUpdate()
        {
            if (!isEnable)
                return;
            if (Time.time - lastCheckTime >= checkTime)
            {
                lastCheckTime = Time.time;
                int countDown = (int)(buffLife - (Time.time - startTime));
                if (countDown <= 0)
                {
                    ReturnSaveRegion();
                    countDown = 0;
                    return;
                }
                countDownText.text = string.Format(ColorStringUtil.Kuohao, countDown);
                var resurrectionCdCountDown = (cdEndTime - CommonTools.CurrentTimestamp) / 1000;
                bool isSkillCdIng = resurrectionCdCountDown > 0;//cd还没冷却
                if (isSkillCdIng)
                {
                    if (ResurrectionBtn_ButtonEx.interactable)
                        ResurrectionBtn_ButtonEx.interactable = false;
                    ResurrectionCdTime.gameObject.SetActive(true);
                    ResurrectionCdTime.text = ((int)(resurrectionCdCountDown)).ToString();
                }
                else
                {
                    if (!ResurrectionBtn_ButtonEx.interactable)
                        ResurrectionBtn_ButtonEx.interactable = true;
                    ResurrectionCdTime.gameObject.SetActive(false);
                }
            }
        }
    }
}