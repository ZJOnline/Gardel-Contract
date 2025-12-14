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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public partial class RewardPetItem : UIControllerBase, ViewItem, IUIPool<IPetDisplay>
    {
        public ButtonEx RewardPetItem_ButtonEx;

        [UIFieldInit("petLevel")]
        public UnityEngine.UI.Text petLevel_Text;
        [UIFieldInit("petLevel")]
        public UnityEngine.UI.Outline petLevel_Outline;
        [UIFieldInit("petType")]
        public CImage petType;
        [UIFieldInit("QualityItem")]
        public ETHotfix.QualityItem QualityItem;
        [UIFieldInit("bottomPetCore")]
        public CImage bottomPetCore;
        [UIFieldInit("ItemNumImage")]
        public CImage ItemNumImage_Image;
        [UIFieldInit("ItemNumImage")]
        public UnityEngine.UI.HorizontalLayoutGroup ItemNumImage_HorizontalLayoutGroup;
        [UIFieldInit("ItemNumImage")]
        public UnityEngine.UI.ContentSizeFitter ItemNumImage_ContentSizeFitter;
        [UIFieldInit("ItemNumImage")]
        public UnityEngine.UI.LayoutElement ItemNumImage_LayoutElement;
        [UIFieldInit("Num")]
        public GameClass.UI.LocalizationText Num_LocalizationText;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Outline Num_Outline;


        public bool IsShowNumber { get; set; }
        public GameObject GameObject => gameObject;
         
        protected override void OnAwake()
        {
            RewardPetItem_ButtonEx = gameObject.GetComponent<ButtonEx>();
            if (RewardPetItem_ButtonEx != null)
            {
                RewardPetItem_ButtonEx.onClick.Add(OnItemClick);
            }
        }
        public void SetPet(IPetDisplay petDisplay)
        {
            SetNumber(1);
            petdata = petDisplay;
            if (petDisplay == null) return;

            petType.SetTypeRes(petDisplay.PetType);
            if (petDisplay.Level > 0)
            {
                petLevel_Text.gameObject.SetActive(true);
                petLevel_Text.text = CommonTools.GetLvlString(petDisplay.Level);
            }
            else
            {
                petLevel_Text.gameObject.SetActive(false);
            }
            PetRarity petRarity = petDisplay.Rarity.GetRarityInfo();

            string icon = GameDocument.Instance.PetViewManager.GetPetHeadIcon(petDisplay.PetConfig, petDisplay.EvolveLv);
            QualityItem.SetInfo(icon, petRarity.Index, petRarity.IsHightRarity);
            if (petDisplay.PetConfig.IsPetCore())
            {
                bottomPetCore.gameObject.SetActive(true);
                bottomPetCore.SetSprite(petRarity.Cfg.petcoredecoration);
            }
            else
            {
                bottomPetCore.gameObject.SetActive(false);
            }
        }
        public void SetUIGray()
        {
            QualityItem.SetUIGray();
            petType.SetUIGray();
        }

        public void Recovery()
        {
            QualityItem.Recovery();
            petType.Recovery();
        }

        public void SetNumber(long number)
        {
            if (!IsShowNumber)
            {
                ItemNumImage_Image.gameObject.SetActive(false);
                return;
            }
            if (number <= 1)
            {
                ItemNumImage_Image.gameObject.SetActive(false);
            }
            else
            {
                ItemNumImage_Image.gameObject.SetActive(true);
            }
            Num_LocalizationText.text = number.ToKMString();
        }



        public void SetInfo(object data)
        {
            if (data is RewardView reward)
            {
                if (reward.ExtraParameter is IPetDisplay display)
                {
                    SetPet(display);
                    SetNumber(reward.Num);
                }
            }
            else if (data is IPetDisplay pet)
            {
                SetPet(pet);               
            }
        }
        public void SetShowRarity(bool isShow)
        {
            QualityItem.SetShowRarity(isShow);
        }

        public void PoolSetData(IPetDisplay data)
        {
            SetPet(data);
        }

        #region 从编队跳转过来要点击打开图鉴查看界面
        private IPetDisplay petdata;
        private bool showclick = false;
        public void IsShowClick(bool show)
        {
            showclick = show;
        }

        private void OnItemClick()
        {
            if (showclick)
            {
                GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(petdata.Id);
            }
        }
        #endregion
    }
}