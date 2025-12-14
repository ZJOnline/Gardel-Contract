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
    public partial class EquipGemItem : UIControllerBase
    {

        [UIFieldInit("UnEquipButtonEx")]
        public UnityEngine.UI.Image UnEquipButtonEx_Image;
        [UIFieldInit("UnEquipButtonEx")]
        public ButtonEx UnEquipButtonEx_ButtonEx;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        [UIFieldInit("addImage")]
        public UnityEngine.UI.Image addImage_Image;
        [UIFieldInit("addImage")]
        public DG.Tweening.DOTweenAnimation addImage_DOTweenAnimation;
        [UIFieldInit("addImage")]
        public ETHotfix.AddImage addImage_AddImage;
        [UIFieldInit("petGemItem")]
        public ETHotfix.PetGemItem petGemItem;
        [UIFieldInit("EquipGemItem")]
        public UnityEngine.UI.Image EquipGemItem_Image;
        [UIFieldInit("EquipGemItem")]
        public ButtonEx EquipGemItem_ButtonEx;
        [UIFieldInit("Lock")]
        public UnityEngine.GameObject Lock;
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText;


        public PetGemInfo CurPetGemInfo;
        public Action UnEquipButtoAction;
        public PetInfo CurPetInfo;

        private int unlockLv;
        protected override void OnAwake()
        {

            EquipGemItem_ButtonEx.onClick.Add(() =>
            {
                if (CurPetInfo != null && CurPetGemInfo == null)
                {
                    GameDocument.Instance.UIManager.ShowUI<PetSelectPetGemView>().SetData(CurPetInfo);
                }
            });

            petGemItem.clickAction = (it) =>
            {
                if (CurPetInfo != null&& CurPetGemInfo!=null)
                    GameDocument.Instance.UIManager.ShowUI<PetGemAttributeTip>().SetData(CurPetInfo, CurPetGemInfo,false);
            };


            UnEquipButtonEx_ButtonEx.onClick.Add(() =>
            {
                UnEquipButtoAction?.Invoke();
            });

            unlockLv= GameDocument.Instance.GameConfig.voidstoneunlocklvl;
        }

        public void SetData(PetInfo petInfo, PetGemInfo petGem,bool effectFlag=false)
        {
            CurPetInfo = petInfo;
            CurPetGemInfo = petGem;
            if (petGem != null)
            {
                petGemItem.gameObject.SetActive(true);
                petGemItem.SetData(petGem);
                UnEquipButtonEx_Image.gameObject.SetActive(petGem != null);
            }
            else
            {
                petGemItem.gameObject.SetActive(false);
                UnEquipButtonEx_Image.gameObject.SetActive(petGem != null);
            }
            if (petGem!=null&& effectFlag)
            {
                StartCoroutine(PlayEffect());
            }
          
            EquipGemItem_ButtonEx.interactable = CurPetInfo.Level >= unlockLv;
            addImage_AddImage.gameObject.SetActive(CurPetInfo.Level >= unlockLv);
            Lock.gameObject.SetActive(CurPetInfo.Level < unlockLv);
            LocalText.text = string.Format(GameDocument.Instance.StrLib[1601], unlockLv);
        }

        private IEnumerator PlayEffect()
        {
            effect.SetActive(true);
            yield return new WaitForSeconds(1f);
            effect.SetActive(false);

        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
    }
}