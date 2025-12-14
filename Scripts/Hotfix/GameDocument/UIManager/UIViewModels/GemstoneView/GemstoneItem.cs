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

//namespace ETHotfix
//{

    //[Obsolete("废弃的虚无宝石")]
    //public partial class GemstoneItem : UIControllerBase, ViewItem
    //{
        //[UIFieldInit("QualityItem")]
        //public ETHotfix.QualityItem QualityItem;
        //[UIFieldInit("PetLevelStar")]
        //public ETHotfix.PetLevelStar PetLevelStar_PetLevelStar;
        //[UIFieldInit("PetLevelStar")]
        //public UnityEngine.UI.HorizontalLayoutGroup PetLevelStar_HorizontalLayoutGroup;




        //public Vector2 baseSize = new Vector2(70, 70);
        //UnityEngine.Transform Trans;

        //public bool IsShowNumber { get; set; }
        //public GameObject GameObject => gameObject;

        //public event Action OnClick;

       
        //protected override void OnAwake()
        //{
        //}
        //protected override void OnShow()
        //{
        //}
        //public void SetInfo(VoidStoneConfig voidStone)
        //{
        //    if (voidStone == null)
        //        return;
        //    PetLevelStar_PetLevelStar.SetStar(voidStone.lv);
        //    QualityItem.SetInfo(voidStone.icon, voidStone.rarity);
        //}
        //protected override void OnHide()
        //{

        //}

        //public void SetUIGray()
        //{
        //    QualityItem.SetUIGray();
        //    PetLevelStar_PetLevelStar.SetUIGray();
        //}

        //public void Recovery()
        //{
        //    QualityItem.Recovery();
        //    PetLevelStar_PetLevelStar.Recovery();
        //}

        //public void SetNumber(long number)
        //{

        //}

      

        //public void SetInfo(object data)
        //{
        //    var cfg = GameDocument.Instance.PetViewManager.FindVoidStoneConfig(((RewardView)data).Id);
        //    SetInfo(cfg);
        //}

        //public void SetShowRarity(bool isShow)
        //{
        //    QualityItem.SetShowRarity(isShow);
        //}
//    }
//}