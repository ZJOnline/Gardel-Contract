using ETHotfix.GameManager;
using ETModel;
using ETModel.Proto;
using Excel;
using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static ETHotfix.MistItemShopView_ShopItem;

namespace ETHotfix.GameManager
{
    /// <summary> 迷雾森林"道具商店"模块 </summary>
    public class MistItemShop
    {
        /// <summary> 当槽位道具变化时触发 </summary>
        public event Action<int, int> OnItemChanged;

        public MistBattleManager BattleManager { get; }

        public MistItemShop(MistBattleManager battleManager)
        {
            BattleManager = battleManager;
        }

        /// <summary>
        /// 判断道具槽位是否已满
        /// </summary>
        /// <returns></returns>
        public bool IsItemSlotFilledUp()
        {
            return BattleManager.MistEnv.LocalPlayer.ItemBag.IsFull;
        }

        public int GetSlotItem(int index)
        {
            return BattleManager.MistEnv.LocalPlayer.ItemBag.PeekItem(index);
        }

        /// <summary>
        /// 向服务器请求购买指定类型道具
        /// </summary>
        /// <param name="itemType"></param>
        /// <returns></returns>
        public async ETTask<MistRetCode> BuyItem(ShopItemInfo item, UnityEngine.Vector2Int shopCellPosition)
        {
            var response = await MessageSendHelper.CsBuymistgoods(new CS_BuyMistGoods { GoodsType = item.ItemType, GoodsId = item.ItemId, ShopPos = ((Vector2)(shopCellPosition)).ToProtoVector() }, SessionType.GameServer, true);
            if (OnItemChanged != null)
            {
                for (int i = 0; i < 4; i++) OnItemChanged.Invoke(i, GetSlotItem(i));
            }
            return response.Ret;
        }
    }
}
