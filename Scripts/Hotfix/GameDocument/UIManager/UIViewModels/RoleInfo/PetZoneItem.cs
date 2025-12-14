using ETHotfix;
using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System.Linq;

namespace ETHotfix
{ 
    public class PetZoneItem : UIControllerBase, ILoopListItem<PetInfo>
    {
        [UIFieldInit("Select")]
        public GameObject Select;
        [UIFieldInit("CommPetItem")]
        public CommPetItem CommPetItem;
        [UIFieldInit("Item")]
        public Button ItemBg;

        public Action<PetZoneItem> action;

        public PetInfo pet;
        protected override void OnAwake()
        {
            ItemBg.onClick.Add(()=> { action?.Invoke(this); });
        }
        public void SetData(PetInfo data)
        {
            pet = data;
            CommPetItem.SetPet(data);

        }

        public void SetState(List<string> petIdxs)
        {
            if (pet!=null)
            {
                Select.gameObject.SetActive(petIdxs.Contains(pet.petProto.Id));
            }
        }
    }
}

