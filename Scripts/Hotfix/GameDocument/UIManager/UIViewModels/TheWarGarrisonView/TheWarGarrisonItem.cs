using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class TheWarGarrisonItem : UIControllerBase, IUIPool<TheWarPetInfo>
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem_CommPetItem;
        [UIFieldInit("CommPetItem")]
        public SimpleUIBehaviour CommPetItem_SimpleUIBehaviour;
        [UIFieldInit("empty")]
        public UnityEngine.UI.Image empty;
        [UIFieldInit("TheWarGarrisonItem")]
        public ButtonEx TheWarGarrisonItem_ButtonEx;
        [UIFieldInit("TheWarGarrisonItem")]
        public SimpleRaycast TheWarGarrisonItem_SimpleRaycast;

        public Action<TheWarPetInfo> action;

        private TheWarPetInfo curData;

        public void PoolSetData(TheWarPetInfo data)
        {
            curData = data;
            empty.gameObject.SetActive(data == null);
            CommPetItem_CommPetItem.gameObject.SetActive(data != null);
            if (data != null)
            {
                CommPetItem_CommPetItem.SetPet(data.ToDisplayData());
            }
        }

        protected override void OnAwake()
        {
            TheWarGarrisonItem_ButtonEx.onClick.Add(() => { action?.Invoke(curData); });
        }

    }
}
