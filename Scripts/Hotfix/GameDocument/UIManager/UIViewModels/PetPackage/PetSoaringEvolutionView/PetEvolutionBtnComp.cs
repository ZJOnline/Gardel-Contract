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
    public class PetEvolutionBtnComp : UIControllerBase
    {
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;
        [UIFieldInit("Btn")]
        public CImage Btn_Image;
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText;


        IPetDisplay m_petInfo;
        string format;
        protected override void OnAwake()
        {
            Btn_ButtonEx.onClick.Add(OnClick);
            format = GameDocument.Instance.StrLib[8890] + "+{0}";
        }

        private void OnClick()
        {
            GameDocument.Instance.UIManager.ShowUI<PetSoaringEvolutionView>().SetInfo(m_petInfo);
        }

        private void InitPetInfo(IPetDisplay petInfo)
        {
            m_petInfo = petInfo;
            RefreshView();
        }

        public void SetInfo(IPetDisplay petInfo)
        {
            InitPetInfo(petInfo);
        }
        void RefreshView()
        {
            if (m_petInfo.EvolveLv > 0)
            {
                LocalText.gameObject.SetActive(true);
                LocalText.text = string.Format(format, m_petInfo.EvolveLv);
            }
            else
            {
                LocalText.gameObject.SetActive(true);
                LocalText.text = GameDocument.Instance.StrLib[8890];
            }
            Btn_ButtonEx.gameObject.SetActive(GameDocument.Instance.PetViewManager.EvolveAgent.CanEvolve(m_petInfo.Id));
        }
    }
}