using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    [UIViewModel("TheWarPlayerConsole", EnumUIType.Window)]
    public partial class TheWarPlayerConsole : UIViewModelBase
    {
        private TheWarPlayerConsole_PetLibPage m_petLibPage;
        private TheWarPlayerConsole_PetLibPage PetLibPage
        {
            get
            {
                if (m_petLibPage == null)
                    m_petLibPage = CreateChildController<TheWarPlayerConsole_PetLibPage>(UIControllerBase.AssetList.PetLibPage, PageRoot.transform);
                return m_petLibPage;
            }
        }

        private TheWarPlayerConsole_JobtilePage m_jobTilePage;
        private TheWarPlayerConsole_JobtilePage JobTilePage
        {
            get
            {
                if (m_jobTilePage == null)
                    m_jobTilePage = CreateChildController<TheWarPlayerConsole_JobtilePage>(UIControllerBase.AssetList.JobtilePage, PageRoot.transform);
                return m_jobTilePage;
            }
        }

        private TheWarPlayerConsole_EquipPage m_equipPage;
        private TheWarPlayerConsole_EquipPage EquipPage
        {
            get
            {
                if (m_equipPage == null)
                    m_equipPage = CreateChildController<TheWarPlayerConsole_EquipPage>(UIControllerBase.AssetList.EquipPage, PageRoot.transform);
                return m_equipPage;
            }
        }

        protected override void OnWillShow() { }

        public enum PageEnum
        {
            Jobtile, Pet, Equipment
        }

        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(Hide);
            Toggle_Equipment_Toggle.onValueChanged.Add(ToggleHandle_Equipment);
            Toggle_Jobtile_Toggle.onValueChanged.Add(ToggleHandle_Jobtile);
            Toggle_Pet_Toggle.onValueChanged.Add(ToggleHandle_Pet);
        }

        private void ToggleHandle_Pet(bool state)
        {
            if (state) PetLibPage.Show();
            else PetLibPage.Hide();
        }

        private void ToggleHandle_Jobtile(bool state)
        {
            if (state) JobTilePage.Show();
            else JobTilePage.Hide();
        }

        private void ToggleHandle_Equipment(bool state)
        {
            if (state) EquipPage.Show();
            else EquipPage.Hide();
        }

        public void SetupPage(PageEnum pageEnum)
        {
            switch (pageEnum)
            {
                case PageEnum.Equipment:
                    Toggle_Equipment_Toggle.isOn = true; break;
                case PageEnum.Jobtile:
                    Toggle_Jobtile_Toggle.isOn = true; break;
                case PageEnum.Pet:
                    Toggle_Pet_Toggle.isOn = true; break;
            }
        }
    }
}
