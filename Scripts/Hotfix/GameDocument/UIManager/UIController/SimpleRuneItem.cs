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
    public partial class SimpleRuneItem : UIControllerBase, ViewItem
    {
        [UIFieldInit("Num")]
        public GameClass.UI.LocalizationText Num_LocalizationText;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Outline Num_Outline;
        [UIFieldInit("QualityItem")]
        public ETHotfix.QualityItem QualityItem;
        [UIFieldInit("cornermarker")]
        public CImage cornermarker;
        [UIFieldInit("Level")]
        public UnityEngine.UI.Text Level_Text;
        [UIFieldInit("Level")]
        public UnityEngine.UI.Outline Level_Outline;
        [UIFieldInit("BlessLvlItem")]
        public ETHotfix.BlessLvlItem BlessLvlItem;
        [UIFieldInit("PetHeadItem")]
        public ETHotfix.PetHeadItem PetHeadItem;


        [UISerializable]
        private bool isShowLvl = true;
        [UISerializable]
        private bool isShowHead = true;

        public bool IsShowNumber { get; set; }
        public GameObject GameObject => gameObject;

        protected override void OnAwake()
        {
            if (!isShowLvl)
            {
                Level_Text.gameObject.SetActive(false);
            }
        }

        public void SetInfo(RewardView view)
        {
            PetRuneInfo petRuneInfo = view.ExtraParameter is PetRuneInfo ? (PetRuneInfo)view.ExtraParameter : null;
            int lvl = petRuneInfo != null ? petRuneInfo.Level : 0;
            int blessLvl = petRuneInfo != null ? petRuneInfo.BlessLvl : 0;
            SetView(view.Num, view.Id, lvl, blessLvl);
        }
        public void SetRuneData(Rune rune)
        {
            SetView(1, rune.RuneBookId, rune.RuneLvl, rune.GetRuneBlessLvl());
            SetRunePetId(rune.RunePet);
        }
        public void SetRunePetId(string petId)
        {
            if (!isShowHead)
            {
                PetHeadItem.Hide();
            }
            if (string.IsNullOrEmpty(petId))
            {
                PetHeadItem.Hide();
            }
            else
            {
                PetHeadItem.Show();
                PetHeadItem.SetPet(petId);
            }
        }
        public void SetView(long number, int bookId, int lvl = 0, int blessLvl = 0)
        {
            SetNumber(number);
            PetRuneProperties runeProperties = GameDocument.Instance.RuneManager.PetRuneBaseFindId(bookId);
            PetRarity petRarity = runeProperties.runerarity.GetRarityInfo();
            QualityItem.SetInfo(runeProperties.runeicon, petRarity.Index, petRarity.IsHightRarity);
            cornermarker.SetSprite(runeProperties.cornermarker);
            if (isShowLvl)
            {
                if (lvl > 0)
                {
                    Level_Text.text = CommonTools.GetLvlString(lvl);
                    Level_Text.gameObject.SetActive(true);
                }
                else
                {
                    Level_Text.gameObject.SetActive(false);
                }
            }
            else
            {
                Level_Text.gameObject.SetActive(false);
            }
            if (blessLvl > 0)
            {
                BlessLvlItem.Show();
                BlessLvlItem.SetLvl(blessLvl);
            }
            else
            {
                BlessLvlItem.Hide();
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