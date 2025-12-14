using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public partial class PetMapExpItem : UIControllerBase, ILoopListItem<CollectionPetExp>
    {
        [UIFieldInit("Number")]
        public UnityEngine.UI.Text Number;
        [UIFieldInit("RewardPetItem")]
        public CImage RewardPetItem_Image;
        [UIFieldInit("RewardPetItem")]
        public ETHotfix.RewardPetItem RewardPetItem_RewardPetItem;

        public void SetData(CollectionPetExp data)
        {
            RewardPetItem_RewardPetItem.SetPet(new PetDisplay(data.PetBookId, 0, data.PetRarity, 0));
            Number.text = data.Exp.ToKMString();
        }
    }
}