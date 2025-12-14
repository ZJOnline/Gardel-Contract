using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using Excel;
using System.Linq;
using ExcelModelBase;
using System;
using Google.Protobuf.Collections;
using GPCommon;

namespace ETHotfix.GameManager
{
    public class ShopManager : GameDocManagerBase
    {
        public const float DiscountRate = 100f;
        private MultiKeyDictionary<ShopSell> shopSellInfo;
        private MultiKeyDictionary<ShopConfig> shopConfig;
        Dictionary<int, List<ShopRefreshSpend>> shopRefreshs = new Dictionary<int, List<ShopRefreshSpend>>();
        public Dictionary<int, List<Excel.ShopRefreshSpend>> ShopRefreshs
        {
            get { return shopRefreshs; }
            set { shopRefreshs = value; }
        }
        private MultiKeyDictionary<Item> itemIcon;

        private StrLib strLib;


        private List<ShopSell> shopSellSave;


        private Dictionary<ShopTypeEnum, List<ShopigInfo>> shopDataInfoDic = new Dictionary<ShopTypeEnum, List<ShopigInfo>>();
        public Dictionary<ShopTypeEnum, List<ShopigInfo>> ShopDataInfoDic
        {
            get { return shopDataInfoDic; }
            set { shopDataInfoDic = value; }
        }
        private Dictionary<ShopTypeEnum, ShopInfo> shopInfoDic = new Dictionary<ShopTypeEnum, ShopInfo>();
        public Dictionary<ShopTypeEnum, ShopInfo> ShopInfoDic
        {
            get { return shopInfoDic; }
            set { shopInfoDic = value; }
        }
        public MultiKeyDictionary<Item> ItemIcon { get => itemIcon; }
        public List<ShopSell> ShopSellSave { get => shopSellSave; }

        public RepeatedField<int> CompleteMissionId { get; private set; }

        public event Action MissionUpdateAction;

        public event Action<ShopTypeEnum, ShopigInfo> OnshopBuyUpdate;
        public event Action<ShopTypeEnum> RefreshShop;
        public event System.Action<int> ShopInitAction;
        public int reqCargoId;
        private List<ShopTypeEnum> shopIdOrder;
        public const int DiamondShopShellId = 88888888;

        private void InitShopDataInfo()
        {
            shopDataInfoDic.Clear();
            shopDataInfoDic.Add(ShopTypeEnum.SteNull, new List<ShopigInfo>());
            foreach (ShopSell shopSell in shopSellInfo)
            {
                if (shopSell.shopid == (int)ShopTypeEnum.SteNull)//没有商店的商品以配置表为准
                {
                    shopDataInfoDic[ShopTypeEnum.SteNull].Add(ShopigInfo.CreateShopInfoFactory(shopSell));
                }
            }
        }

        protected override void OnInit()
        {
            strLib = GameDocument.Instance.StrLib;
            shopSellInfo = GameDoc.ExcelLoader.GetExcelData<ShopSell>();
            itemIcon = GameDoc.ExcelLoader.GetExcelData<Item>();
            shopSellSave = shopSellInfo.ToList();
            shopConfig = GameDoc.ExcelLoader.GetExcelData<ShopConfig>();
            var refresh = GameDoc.ExcelLoader.GetExcelData<ShopRefreshSpend>();
            foreach (ShopRefreshSpend it in refresh)
            {
                if (!ShopRefreshs.ContainsKey(it.shoptype))
                {
                    ShopRefreshs[it.shoptype] = new List<ShopRefreshSpend>();
                }
                ShopRefreshs[it.shoptype].Add(it);
            }
            InitShopDataInfo();
            GameDoc.PlayerManager.OnVipLevelUpdate += PlayerManager_OnVipLevelUpdate;
            shopIdOrder = shopConfig.Where((it) => it.shoporder > 0).OrderBy((it) => it.shoporder).Select((it) => (ShopTypeEnum)it.id).ToList();
        }

        private void PlayerManager_OnVipLevelUpdate()
        {
            if (shopInfoDic.ContainsKey(ShopTypeEnum.SteVipShop))
            {
                shopInfoDic.Remove(ShopTypeEnum.SteVipShop);
            }
           
        }

        public async void InitReqShop()
        {
            foreach (var shopId in shopIdOrder)
            {
                if (GetShopConfig((int)shopId).freegetids.Count > 0)
                    ReqShopInit(shopId);
            }
            ReqShopMissionInfo();
        }
        public ShopConfig GetShopConfig(int id)
        {
            return shopConfig["id"][id];
        }

        public Item ItemFindById(int id)
        {
            return ItemIcon["ID"][id];
        }
        public ShopSell GetShopSell(int shopId)
        {
            return shopSellInfo["id"][shopId];
        }
        /// <summary>
        /// 是否有免费商品
        /// </summary>
        /// <param name="shopId"></param>
        /// <param name="shopShellId"></param>
        /// <returns></returns>
        public bool HasFreeShopShell(int shopId, int shopShellId = 0)
        {
            ShopigInfo shopShell = null;
            if (shopShellId == 0)
            {

                ShopConfig shopConfig = GetShopConfig(shopId);
                if (shopConfig != null)
                {
                    foreach (int id in shopConfig.freegetids)
                    {
                        shopShell = ShopDataInfoDic[(ShopTypeEnum)shopId].FirstOrDefault((it) => it.Id == id);
                        return shopShell != null ? shopShell.residueCount > 0 : false;
                    }
                }
            }
            else
            {
                shopShell = ShopDataInfoDic[(ShopTypeEnum)shopId].FirstOrDefault((it) => it.Id == shopShellId);
                return shopShell != null ? shopShell.residueCount > 0 : false;
            }
            return false;
        }
        public void ReqShopInit(ShopTypeEnum shopId)
        {
            MessageSendHelper.Send(new CS_ClaimShopInfo() { ShopType = shopId });
        }
        [MessageHandler(MessageId.SC_ClaimShopInfo)]
        private void OnShopInit(SC_ClaimShopInfo response)
        {
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                shopInfoDic[response.ShopInfo.ShopType] = response.ShopInfo;
                CreateDataInfo(shopInfoDic[response.ShopInfo.ShopType], response.ShopInfo.GoodsInfos);
                Debug.Log("ReqShopInit=>>" + (int)response.ShopInfo.ShopType);
                ShopInitAction?.Invoke((int)response.ShopInfo.ShopType);
                RefreshShop?.Invoke(response.ShopInfo.ShopType);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public void TryReqShopInit(ShopTypeEnum shopId)
        {
            if (shopInfoDic.ContainsKey(shopId))
            {
                ShopConfig shopConfig = GetShopConfig((int)shopId);
                if ((shopConfig.autorefresh > 0) && (shopInfoDic[shopId].NextRefreshTime <= CommonTools.CurrentTimestamp))//有自动刷新功能的时间到了，需要请求消息
                {
                    //vip商店 vip等级升级后客户端去请求
                    //Debug.Log("有自动刷新功能的时间到了，需要请求消息");
                    ReqShopInit(shopId);
                }
                else
                {
                    RefreshShop?.Invoke(shopId);
                }
            }
            else
            {
                ReqShopInit(shopId);
            }
        }
        public void CreateDataInfo(ShopInfo shopInfo, RepeatedField<ETHotfix.Proto.GoodsInfo> GoodsInfos)
        {
            List<GoodsInfo> goods = GoodsInfos.ToList();
            ShopConfig shopConfig = GetShopConfig((int)shopInfo.ShopType);
            List<ShopigInfo> shopingInfos = new List<ShopigInfo>();
            for (int i = 0; i < ShopSellSave.Count; i++)
            {
                if (shopSellSave[i].shopid != (int)shopInfo.ShopType)
                    continue;
                GoodsInfo goodsInfo = goods.FirstOrDefault((it) => it.GoodsCfgId == ShopSellSave[i].id);
                var shopSell = ShopSellSave[i];

                if (goodsInfo != null)
                {
                    shopingInfos.Add(ShopigInfo.CreateShopInfoFactory(shopSell, goodsInfo));
                }
                else
                {
                    if (shopConfig.shopresources == 0)//以配置表为准就生成新的商品
                        if (ShopSellSave[i].selling)//正在售卖中
                        {
                            shopingInfos.Add(ShopigInfo.CreateShopInfoFactory(shopSell));
                        }
                }
            }
            ShopDataInfoDic[shopInfo.ShopType] = SortShopShell(shopingInfos);
        }
        private List<ShopigInfo> SortShopShell(List<ShopigInfo> shopInfos)
        {
            return shopInfos.OrderBy(it => it.Id).ToList();
            //return shopInfos.OrderByDescending(it =>
            //{
            //    int sortNumber = 1;
            //    switch (it.goodsType)
            //    {//2 4 1 3 商品类型顺序
            //        case RewardTypeEnum.RteItem:
            //            sortNumber = 7;
            //            break;
            //        case RewardTypeEnum.RteGold:
            //            sortNumber = 8;
            //            break;
            //        case RewardTypeEnum.RteDiamond:
            //            sortNumber = 11;
            //            break;
            //        case RewardTypeEnum.RtePetFragment:
            //            sortNumber = 10;
            //            break;
            //    }
            //    return sortNumber * 10 + it.rarity;
            //}).ToList();
        }
        public async void ReqBuy(ShopTypeEnum shopType, int cargoId, int count)
        {

            reqCargoId = cargoId;
            ShopSell shopSell = GetShopSell(cargoId);
            var response = await MessageSendHelper.CsBuygoods(new CS_BuyGoods() { BuyCount = count, BuyGoodsId = cargoId, ShopType = (ShopTypeEnum)shopSell.shopid });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                ShopigInfo shopig = null;
                shopig = shopDataInfoDic[shopType].FirstOrDefault(s => s.Id == reqCargoId);
                if (shopig.buyLimit >= 0)
                {
                    int remainCount = shopig.residueCount - count;
                    shopig.residueCount = Mathf.Max(0, remainCount);
                }
                OnshopBuyUpdate?.Invoke(shopType, shopig);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public async void TryReqRefreshShop(ShopTypeEnum shopId)
        {
            if (shopId == ShopTypeEnum.SteBlackMarket)
            {
                if (GameDoc.PlayerManager.MaxVipConfig.boutiquemanualrefreshlimit <= ShopInfoDic[shopId].ManualRefreshTimes)
                {
                    MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[1228], MessageBox.MessageBoxStyleFlag.BTN_OK);
                    return;
                }
                if (GameDoc.PlayerManager.VipAddition.boutiquemanualrefreshlimit <= ShopInfoDic[shopId].ManualRefreshTimes)
                {
                    MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[1229], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                    {
                        if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            TargetManager.GoToView(TargetView.Vip);
                        }
                    }, GameDoc.StrLib[171]);
                    return;
                }
            }
            SC_RefreshShop response = await MessageSendHelper.CsRefreshshop(new CS_RefreshShop() { ShopType = shopId });
            if (response.Retcode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                shopInfoDic[shopId] = response.ShopInfo;
                CreateDataInfo(shopInfoDic[shopId], shopInfoDic[shopId].GoodsInfos);
                RefreshShop?.Invoke(shopId);
                TipsView.ShowTipsView(strLib[1024]);
            }
            else
            {
                TipsView.ShowTipsView(response.Retcode.RetCode_, response.Retcode.Params);
            }
        }
        public async void ReqShopMissionInfo()
        {
            var response = await MessageSendHelper.CsShopmissioninfo(new CS_ShopMissionInfo());
            CompleteMissionId = response.CompleteMissionId;
        }
        [MessageHandler(MessageId.SC_AddCompleteShopMission)]
        public void MissionComplete(SC_AddCompleteShopMission sC_Add)
        {
            CompleteMissionId.AddRange(sC_Add.MissionId);
            MissionUpdateAction?.Invoke();
        }
        public void ShowDiamondShopView()
        {
            ShopigInfo shopigInfo = null;
            foreach (var it in ShopDataInfoDic)
            {
                foreach (var s in it.Value)
                {
                    if (s.Id == DiamondShopShellId)
                    {
                        shopigInfo = s;
                        break;
                    }
                }
            }
            if (shopigInfo == null)
            {
                Debug.LogError("未找到购买钻石商品");
                return;
            }
            buyShopingItem.InvokeByShop(shopigInfo, (ShopTypeEnum)shopigInfo.shopId);
        }

        public ShopSetting ShopSettingPro;
        public void InitNeedShowShopType(ShopTypeEnum shopType, int groupId = 0)
        {
            ShopSettingPro.ViewType = shopType;
            ShopSettingPro.ChoesType = shopType;
            ShopSettingPro.GroupId = groupId;
        }
        public void SetChoesType(ShopTypeEnum shopType)
        {
            ShopSettingPro.ChoesType = shopType;
        }
        /// <summary>
        /// 重置需要显示的商店类型
        /// </summary>
        public void RestNeedShowShopType()
        {
            ShopSettingPro.ViewType = ShopTypeEnum.SteVagrant;
            ShopSettingPro.ChoesType = ShopTypeEnum.SteVagrant;
            ShopSettingPro.GroupId = 0;
        }

        public List<ShopTypeEnum> GetOderShopTypes(int groupId)
        {
            List<ShopTypeEnum> shopTypes = new List<ShopTypeEnum>();
            foreach (var it in shopIdOrder)
            {
                var config = GetShopConfig((int)it);

                if (config.groupid.Count == 0)
                {
                    if (groupId == 0)
                        shopTypes.Add(it);
                }
                else
                {
                    foreach (var s in config.groupid)
                    {
                        if (s == groupId)
                        {
                            shopTypes.Add(it);
                            break;
                        }
                    }
                }
            }
            return shopTypes;
        }
        public override void Reset()
        {
            InitShopDataInfo();
            shopInfoDic.Clear();
            reqCargoId = 0;
            RestNeedShowShopType();
        }

        public void ResetToNewDayData()
        {
            InitReqShop();
        }
    }
    public class ShopDataInfo
    {
        public int id;
        public int count;
    }
    public struct ShopSetting
    {
        /// <summary>
        /// 界面的商城类型
        /// </summary>
        public ShopTypeEnum ViewType;
        /// <summary>
        /// 选中的商城类型
        /// </summary>
        public ShopTypeEnum ChoesType;
        public int GroupId;
    }
}