using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("TheWarEquipView", EnumUIType.Window)]
    public partial class TheWarEquipView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            if (GameDocument.Instance.TheWarManager.Environment != null)
            {
                HashSet<int> itemId = new HashSet<int>();
                List<TheWarItem> stackItems = new List<TheWarItem>();

                foreach (var item in GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetAllItems().Where(i=>!i.IsEquiped))
                {
                    if (itemId.Add(item.CfgId))
                    {
                        stackItems.Add(item);
                    }
                }
                while (stackItems.Count < 4 * 7 || stackItems.Count % 7 != 0)
                {
                    stackItems.Add(null);
                }
                ScrollView_LoopListView.UpdateList<TheWarItem, TheWarEquipView_EquipItem>(this, stackItems);
            }
        }
    }
}
