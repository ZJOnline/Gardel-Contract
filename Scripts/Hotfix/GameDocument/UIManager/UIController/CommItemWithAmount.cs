using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class CommItemWithAmount : UIControllerBase, IUIPool<List<int>>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("Text")]
        public RollNumberText Text;

        private List<long> resList = new List<long>();

        public void PoolSetData(List<int> data)
        {
            this.SetData(data);
        }

        public void SetData(List<int> data)
        {
            RewardView rewardView = new RewardView(data);
            this.CommItem.SetRewardView(rewardView);

            this.resList.Clear();
            for (int i = 0; i < data.Count; i++)
            {
                this.resList.Add(data[i]);
            }

            this.Text.SetNumber(ResUtil.GetCurResNumber(this.resList), (number) => { return number.ToKMString(); });
        }

        private void OnNumberChange(long number)
        {
            this.Text.text = this.resList[2].TargetColorByConCom(number);
        }

        protected override void OnShow()
        {
            this.Text.numberChange += this.OnNumberChange;
        }

        protected override void OnHide()
        {
            this.Text.numberChange -= this.OnNumberChange;
        }

    }
}
