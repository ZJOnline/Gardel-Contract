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
    public class AdvanceOneKeyItem : UIControllerBase, ILoopListItem<OnekeyData>
    {
        [UIFieldInit("targetPet")]
        public ETHotfix.CommPetItem targetPet;
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("pets")]
        public UnityEngine.UI.HorizontalLayoutGroup pets_HorizontalLayoutGroup;
        [UIFieldInit("pets")]
        public ETHotfix.UIControlPool pets_UIControlPool;


        PetViewManager manager;
        public System.Action<bool> Selected;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            Toggle.onValueChanged.Add(OnToggle);
        }

        private void OnToggle(bool obj)
        {
            onkeyData.Selected = obj;
            Selected?.Invoke(obj);
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        OnekeyData onkeyData;
        public void SetData(OnekeyData data)
        {
            onkeyData = data;
            pets_UIControlPool.UpdateList<PetAdvanceResources, PetAdvanceResourcesItem>(onkeyData.pets);

            PetInfo pet = manager.FindPetInfoByIdx(onkeyData.pets[0].PetId);
            targetPet.SetPetConfig(pet.PetConfig, pet.Level, pet.Rarity + 1, pet.EvolveLv);
            Toggle.isOn = data.Selected;
        }
    }
}