using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class LoadSelectPetItem : UIControllerBase 
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem commPetItem;
        [UIFieldInit("Load")]
        public Transform load;
        [UIFieldInit("add")]
        public GameObject add;
        [UIFieldInit("button")]
        public ButtonEx button;
        [UIFieldInit("PetLevelStar")]
        public PetLevelStar levelStar;
    }
}