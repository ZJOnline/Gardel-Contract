using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;

namespace ETHotfix
{
    
  
    public class AwardItem : UIControllerBase,ILoopListItem<AwardItem.IGetAward>
    {
        [UIFieldInit("CommPetItem")] 
        public CommPetItem commPetItem;
        [UIFieldInit("CommItem")]
        public CommItem commItem;
        public void SetData(IGetAward data)
        {
            if (data.petDebrisInfoData != null)
            {
                commPetItem.SetPetDebrisIcon(data.petDebrisInfoData);
            }
            if (data.reward!=null)
            {
                commItem.SetRewardView(data.reward);
            }
        }

        public interface IGetAward
        {
            PetDebrisInfo petDebrisInfoData { get; }
            RewardView reward { get; }
        }
    }
}