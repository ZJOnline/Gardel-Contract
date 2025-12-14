using ETHotfix.PetUtils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass.UI;
using UnityEngine.UI;
using ETHotfix.GameManager;
using System.Text;
using Excel;
using System.Linq;
using System;

namespace ETHotfix
{

    public class PetPropertyInfoView : UIControllerBase
    {
        [UIFieldInit("PetPropertiesView")]
        public PetPropertiesView PetPropertiesView;
        [UIFieldInit("BattlePower")]
        public RollingAdnShinyNumber battlePower;
        [UIFieldInit("petName")]
        public LocalizationText petName;
        [UIFieldInit("awakeLvl")]
        public LocalizationText awakeLvl;
        [UIFieldInit("level")]
        public LocalizationText level;
        [UIFieldInit("maxLvl")]
        public LocalizationText maxLvl;
        [UIFieldInit("PetMaxLevelStar")]
        public PetLevelStarWithBalck PetMaxLevelStar;
        [UIFieldInit("CommPetItem")]
        public CommPetItem petHeadItem;
        IPetWithProperty petInfo;
        /// <summary>
        /// 每一星表示的等级上限
        /// </summary>
        public const int lvlEachStar = 20;
        long atkIntNumber = 0;
        public void InitInfo(IPetWithProperty info)
        {
            petInfo = info;
            PetPropertiesView.InitInfo(info);
            SetView(false);
        }
        public void ModifyView(IPetWithProperty petInfo)
        {
            PetPropertiesView.ModifyView(petInfo);
            SetView(true);
        }
        //public void SetMapInfo(PetInfo info)
        //{
        //    PetPropertiesView.SetMapPetInfo(info);
        //    petInfo = PetPropertiesView.PetInfo;
        //    SetView();
        //}
        void SetView(bool update)
        {
            petName.text = petInfo.NameWithEvolveLvl;
            int upLvl = petInfo.PetConfig.maxuplvl;
            int petLvlUp = petInfo.UpLvl;
            awakeLvl.text = string.Format("{0}/{1}", petLvlUp, upLvl);//设置宠物觉醒等级
            int maxLvByRarity = petInfo.Rarity.GetPetMaxLvlByRarity();
            if (petInfo.Level < maxLvByRarity)
            {
                level.text = petInfo.Level + "/" + maxLvByRarity;
                maxLvl.transform.gameObject.SetActive(false);
            }
            else
            {
                level.text = maxLvByRarity + "/" + maxLvByRarity;
                maxLvl.transform.gameObject.SetActive(true);
            }
            if (petHeadItem.gameObject.activeSelf)
            {
                petHeadItem.SetPetInfoHeadIcon(petInfo.PetConfig, petInfo.Rarity, petInfo.EvolveLv);
            }
            atkIntNumber = petInfo.Ability.ToRealAbilityNumber();
            battlePower.IsPlayRoll = update;
            battlePower.SetNumber(atkIntNumber, petInfo.InsId);
        }
    }
}
