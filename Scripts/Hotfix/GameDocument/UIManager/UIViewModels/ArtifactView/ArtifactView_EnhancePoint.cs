using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using FightLogic_Hotfix.Scripts.Data;
using GPCommon;

namespace ETHotfix
{
    public class ArtifactView_EnhancePoint : UIControllerBase
    {
        [UIFieldInit("effectNode")]
        public GameObject EffectNode;
        [UIFieldInit("propertyName")]
        public Text propertyNameTxt;
        [UIFieldInit("PropertyIcon")]
        public Image PropertyIcon;
        [UIFieldInit("ClickRegion")]
        public Button ClickRegion;

        public ArtifactView_PageEnhance HostPage { get; private set; }
        public ArtifactObject.EnhancePoint DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickRegion.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            HostPage.OnClickEnhance();
        }

        public void ShowActiveEffect()
        {
            EffectNode.SetActiveEx(true);
        }

        public void SetData(ArtifactObject.EnhancePoint current, ArtifactView_PageEnhance hostPage)
        {
            HostPage = hostPage;
            DataContext = current;

            ArtifactProperty property = default;

            if (current.EnableLevelUp)
            {
                var nextEp = current.SetLevel(current.Level + 1);
                if (nextEp.Config != null)
                {
                    property = current.SetLevel(current.Level + 1).EnhanceProperties[0];
                    ClickRegion.interactable = true;
                    PropertyIcon.gameObject.SetActiveEx(true);
                    propertyNameTxt.gameObject.SetActiveEx(true);
                    EffectNode.SetActiveEx(true);
                }
                else
                {
                    property = current.EnhanceProperties[0];

                    PropertyIcon.gameObject.SetActiveEx(true);
                    propertyNameTxt.gameObject.SetActiveEx(true);
                    EffectNode.SetActiveEx(false);
                }
            }
            else
            {
                ClickRegion.interactable = false;
                if (current.Level >= hostPage.DataContext.EnhanceLevel)
                {
                    property = current.EnhanceProperties[0];

                    PropertyIcon.gameObject.SetActiveEx(true);
                    propertyNameTxt.gameObject.SetActiveEx(true);
                    EffectNode.SetActiveEx(false);
                }
                else
                {
                    PropertyIcon.gameObject.SetActiveEx(false);
                    propertyNameTxt.gameObject.SetActiveEx(false);
                    EffectNode.SetActiveEx(false);

                }
            }

            if (PropertyIcon.gameObject.activeSelf)
                PropertyIcon.SetSprite(GetPropertyIcon((PetProperty)property.PropertyType));
            if (propertyNameTxt.gameObject.activeSelf)
                propertyNameTxt.text = $"{GameDocument.Instance.StrLib[property.PropertyName]}<color=#00ff00>+{property.PropertyValue}</color>";
        }

        string GetPropertyIcon(PetProperty propertyType)
        {
            switch (propertyType)
            {
                case PetProperty.Attack: return UISpriteLoader.ArtifactView._shenqi_qianghua_gongji;
                case PetProperty.Defensive: return UISpriteLoader.ArtifactView._shenqi_qianghua_fangyu;
                case PetProperty.Health: return UISpriteLoader.ArtifactView._shenqi_qianghua_shengming;
                default: return string.Empty;
            }
        }
    }
}
