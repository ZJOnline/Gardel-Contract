using ETHotfix.Proto;
using ETModel;
using GameClass;
using System;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("BattleDetailView", EnumUIType.Window)]
    public partial class BattleDetailView : UIViewModelBase
    {
        private BattleStatisticData m_detailData;
        private int m_observeCamp;
        private bool m_enablePlayback;
        private Action m_playbackAction;
        private Action m_UIHideCallback;

        protected override void OnAwake()
        {
            Btn_Exist_ButtonEx.onClick.Add(Hide);
            Btn_Replay_ButtonEx.onClick.Add(OnClickReplay);
        }

        private void OnClickReplay()
        {
            if (!m_enablePlayback) return;

            m_playbackAction?.Invoke();
        }

        public void SetupData(BattleStatisticData detailData, int observeCamp, bool enablePlayback, Action playbackAction, Action UIHideCallback)
        {
            m_detailData = detailData;
            m_observeCamp = observeCamp;
            m_enablePlayback = enablePlayback;
            m_playbackAction = playbackAction;

            Btn_Replay_ButtonEx.gameObject.SetActive(m_enablePlayback);
            
            UpdateUI();

            this.m_UIHideCallback = UIHideCallback;
        }

        private void UpdateUI()
        {
            TitleTxt_LocalizationText.text = GameDocument.Instance.FightConfigManager.GetFightMakeName(m_detailData.FightMakeId);

            var allData = m_detailData.PlayerDataList.SelectMany(p => p.PetDataList).Select(d => d.StatisticData);
            long maxDamage = allData.Max(data => data.Damage);
            long maxCure = allData.Max(data => data.Cure);
            long maxDamaged = allData.Max(data => data.Damage);

            foreach (var player in m_detailData.PlayerDataList)
            {
                BattleResultEnum result = GetRestule(player.Camp, m_detailData.WinnerCamp);
                if (player.Camp == m_observeCamp)
                {
                    LeftPanel.SetData(player, result, true, maxDamage, maxCure, maxDamaged);
                }
                else
                {
                    RightPanel.SetData(player, result, false, maxDamage, maxCure, maxDamaged);
                }
            }
        }

        private BattleResultEnum GetRestule(int playerCamp, int winnerCamp)
        {
            if (winnerCamp == -1)
            {
                return BattleResultEnum.Draw;
            }
            else if (winnerCamp == playerCamp)
            {
                return BattleResultEnum.Win;
            }
            else
            {
                return BattleResultEnum.Lose;
            }
        }


        protected override void OnHide()
        {
            m_UIHideCallback?.Invoke();
        }
    }
}
