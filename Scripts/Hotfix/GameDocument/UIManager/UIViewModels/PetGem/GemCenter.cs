using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class GemCenter : UIControllerBase,IPetCenterComp
    {
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        [UIFieldInit("PetGemProperty")]
        public UnityEngine.UI.ScrollRect PetGemProperty_ScrollRect;
        [UIFieldInit("PetGemProperty")]
        public ETHotfix.PetGemInfoItem PetGemProperty_PetGemInfoItem;
        [UIFieldInit("NoItemTip")]
        public ETHotfix.NoItemTip NoItemTip;
        [UIFieldInit("fightNumber")]
        public UnityEngine.UI.Text fightNumber_Text;
        [UIFieldInit("fightNumber")]
        public UnityEngine.UI.ContentSizeFitter fightNumber_ContentSizeFitter;
        [UIFieldInit("fightNumber")]
        public Coffee.UIExtensions.UIShiny fightNumber_UIShiny;
        [UIFieldInit("fightNumber")]
        public ETHotfix.RollingAdnShinyNumber fightNumber_RollingAdnShinyNumber;
        [UIFieldInit("EquipGemItem")]
        public UnityEngine.UI.Image EquipGemItem_Image;
        [UIFieldInit("EquipGemItem")]
        public ButtonEx EquipGemItem_ButtonEx;
        [UIFieldInit("EquipGemItem")]
        public ETHotfix.EquipGemItem EquipGemItem_EquipGemItem;
        [UIFieldInit("gemPropertyItem")]
        public UnityEngine.GameObject gemPropertyItem;



        private PetGemInfo CurpetGemInfo;

        private PetInfo CurPetInfo;
        protected override void OnAwake()
        {
            EquipGemItem_EquipGemItem.UnEquipButtoAction = () =>
            {
                if (CurPetInfo != null)
                {
                    GameDocument.Instance.PetGemManager.PetGemUnEquip(CurpetGemInfo.Id, () =>
                    {
                        SetData(CurPetInfo);
                    });
                }
            };
        }
        protected override void OnShow()
        {
            GameDocument.Instance.PetGemManager.OnPetGemEquip += PetGemManager_OnPetGemEquip;
            GameDocument.Instance.PetViewManager.PetUpdate += PetUpdate;
        }

        private void PetUpdate()
        {
            if (CurPetInfo != null)
            {
               // CurPetInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(CurPetInfo.InsId);
                if (CurPetInfo != null)
                {
                    SetData(CurPetInfo,true);
                }
            }

        }

        private void PetGemManager_OnPetGemEquip(string arg1, string arg2)
        {
            SetData(CurPetInfo, true);
        }

        public void SetData(PetInfo petInfo,bool effectFlag=false)
        {
            CurpetGemInfo = null;
            if (petInfo != null)
            {
                CurPetInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petInfo.InsId);
                if (CurPetInfo != null)
                {
                    PetGemInfo petgemInfo = null; ;
                    if (!string.IsNullOrEmpty(CurPetInfo.GemId))
                    {
                        if (GameDocument.Instance.PetGemManager.PetGemInfoDic.ContainsKey(CurPetInfo.GemId))
                        {
                            petgemInfo = GameDocument.Instance.PetGemManager.PetGemInfoDic[CurPetInfo.GemId];
                        }
                    }
                    CurpetGemInfo = petgemInfo;
                    PetGemProperty_PetGemInfoItem.gameObject.SetActive(petgemInfo != null);
                    NoItemTip.gameObject.SetActive(petgemInfo == null);
                    EquipGemItem_EquipGemItem.SetData(CurPetInfo, petgemInfo, effectFlag);
                    if (petgemInfo != null)
                    {

                        PetGemProperty_PetGemInfoItem.SetData(petgemInfo);
                        var noGemPetInfo = new PetInfo();
                        CurPetInfo.CopyTo(noGemPetInfo);
                        noGemPetInfo.petProto.GemId = string.Empty;
                        noGemPetInfo.CalculationAndCreateProperty();
                        var ddd = CurPetInfo.Ability - noGemPetInfo.Ability;
                        fightNumber_RollingAdnShinyNumber.SetNumber(ddd);
                    }
                    else
                    {
                        fightNumber_RollingAdnShinyNumber.SetNumber(0);
                    }
                }
            }
        }
        protected override void OnHide()
        {
            GameDocument.Instance.PetGemManager.OnPetGemEquip -= PetGemManager_OnPetGemEquip;
            GameDocument.Instance.PetViewManager.PetUpdate -= PetUpdate;
        }

        public void ShowAndSetData(PetCommonData petCommonData)
        {
            Show();
            SetData(petCommonData.GetPetInfo());
        }

        public void HideComp()
        {
            Hide();
        }
    }
}