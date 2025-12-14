using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class WikiViewBattlePetItem : UIControllerBase,IUIPool<IBasePet>
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem_CommPetItem;
        [UIFieldInit("CommPetItem")]
        public SimpleUIBehaviour CommPetItem_SimpleUIBehaviour;
        [UIFieldInit("PetItem")]
        public ButtonEx PetItem_ButtonEx;

        private IBasePet mData;
        public void PoolSetData(IBasePet data)
        {
            mData = data;
            CommPetItem_CommPetItem.PoolSetData(data);
        }

        protected override void OnAwake()
        {
            PetItem_ButtonEx.onClick.Add(() => 
            {
                if (mData!=null)
                {
                    GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetPetConfigId(mData.Id);
                }
            });
        }

        protected override void OnShow()
        {
        }
    }
}
