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
    public partial class TransferModelItem : UIControllerBase
    {
        [UIFieldInit("PetLevelStar")]
        PetLevelStar PetLevelStar;
        [UIFieldInit("tip")]
        GameObject tip;
        [UIFieldInit("type")]
        Image type;
        [UIFieldInit("petModel")]
        GameObject petModel;
        [UIFieldInit("Model")]
        RawImage Model;

       
        public void ShowUIModel(Pet pet, int cfgId)
        {
            petModel.gameObject.SetActive(true);
            Model.ShowUIModel(cfgId,pet.EvolveLv);
            //PetLevelStar.SetStar(pet.PetStar);
            //type.SetNotCornerPetType(GameDocument.Instance.PetViewManager.PetFindById(cfgId).pettype);
            tip.SetActive(false);
        }
        public void ShowUIModel(bool isShow)
        {
            if (!isShow)
            {
                petModel.gameObject.SetActive(false);
                tip.SetActive(true);
            }
            else
            {
                petModel.gameObject.SetActive(true);
                tip.SetActive(false);
            }
        }
    }
}