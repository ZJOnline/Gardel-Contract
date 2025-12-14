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
    public partial class SimpleGemItem : UIControllerBase, ViewItem
    {
        [UIFieldInit("QualityItem")]
        public ETHotfix.QualityItem QualityItem;
        [UIFieldInit("Num")]
        public GameClass.UI.LocalizationText Num_LocalizationText;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Outline Num_Outline;
        [UIFieldInit("Level")]
        public UnityEngine.UI.Text Level_Text;
        [UIFieldInit("Level")]
        public UnityEngine.UI.Outline Level_Outline;
        [UIFieldInit("PetLevelStar")]
        public ETHotfix.PetLevelStar PetLevelStar_PetLevelStar;
        [UIFieldInit("PetLevelStar")]
        public UnityEngine.UI.HorizontalLayoutGroup PetLevelStar_HorizontalLayoutGroup;

        public bool IsShowNumber { get; set; }
        public GameObject GameObject => gameObject;

        public void SetInfo(RewardView view)
        {
            SetNumber(view.Num);

            PetGemConfig config = GameDocument.Instance.PetGemManager.FindPetGemConfigById(view.Id);
            Level_Text.gameObject.SetActive(config != null&& config.lv>0);
            PetLevelStar_PetLevelStar.gameObject.SetActive(config != null);
            if (config != null)
            {
                Level_Text.text = $"+{config.lv}";
                PetLevelStar_PetLevelStar.SetStar(config.star);
                QualityItem.SetInfo(view.Icon, config.rarity_hight);
            }
            if (view.ExtraParameter is PetGemInfoExtraParameter extraparameter && extraparameter.isTemp)
            {
                Level_Text.gameObject.SetActive(extraparameter.isTemp == false);
                PetLevelStar_PetLevelStar.gameObject.SetActive(extraparameter.isShowStart);
            }

        }
        public void SetNumber(long number)
        {
            if (IsShowNumber)
            {
                if (number > 1)
                {
                    Num_LocalizationText.text = number.ToKMString();
                }
                else
                {
                    Num_LocalizationText.text = string.Empty;
                }
            }
            else
            {
                Num_LocalizationText.text = string.Empty;
            }

        }
        public void SetUIGray()
        {
            QualityItem.SetUIGray();
        }

        public void Recovery()
        {
            QualityItem.Recovery();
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