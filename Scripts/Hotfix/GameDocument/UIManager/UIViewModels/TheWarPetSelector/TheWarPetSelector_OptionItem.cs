using ETModel;
using ETModel.Proto;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using static ETHotfix.TheWarUtils;

namespace ETHotfix
{
    public class TheWarPetSelector_OptionItem : UIControllerBase, ILoopListItem<IPetDisplay>
    {
        [UIFieldInit("ClickRegion")]
        public Button ClickBtn;
        [UIFieldInit("CommPetItem")]
        public CommPetItem PetItem;
        [UIFieldInit("SelectFlag")]
        public GameObject SelectFlag;
        [UIFieldInit("CoolDown")]
        public Image CoolDownImg;
        [UIFieldInit("remainTime")]
        public Text CoolDownRemainTimeTxt;
        [UIFieldInit("Team")]
        public UnityEngine.GameObject Team;
        [UIFieldInit("Garrison")]
        public UnityEngine.GameObject Garrison;


        public Action<TheWarPetSelector_OptionItem> OnClicked;
        public bool ShowCoolDown
        {
            get => GameDocument.Instance.UIManager.GetUIViewModel<TheWarPetSelector>().ShowCoolDown;
        }

        public IPetDisplay DataContext { get; private set; }
        GPCommon.Timer m_cooldownTimer;

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(OnClick);

            EventManager.Regist(ETModel.EventId.OnPetSelectorChanged, UpdateSelectUI);
        }

        private void OnClick()
        {
            if (DataContext == null) return;
            if (CoolDownImg.gameObject.activeSelf) return;

            OnClicked?.Invoke(this);
        }

        public void SetData(IPetDisplay data)
        {
            DataContext = data;
            PetItem.SetPet(data);
            if (data is TheWarPetDisplay warPetDisplay)
            {
                Garrison.SetActive(warPetDisplay.RawData.IsResident);
                WarTeamType warTeamType = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetPetInTeam(warPetDisplay.RawData);
                Team.SetActive(warTeamType != WarTeamType.WttNull);
            }
            else
            {
                Garrison.SetActive(false);
                Team.SetActive(false);
            }

            UpdateCooldownUI();
            UpdateSelectUI();
        }

        private void UpdateSelectUI()
        {
            var selections = GameDocument.Instance.UIManager.GetUIViewModel<TheWarPetSelector>().MutiSelections;
            SelectFlag.SetActiveEx(selections.Contains(DataContext));
        }

        protected override void OnHide()
        {
            if (m_cooldownTimer != null)
            {
                m_cooldownTimer.TryKill();
                m_cooldownTimer = null;
            }
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(ETModel.EventId.OnPetSelectorChanged, UpdateSelectUI);
        }

        private void UpdateCooldownUI()
        {
            if (DataContext == null || !ShowCoolDown)
            {
                CoolDownImg.gameObject.SetActiveEx(false);
                if (m_cooldownTimer != null)
                {
                    m_cooldownTimer.TryKill();
                    m_cooldownTimer = null;
                }
                return;
            }

            var coolDown = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.GetPetAddCoolDown(long.Parse(DataContext.InsId));
            if (coolDown <= 0)
            {
                CoolDownImg.gameObject.SetActiveEx(false);

                if (m_cooldownTimer != null)
                {
                    m_cooldownTimer.TryKill();
                    m_cooldownTimer = null;
                }
            }
            else
            {
                CoolDownImg.gameObject.SetActiveEx(true);
                CoolDownImg.fillAmount = coolDown / GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.BanishTime * 60f;
                var remainTs = new TimeSpan(0, 0, (int)coolDown);
                CoolDownRemainTimeTxt.text = remainTs.ToAutoHourMinSecString();

                if (m_cooldownTimer == null)
                    m_cooldownTimer = GPCommon.Timer.EndlessRepeat(1, UpdateCooldownUI);
            }
        }
    }
}
