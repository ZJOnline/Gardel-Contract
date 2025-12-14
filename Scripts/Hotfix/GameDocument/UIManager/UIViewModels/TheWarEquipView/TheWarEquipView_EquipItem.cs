using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System;
using GPCommon;

namespace ETHotfix
{
    public partial class TheWarEquipView_EquipItem : UIControllerBase, ILoopListItem<TheWarItem>
    {
        [UIFieldInit("CommItem")]
        public CommItem EquipItemUI;
        [UIFieldInit("clickRegion")]
        public Button ClickRegion;

        public TheWarItem DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickRegion.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            if (DataContext != null)
                GameDocument.Instance.UIManager.ShowUI<TheWarItemTip>().SetData(DataContext, null, gameObject.transform.position);
        }

        public void SetData(TheWarItem data)
        {
            DataContext = data;
            if (DataContext != null)
            {
                EquipItemUI.gameObject.SetActiveEx(true);
                var reward = new RewardView(data);
                reward.Num = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetItemCountByCfgId(data.CfgId);
                EquipItemUI.SetData(reward);
            }
            else
            {
                EquipItemUI.gameObject.SetActiveEx(false);
            }
        }
    }
}
