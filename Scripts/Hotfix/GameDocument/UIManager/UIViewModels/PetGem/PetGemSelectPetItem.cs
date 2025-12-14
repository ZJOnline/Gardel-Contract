using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class PetGemSelectPetItem : UIControllerBase,ILoopListItem<IPetDisplay>
    {

        [UIFieldInit("pitchOn")]
        public UnityEngine.UI.Image pitchOn;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        [UIFieldInit("CommPetItemSkin")]
        public ETHotfix.CommPetItem CommPetItemSkin;
        [UIFieldInit("PetItem")]
        public ButtonEx PetItem_ButtonEx;
        [UIFieldInit("PetItem")]
        public SimpleRaycast PetItem_SimpleRaycast;


        public Action<IPetDisplay>  action;

        private IPetDisplay curData;
        protected override void OnAwake()
        {
            PetItem_ButtonEx.onClick.Add(() => { action?.Invoke(curData); });
        }

        public void SetData(IPetDisplay data)
        {
            curData = data;
            CommPetItemSkin.SetPet(data,true);
        }
    }
}
