using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class MistRuleUI_CallBossBtn : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("rootBtn")]
        public CImage rootBtn_Image;
        [UIFieldInit("rootBtn")]
        public ButtonEx rootBtn_ButtonEx;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Text Num;

        private MistBattleManager m_battleManager => GameDocument.Instance.MistBattleManager;
        private PlayerUnit m_localPlayer;
        private PlayerUnit LocalPlayer
        {
            get { return m_localPlayer; }
            set
            {
                m_localPlayer = value;
            }
        }
        protected override void OnAwake()
        {
            rootBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MistCallBossView>();
            });

        }

        protected override void OnShow()
        {
            LocalPlayer = m_battleManager.MistEnv.LocalPlayer;
            EventManager.Regist(EventId.OnMistUnitSafeRegionStateChanged, SunmmonEvilChange);
            EventManager.Regist(EventId.HiddenEvilIdChange, SunmmonEvilChange);
            EventManager.Regist(EventId.CrossArenaVipChange, SunmmonEvilChange);
            GameDocument.Instance.MistBattleManager.MistEnv.LocalPlayer.OnPropertyChangedEvent += LocalPlayer_OnPropertyChangedEvent;
        }


        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistUnitSafeRegionStateChanged, SunmmonEvilChange);
            EventManager.UnRegist(EventId.HiddenEvilIdChange, SunmmonEvilChange);
            EventManager.UnRegist(EventId.CrossArenaVipChange, SunmmonEvilChange);
            GameDocument.Instance.MistBattleManager.MistEnv.LocalPlayer.OnPropertyChangedEvent -= LocalPlayer_OnPropertyChangedEvent;
        }

        private void LocalPlayer_OnPropertyChangedEvent(ETModel.Proto.MistUnitPropTypeEnum prop, long oldValue, long newValue)
        {
            if (prop == ETModel.Proto.MistUnitPropTypeEnum.MuptJewelryCount)
            {
                SunmmonEvilChange();
                int needNum = GameVipSeting.Mist_CallBossSummonnum;
                if (oldValue < needNum && newValue >= needNum)
                {
                    OnAlertCombineCollection();
                }
            }
        }

        private void SunmmonEvilChange()
        {
            rootBtn_ButtonEx.gameObject.SetActive(!LocalPlayer.IsInSafeRegion && (LocalPlayer.JewelryCount > 0 || LocalPlayer.HiddenEvilId > 0));
            Num.text = GameVipSeting.Mist_CallBossSummonnum.TargetColorByConCom(LocalPlayer.JewelryCount);
        }

        private void OnAlertCombineCollection()
        {
            var costNum = GameVipSeting.Mist_CallBossSummonnum;
            var tip = string.Format(GameDocument.Instance.StrLib[2678], costNum);
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], tip, MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
            {
                if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                {
                    GameDocument.Instance.UIManager.ShowUI<MistCallBossView>();
                }
            }, GameDocument.Instance.StrLib[2679]);
        }

        public void Refresh()
        {
            SunmmonEvilChange();
        }
    }
}
