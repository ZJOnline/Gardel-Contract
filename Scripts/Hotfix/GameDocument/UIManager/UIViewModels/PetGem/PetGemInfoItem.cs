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
    public partial class PetGemInfoItem : UIControllerBase
    {
        [UIFieldInit("baseProperty")]
        public UnityEngine.UI.Image baseProperty_Image;
        [UIFieldInit("baseProperty")]
        public UnityEngine.UI.LayoutElement baseProperty_LayoutElement;
        [UIFieldInit("baseProperty")]
        public UnityEngine.UI.VerticalLayoutGroup baseProperty_VerticalLayoutGroup;
        [UIFieldInit("baseProperty")]
        public ETHotfix.UIControlPool baseProperty_UIControlPool;
        [UIFieldInit("PropertyParent")]
        public UnityEngine.UI.VerticalLayoutGroup PropertyParent_VerticalLayoutGroup;
        [UIFieldInit("PropertyParent")]
        public UnityEngine.UI.LayoutElement PropertyParent_LayoutElement;
        [UIFieldInit("PropertyParent")]
        public ETHotfix.UIControlPool PropertyParent_UIControlPool;
        [UIFieldInit("Newpropetyy")]
        public UnityEngine.UI.VerticalLayoutGroup Newpropetyy_VerticalLayoutGroup;
        [UIFieldInit("Newpropetyy")]
        public ETHotfix.UIControlPool Newpropetyy_UIControlPool;
        [UIFieldInit("InscriptionParent")]
        public UnityEngine.UI.VerticalLayoutGroup InscriptionParent_VerticalLayoutGroup;
        [UIFieldInit("InscriptionParent")]
        public UnityEngine.UI.LayoutElement InscriptionParent_LayoutElement;
        [UIFieldInit("InscriptionParent")]
        public ETHotfix.UIControlPool InscriptionParent_UIControlPool;
        [UIFieldInit("LockPropetyy")]
        public UnityEngine.UI.VerticalLayoutGroup LockPropetyy_VerticalLayoutGroup;
        [UIFieldInit("LockPropetyy")]
        public ETHotfix.UIControlPool LockPropetyy_UIControlPool;

        public void SetData(PetGemInfo petGemInfo)
        {
            List<PetPropertyData> list = petGemInfo.petGemConfig.baseproperties.GetPetPropertyData();
            list = list.Where(s => s.Number > 0).ToList();
            baseProperty_UIControlPool.UpdateList<PetPropertyData, PropertyItem>(list);

            List<PetPropertyData> list2 = petGemInfo.AdvancesConfig.advanceproperties.GetPetPropertyData();
            PropertyParent_UIControlPool.UpdateList<PetPropertyData, PetGemPropertyNameNumber>(list2);

            var a = GameDocument.Instance.PetGemManager.GetRarityGemType(petGemInfo.petGemConfig);
            Newpropetyy_UIControlPool.UpdateList<PetGemConfig, PetGemLockProperty>(a);
            Newpropetyy_UIControlPool.gameObject.SetActive(a.Count > 0);

            //铭文
            if (petGemInfo != null && petGemInfo.InscriptionSlots != null)
            {
                var list_open = petGemInfo.InscriptionSlots.Where(s => s.IsOpen).ToList();
                InscriptionParent_UIControlPool.UpdateList<InscriptionSlot, PetGemInscriptionProperty>(list_open);
                var list_lock = petGemInfo.InscriptionSlots.Where(s => !s.IsOpen).ToList();
                LockPropetyy_UIControlPool.UpdateList<InscriptionSlot, PetGemInscriptionLock>(list_lock);
            }
        }

        public void ShowShareInfo(List<string> aaa)
        {
            InscriptionParent_UIControlPool.UpdateList<string, PetGemInscriptionProperty>(aaa);
        }
    }
}