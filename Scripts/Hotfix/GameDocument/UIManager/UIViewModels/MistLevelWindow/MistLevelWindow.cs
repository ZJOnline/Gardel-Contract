using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using ETModel.Proto;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("MistLevelWindow", EnumUIType.Window)]
    public partial class MistLevelWindow : UIViewModelBase
    {
        private Action m_comfirmCallback;
        private bool m_needBuyTicket;

        protected override void OnAwake()
        {
            OkBtn_ButtonEx.onClick.Add(OnClickOKButton);
            CancelBtn_ButtonEx.onClick.Add(Hide);
            CloseBtn.onClick.Add(Hide);
        }

        protected override void OnHide()
        {
            m_comfirmCallback = null;
            if (MistBattleEnvironment.Instance != null && MistBattleEnvironment.Instance.LocalPlayer != null)
            {
                MistBattleEnvironment.Instance.LocalPlayer.IsWaitingComfirmSwitchMap = false;
            }
        }

        public void AskEnterMap(int mapId, Action comfirmCallback)
        {
            m_comfirmCallback = comfirmCallback;
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistWorldMapConfig>()["mapid"][mapId];
            if (conf != null)
            {
                LevelInfoNode_ContentSizeFitter.gameObject.SetActiveEx(true);
                LevelInfoText.text = string.Format(GameDocument.Instance.StrLib[2500], conf.level, GameDocument.Instance.StrLib[conf.mapname]);
                BattlePower.text = conf.battlepower.ToKMString();
            }
            else
            {
                LevelInfoNode_ContentSizeFitter.gameObject.SetActiveEx(false);
            }

            string tipContent = null;
            consumeBar_ConsumeBar.gameObject.SetActive(false);
            freeTicketTip_Text.gameObject.SetActive(false);
            m_needBuyTicket = false;
            if (GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.DailyFreeEntryCount > 0)
            {
                tipContent = GameDocument.Instance.StrLib[2591];
                freeTicketTip_Text.gameObject.SetActive(true);
                //freeTicketTip_Text.text = $"{GameDocument.Instance.StrLib[195]}{GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.DailyFreeEntryCount}/{GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.DailyFreeEntryCountMax}";
                ComfirmText.text = GameDocument.Instance.StrLib[2013];

            }
            else if (GameDocument.Instance.BagManager.GetItemNumber(1100) > 0)
            {
                tipContent = GameDocument.Instance.StrLib[2592];
                consumeBar_ConsumeBar.gameObject.SetActive(true);
                consumeBar_ConsumeBar.SetRewardView(new RewardView(RewardTypeEnum.RteItem, 1100, 1), true, true);
                ComfirmText.text = GameDocument.Instance.StrLib[2013];
            }
            else
            {
                tipContent = GameDocument.Instance.StrLib[2593];
                consumeBar_ConsumeBar.gameObject.SetActive(true);
                consumeBar_ConsumeBar.SetRewardView(new RewardView(GameDocument.Instance.GameConfig.mistentryticketprice), true, true);
                m_needBuyTicket = true;
                ComfirmText.text = GameDocument.Instance.StrLib[2100];
            }
            ContentText.text = tipContent;
        }

        private async void OnClickOKButton()
        {
            if (m_needBuyTicket)
            {
                //if (ResUtil.TryUseResNotShowTip(GameDocument.Instance.GameConfig.mistentryticketprice))
                //{
                //    var response = await ETModel.Proto.MessageSendHelper.CsBuymisttickitem(new CS_BuyMistTickItem { BuyNum = 1 });
                //    if (response.RetCode == MistRetCode.MrcSuccess)
                //        m_comfirmCallback?.Invoke();
                //    else
                //        TipsView.ShowTipsView(response.RetCode);
                //}
            }
            else
            {
                m_comfirmCallback?.Invoke();
            }
        }
    }
}
