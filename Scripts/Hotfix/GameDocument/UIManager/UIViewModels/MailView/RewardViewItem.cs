using ETHotfix.GameManager;
using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class RewardViewItem : UIControllerBase, ILoopListItem<RewardView>
    {
      
        [UIFieldInit("CommItem")]
        public CommItem Itembg;
        public void SetData(RewardView data)
        {

            Itembg.SetData(data);
            Itembg.Recovery();
           // var view = new RewardView(data);
            //numText.text = data.Num.ToString();
            //ItemRes.Recovery();
            //ItemRes.SetSprite(data.Icon);
        }
    }
}
