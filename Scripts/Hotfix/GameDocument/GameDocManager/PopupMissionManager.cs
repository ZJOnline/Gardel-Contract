using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    public partial class PopupMissionManager : GameDocManagerBase, IUpdatableManager
    {
        MultiKeyDictionary<Excel.PopupMission> PopupMissions;
        MultiKeyDictionary<HotfixExcel.Hotfix_PopupMissionTypeCfg> PopupMissionTyps;

        public event Action<BusinessPopupItem> BusinessUpdateAction;
        public event Action<BusinessPopupItem> AddBusinessPopupAction;
        public event Action<BusinessPopupItem> RechargeUpdate;
        public event Action<BusinessPopupItem> RemoveBusinessPopup;
        public List<BusinessPopupItem> BusinessPopupItems { get; private set; } = new List<BusinessPopupItem>();
        /// <summary>
        /// 配置id对应订单
        /// </summary>
        Dictionary<string, long> OrderDic = new Dictionary<string, long>();
        /// <summary>
        /// 最新的任务弹出的时间
        /// </summary>
        Dictionary<int, long> MissionTypePopupTime = new Dictionary<int, long>();
        protected override void OnInit()
        {
            PopupMissions = GameDoc.ExcelLoader.GetExcelData<Excel.PopupMission>();
            PopupMissionTyps = GameDoc.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_PopupMissionTypeCfg>();
            EventManager.Regist(HotfixEventId.OnPurchaseCompleteAction, OnPurchaseCompleteAction);
        }

        private void OnPurchaseCompleteAction(object obj)
        {
            if (obj is string orderId)
            {
                if (OrderDic.ContainsKey(orderId))
                {
                    var popuId = OrderDic[orderId];
                    var item = BusinessPopupItems.FirstOrDefault(s => s.PopupId == popuId);
                    if (item != null)
                    {
                        item.AlreadyBuyTime++;
                        RechargeUpdate?.Invoke(item);
                    }
                }
            }
        }
        public void DoRecharge(BusinessPopupItem popupItem)
        {
            var cfg = GetPopupMission(popupItem.CfgId);
            string productId = GameDocument.Instance.RechargeManager.FindProductIdConfigById(cfg.productid);
            if (!string.IsNullOrEmpty(productId))
            {
                if (!OrderDic.ContainsKey(productId))
                {
                    OrderDic.Add(productId, popupItem.PopupId);
                }
                //GameDocument.Instance.RechargeManager.Purchase(productId);
                GameDocument.Instance.RechargeManager.PurchaseByRechargeProductConfigId(cfg.productid);
            }
            else
            {
                Debug.Log("productId is empty");
            }
        }
        public PopupMission GetPopupMission(int id)
        {
            return PopupMissions["id"][id];
        }
        public HotfixExcel.Hotfix_PopupMissionTypeCfg GetPopupMissionTypeCfg(int missionType)
        {

            return PopupMissionTyps["missiontype"][missionType];
        }

        [MessageHandler(MessageId.SC_BusinessPopupInit)]
        void OnSC_BusinessPopupInit(SC_BusinessPopupInit response)
        {
            BusinessPopupItems = response.Popups.OrderBy((s) => s.ExpireTime).ToList();
        }
        [MessageHandler(MessageId.SC_BusinessUpdate)]
        void OnSC_BusinessUpdate(SC_BusinessUpdate response)
        {
            var index = BusinessPopupItems.FindIndexEx((s) => s.PopupId == response.Popup.PopupId);
            //保留已购买次数大的，由于客户端已购买了，但是服务器可能还未收到购买消息
            int alreadyBuyTime = Mathf.Max(BusinessPopupItems[index].AlreadyBuyTime, response.Popup.AlreadyBuyTime);
            BusinessPopupItems[index] = response.Popup;
            BusinessUpdateAction?.Invoke(response.Popup);
        }
        //List<BusinessPopupItem> BusinessPopupUISequence = new List<BusinessPopupItem>();
        [MessageHandler(MessageId.SC_AddBusinessPopup)]
        public async void OnSC_AddBusinessPopup(SC_AddBusinessPopup response)
        {
            if (BusinessPopupItems.FirstOrDefault((s) => s.PopupId == response.Popup.PopupId) != null)
            {
                Debug.LogError("加入相同的商业弹窗活动");
                return;
            }
            BusinessPopupItems.Add(response.Popup);
            BusinessPopupItems = BusinessPopupItems.OrderBy((s) => s.ExpireTime).ToList();
            AddBusinessPopupAction?.Invoke(response.Popup);
            if (!GameDocument.Instance.LoginManager.LoginSucess)//当没有登录完成就收到消息时，需要等待主界面打开
            {
                await Awaiters.Until(() => GameDocument.Instance.UIManager.IsUIViewShowing<MainView>());
            }
            var cfg = GetPopupMission(response.Popup.CfgId);
            if (cfg == null)
            {
                Debug.LogError($"not find {response.Popup.CfgId} in PopupMission.xlsx");
                return;
            }
            var misstionCfg = GetPopupMissionTypeCfg(cfg.missiontype);
            if (misstionCfg == null)
            {
                Debug.LogError($"not find {cfg.missiontype} in PopupMissionTypeCfg.xlsx");
                return;
            }
            if (MissionTypePopupTime.TryGetValue(cfg.missiontype, out var lastTime) && (CommonTools.CurrentTimestamp - lastTime) <= misstionCfg.nextpoptime * 1000)
            {
                return;
            }
            MissionTypePopupTime[cfg.missiontype] = (long)CommonTools.CurrentTimestamp;
            GameDoc.UIManager.ShowWindowWithSequence<PopupMissionWindow>((s) =>
            {
                ((PopupMissionWindow)s).InitData(response.Popup);
            });
        }
        public override void Reset()
        {
            BusinessPopupItems.Clear();
        }
        List<BusinessPopupItem> needRemoveList = new List<BusinessPopupItem>();

        public void OnUpdate()
        {
            if (BusinessPopupItems.Count > 0)
            {
                needRemoveList.Clear();
                for (int i = 0, count = BusinessPopupItems.Count; i < count; i++)
                {
                    var item = BusinessPopupItems[i];
                    if (item.ExpireTime < CommonTools.CurrentTimestamp)
                    {//充值过期执行清除
                        needRemoveList.Add(item);
                    }
                }
                for (int i = 0, count = needRemoveList.Count; i < count; i++)
                {
                    var item = needRemoveList[i];
                    BusinessPopupItems.Remove(item);
                    RemoveBusinessPopup?.Invoke(item);
                }
            }
        }
    }
}