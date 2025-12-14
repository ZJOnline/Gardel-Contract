using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETModel;
using UnityEngine.UI;

namespace ETHotfix
{
    public class ConsumePetItem : UIControllerBase
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem commPetItem;
        [UIFieldInit("number")]
        public Text number;
        [UIFieldInit("satisfy")]
        public Transform satisfy;

    }
}