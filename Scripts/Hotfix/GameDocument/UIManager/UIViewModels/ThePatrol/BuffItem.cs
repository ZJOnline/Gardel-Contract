using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{

   
    public class BuffItem : UIControllerBase, ILoopListItem<int>
    {
        [UIFieldInit("buff")]
        public Text buff;
        [UIFieldInit("PatrolBuffIcon")]
        PatrolBuffIcon PatrolBuffIcon;

        public void SetData(int data)
        {
            Show();
            var cfg = GameDocument.Instance.PatrolManager.GetBuffDisplayCfg(data); 
            buff.text = cfg.GetBuffDesc();
            PatrolBuffIcon.SetInfo(data);
        }

    }
}