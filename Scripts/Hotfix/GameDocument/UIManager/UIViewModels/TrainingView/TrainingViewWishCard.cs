using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 祝福卡抽卡展示界面-废弃
    /// </summary>
    [UIViewModel("TrainingViewWishCard", EnumUIType.Window)]
    public partial class TrainingViewWishCard : UIViewModelBase
    {
        private TrainingManager mgr;

        private IList<int> data;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            // OKBtn_ButtonEx.onClick.Add(OnClickOK);
        }
        public void SetData(IList<int> cards)
        {
            data = cards;
            
            foreach (var it in BuffItems) {
                it.Hide();
            }
            for (int i = 0; i < cards.Count; i++)
            {
                var item = BuffItems[i];
                item.Show();
                item.SetData(cards[i]);
            }
        }        

        protected override void OnShow()
        {
            
        }
        
        protected override void OnHide()
        {
            List<int> buffs = null;
            List<Vector3> froms = null;
            for (int i = 0; i < data.Count; i++)
            {
                var buff = BuffItems[i];
                if (buff.BuffId == 0)
                {
                    continue;
                }

                if (buffs == null)
                {
                    buffs = new List<int>();
                    froms = new List<Vector3>();
                }
                froms.Add(buff.gameObject.transform.position);
                buffs.Add(buff.BuffId);
            }

            if (buffs != null)
            {
                PatrolAwardFlyView.InvokBuff(froms, mgr.BuffBtnPos, buffs);
            }
        }
    }
}