using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public class MistMoveEffectAmount : UIControllerBase, IUIPool<List<int>>
    {
        [UIFieldInit("Des")]
        public UnityEngine.UI.Text Des;
        [UIFieldInit("Amount")]
        public UnityEngine.UI.Text Amount;

        private const string amountFormat = "+{0}%";

        public void PoolSetData(List<int> data)
        {
            if (data.Count == 2)
            {
                //this.Des.text = GameDocument.Instance.StrLib[data[0]];
                this.Des.text = PetTools.GetPropertyNameByType(data[0]);
                this.Amount.text = string.Format(amountFormat, data[1]);

            }
        }
    }
}
