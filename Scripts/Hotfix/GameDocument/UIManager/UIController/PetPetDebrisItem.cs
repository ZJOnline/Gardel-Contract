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
    public partial class PetPetDebrisItem : UIControllerBase, ViewItem
    {
        [UIFieldInit("QualityItemPetVariant")]
        QualityItem QualityItem;
        [UIFieldInit("Num")]
        Text Num;
        [UIFieldInit("petType")]
        Image petType;
        [UIFieldInit("ItemNumImage")]
        Image ItemNumImage;
        [UIFieldInit("bottomPetCore")]
        public CImage bottomPetCore;


        private bool isShowNumber = true;
        public bool IsShowNumber
        {
            get => isShowNumber;
            set
            {
                isShowNumber = value;
                if (!isShowNumber)
                {
                    ItemNumImage.gameObject.SetActive(false);
                }
            }
        }
        public GameObject GameObject => gameObject;

        protected override void OnAwake()
        {
        }

        public void SetInfo(RewardView rewardView)
        {
            if (rewardView.Type != RewardTypeEnum.RtePetFragment)
            {
                Debug.Log("RewardView不是碎片");
                return;
            }
            if (IsShowNumber)
            {
                Num.text = rewardView.Num.ToKMString();
                Num.gameObject.SetActive(rewardView.Num > 0);
                ItemNumImage.gameObject.SetActive(rewardView.Num > 0);
            }
            else
            {
                ItemNumImage.gameObject.SetActive(false);
            }

            PetRarity petRarity = rewardView.Quality.GetRarityInfo();
            QualityItem.SetInfo(rewardView.Icon, petRarity.Index, petRarity.IsHightRarity);
            var config = GameDocument.Instance.PetViewManager.PetDebrisFindById(rewardView.Id);
            if (config != null)
            {
                if (config.debristype != 0)
                {
                    petType.gameObject.SetActive(true);
                    petType.SetTypeRes(config.debristype);
                }
                else
                {
                    petType.gameObject.SetActive(false);
                }
                if (config.IsPetCore())
                {
                    bottomPetCore.gameObject.SetActive(true);
                    bottomPetCore.SetSprite(petRarity.Cfg.petcoredecoration);
                }
                else
                {
                    bottomPetCore.gameObject.SetActive(false);
                }
            }
            
        }

        public void SetUIGray()
        {
            petType.SetUIGray();
            QualityItem.SetUIGray();
        }

        public void Recovery()
        {
            petType.Recovery();
            QualityItem.Recovery();
        }

        public void SetNumber(long number)
        {
            Num.text = number.ToKMString();
            Num.gameObject.SetActive(number > 0);
        }

        public void SetInfo(object data)
        {
            SetInfo((RewardView)data);
        }
        public void SetShowRarity(bool isShow)
        {
            QualityItem.SetShowRarity(isShow);
        }
    }
}