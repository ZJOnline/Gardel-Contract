using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System;

namespace ETHotfix
{
    public class CFPetDisableItem : UIControllerBase, IUIPool<PetBaseProperties>
    {
        [UIFieldInit("PetDisableItem1")]
        public CImage PetDisableItem1_Image;
        [UIFieldInit("PetDisableItem1")]
        public ButtonEx PetDisableItem1_ButtonEx;
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;
        [UIFieldInit("blackMask")]
        public CImage blackMask;

        public Action clickAction;

        protected override void OnAwake()
        {
            PetDisableItem1_ButtonEx?.onClick.Add(() =>
            {
                clickAction?.Invoke();
            });
        }

        protected override void OnShow()
        {

        }

        public void PoolSetData(PetBaseProperties data)
        {
            SetData(data);
        }

        public void SetData(PetBaseProperties data)
        {
            CommPetItem.gameObject.SetActive(true);
            blackMask.gameObject.SetActive(true);
            //CommPetItem.SetPetConfig(data);
            CommPetItem.SetPet(new PetInfo(data));
        }

        public void SetNull()
        {
            CommPetItem.gameObject.SetActive(false);
            blackMask.gameObject.SetActive(false);
        }
    }
}
