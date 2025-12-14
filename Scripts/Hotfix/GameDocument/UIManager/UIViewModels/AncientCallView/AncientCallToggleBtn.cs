using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    public class AncientCallToggleBtn : UIControllerBase
    {
        [UIFieldInit("NotChoes")]
        public CImage NotChoes;
        [UIFieldInit("NotChoesTitle")]
        public GameClass.UI.LocalizationText NotChoesTitle;
        [UIFieldInit("Choes")]
        public CImage Choes;
        [UIFieldInit("ChoesTitle")]
        public GameClass.UI.LocalizationText ChoesTitle;
        [UIFieldInit("Disable")]
        public CImage Disable;
        [UIFieldInit("DisableTitle")]
        public GameClass.UI.LocalizationText DisableTitle;
        [UIFieldInit("ToggleItem")]
        public SimpleRaycast ToggleItem_SimpleRaycast;
        [UIFieldInit("ToggleItem")]
        public ButtonEx ToggleItem_ButtonEx;
        [UIFieldInit("NotChoesTitleIcon")]
        public CImage NotChoesTitleIcon;
        [UIFieldInit("ChoesTitleIcon")]
        public CImage ChoesTitleIcon;
        [UIFieldInit("DisableTitleIcon")]
        public CImage DisableTitleIcon;

        public void SetChoosen()
        {
            Choes.gameObject.SetActiveEx(true);
            NotChoes.gameObject.SetActiveEx(false);
            Disable.gameObject.SetActiveEx(false);
        }

        public void SetNotChoosen()
        {
            Choes.gameObject.SetActiveEx(false);
            NotChoes.gameObject.SetActiveEx(true);
            Disable.gameObject.SetActiveEx(false);
        }

        public void SetDisable()
        {
            Choes.gameObject.SetActiveEx(false);
            NotChoes.gameObject.SetActiveEx(false);
            Disable.gameObject.SetActiveEx(true);
        }
    }
}
