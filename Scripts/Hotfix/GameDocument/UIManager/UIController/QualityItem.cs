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
    public partial class QualityItem : UIControllerBase
    {
        [UIFieldInit("Quality")]
        Image Quality;
        [UIFieldInit("Icon")]
        Image Icon;
        [UIFieldInit("highLvl")]
        public GameObject highLvl;
        public void SetInfo(string icon, PetRarity petRarity)
        {
            SetInfo(icon, petRarity.Index, petRarity.IsHightRarity);
        }
        public void SetInfo(string icon, int quality, bool isHigh = false)
        {
            Quality.gameObject.SetActive(true);
            Icon.SetSprite(icon);
            Quality.SetQualityResBg(quality);
            highLvl.gameObject.SetActive(isHigh);
        }
        public void SetUIGray()
        {
            Icon.SetUIGray();
            Quality.SetUIGray();
        }

        public void Recovery()
        {
            Icon.Recovery();
            Quality.Recovery();
        }
        public void SetUnknownPet(int petrarity)
        {
            if (petrarity > 0)
            {
                Icon.SetAnyPetSpriteByRarity(petrarity);
                Quality.SetPetQualityResBg(petrarity);
            }
            else
            {
                Icon.gameObject.SetActive(false);
                Quality.gameObject.SetActive(false);
            }
            highLvl.gameObject.SetActive(petrarity.GetRarityInfo().IsHightRarity);
        }
        public void SetShowRarity(bool isShow)
        {
            Quality.gameObject.SetActive(isShow);
            if (!isShow)
            {
                highLvl.gameObject.SetActive(false);
            }
        }
    }
}