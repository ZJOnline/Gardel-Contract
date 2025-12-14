/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/2/10 19:39:55
* 文件名：MistChooseBusinessMessageBox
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
    /// 贪欲商人进入界面
    /// </summary>
    [UIViewModel("MistBusinessEntranceMessageBox", EnumUIType.Window)]
    public partial class MistBusinessEntranceMessageBox : UIViewModelBase
    {
        long m_targetId;
        protected override void OnAwake()
        {
            //ContentText.text = GameDocument.Instance.StrLib[6272];
            Title_LocalizationText.text = GameDocument.Instance.StrLib[333];
        }
        protected override void OnShow()
        {
            CloseBtn.onClick.Add(Hide);
            CancelBtn_ButtonEx.onClick.Add(Hide);
            OkBtn_ButtonEx.onClick.Add(OnClick);
            EventManager.Regist(HotfixEventId.MistLocalPlayerStaminaChanged, UpdateUI);
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistLocalPlayerStaminaChanged, UpdateUI);
        }
        protected override void OnClickMask()
        {

        }
        private void OnClick()
        {
            var npcUnit = MistBattleEnvironment.Instance.UnitSystem.GetUnitById(m_targetId);
            int needStamina = npcUnit == null ? 0 : npcUnit.NeedStamina;
            if (ResUtil.TryUseResNotShowTip((int)RewardTypeEnum.RteMistStamina, 0, needStamina))
            {
                MistBattleEnvironment.Instance.EventInvoker.StartBusinessManGame(m_targetId);
            }
            Hide();
        }



        private void UpdateUI()
        {
            var npcUnit = MistBattleEnvironment.Instance.UnitSystem.GetUnitById(m_targetId);
            int needStamina = npcUnit == null ? 0 : npcUnit.NeedStamina;
            consumeBar_ConsumeBar.SetInfo((int)RewardTypeEnum.RteMistStamina, 0, needStamina, true, true);
        }

        public void SetInfo(long targetId)
        {
            m_targetId = targetId;
            var npcUnit = MistBattleEnvironment.Instance.UnitSystem.GetUnitById(targetId);
            int needStamina = npcUnit == null ? 0 : npcUnit.NeedStamina;
            consumeBar_ConsumeBar.SetInfo((int)RewardTypeEnum.RteMistStamina, 0, needStamina, true, true);
            var faiedRewardList = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetBusinessManLoseRewardList(npcUnit.ConfigId);
            var failedRewardView = faiedRewardList[0];
            failedRewardName.text = failedRewardView.Name;
            failedReward.SetData(failedRewardView);
            for (int i = 0; i < winRewards.Count; i++)
            {
                var winRewardList = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetBusinessManRewardList(npcUnit.ConfigId, i + 1);
                var winReward = winRewardList[0];
                winRewards[i].SetData(winReward);
                winRewardNames[i].text = winReward.Name;
            }


        }
    }
}