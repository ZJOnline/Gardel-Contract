using ETHotfix.GameManager;
using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class MineFriendHelper_PetItem : UIControllerBase, ILoopListItem<PetDisplayInfo>,ILoopListItem<PetInfo>
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem PetItemControl;

        public void SetData(PetDisplayInfo data)
        {
            if (data == null)
                PetItemControl.Hide();
            else
            {
                PetItemControl.Show();
                PetItemControl.SetPet(data);
            }
        }

        public void SetData(PetInfo data)
        {
            if (data == null)
                PetItemControl.Hide();
            else
            {
                PetItemControl.Show();
                PetItemControl.SetPet(data);
            }
        }
    }
}
