using System;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class CustomResourceCopy
    {
        public ResourceCopy Copy;
        public ResCopy resResCopy;
    }

    public class ResourceBattleManager : GameDocManagerBase,IFunctionUnLock
    {
        public delegate void OnResourceBattleUpdateHandle();
        public event OnResourceBattleUpdateHandle OnResourceBattleUpdate;
        public Dictionary<int, List<CustomResourceCopy>> CustomResourceCopyDic;
        public Dictionary<int, ResCopy> ResCopyResponseDic;
        private MultiKeyDictionary<ResourceCopyConfig> AllResourceCopyConfig { get; set; }

        private MultiKeyDictionary<ResourceCopy> AllResourceCopy { get; set; }

        public EnumFunction Type =>  EnumFunction.ResCopy;

        public bool IsReqMessageAtLogin => true;

        protected override void OnInit()
        {
            CustomResourceCopyDic = new Dictionary<int, List<CustomResourceCopy>>();
            AllResourceCopyConfig = GameDoc.ExcelLoader.GetExcelData<ResourceCopyConfig>();
            AllResourceCopy = GameDoc.ExcelLoader.GetExcelData<ResourceCopy>();
            ResCopyResponseDic = new Dictionary<int, ResCopy>();
            foreach (var item in GetAllResourceCopyConfig())
            {
                if (!CustomResourceCopyDic.ContainsKey(item.id))
                {
                    CustomResourceCopyDic[item.id] = new List<CustomResourceCopy>();
                }
                var allResourceCopy = GetAllResourceCopy();
                var resourceCopy = allResourceCopy.Where(s => s.type == item.id).ToList();
                var CustomRes = new List<CustomResourceCopy>();
                foreach (var res in resourceCopy)
                {
                    CustomRes.Add(new CustomResourceCopy() { Copy = res });
                }
                CustomResourceCopyDic[item.id] = CustomRes;
            }
        }

        public async ETTask GetClaimResCopy()
        {
            //功能等级不足的时候不请求数据 功能开放的时候 服务器会推数据下来
            bool notopen = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ResCopy);
            if (!notopen)
            {
                await MessageSendHelper.CsClaimrescopy(new CS_ClaimResCopy());
            }

        }

        [MessageHandler(MessageId.SC_ClaimResCopy)]
        private void scClaimResCopy(SC_ClaimResCopy response)
        {
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var item in response.ResCopyData)
                {
                    ResCopyResponseDic[(int)item.Type] = item;
                    if (CustomResourceCopyDic.ContainsKey((int)item.Type))
                    {
                        foreach (var CustomRes in CustomResourceCopyDic[(int)item.Type])
                        {
                            CustomRes.resResCopy = item;
                        }
                    }
                }
                OnResourceBattleUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        /// <summary>
        /// 买次数
        /// </summary>
        /// <param name="resourceType"></param>
        public async System.Threading.Tasks.Task<bool> BuyTimes(int resourceType, int buyTimes = 1)
        {
            var response = await MessageSendHelper.CsBuytimes(new CS_BuyTimes() { Type = (ResourceCopyTypeEnum)resourceType, BuyTimes = buyTimes });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (ResCopyResponseDic.ContainsKey((int)resourceType))
                {
                    ResCopyResponseDic[(int)resourceType].BuyTimes = response.NewbuyTimes;
                }
                if (CustomResourceCopyDic.ContainsKey((int)resourceType))
                {
                    foreach (var CustomRes in CustomResourceCopyDic[(int)resourceType])
                    {
                        CustomRes.resResCopy.BuyTimes = response.NewbuyTimes;
                    }
                }
                OnResourceBattleUpdate?.Invoke();
                EventManager.Dispatch(HotfixEventId.ResourceBattleRefreshRedPoint);
                TipsView.ShowTipsView(GameDoc.StrLib[898]);
                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return false;
            }
        }

        /// <summary>
        /// 扫荡
        /// </summary>
        /// <param name="resourceType"></param>
        /// <param name="index"></param>
        public async void SweepCopy(ResourceCopyTypeEnum resourceType, int index)
        {
            var response = await MessageSendHelper.CsSweepcopy(new CS_SweepCopy() { Type = resourceType, Index = index });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else
            {
                if (ResCopyResponseDic.ContainsKey((int)resourceType))
                {
                    ResCopyResponseDic[(int)resourceType].ChallengeTimes = response.NewChallengeTimes;
                }
                if (CustomResourceCopyDic.ContainsKey((int)resourceType))
                {
                    foreach (var CustomRes in CustomResourceCopyDic[(int)resourceType])
                    {
                        CustomRes.resResCopy.ChallengeTimes = response.NewChallengeTimes;
                    }
                }
                OnResourceBattleUpdate?.Invoke();
                EventManager.Dispatch(HotfixEventId.ResourceBattleRefreshRedPoint);
            }

        }
        /// <summary>
        /// 刷新资源
        /// </summary>
        /// <param name="response"></param>
        [MessageHandler(MessageId.SC_RefreshResCopy)]
        private void scRefreshResCopy(SC_RefreshResCopy response)
        {
            foreach (var item in response.Copies)
            {
                if (!ResCopyResponseDic.ContainsKey((int)item.Type))
                {
                    ResCopyResponseDic[(int)item.Type] = new ResCopy();
                }
                ResCopyResponseDic[(int)item.Type] = item;
                if (CustomResourceCopyDic.ContainsKey((int)item.Type))
                {
                    foreach (var CustomRes in CustomResourceCopyDic[(int)item.Type])
                    {
                        CustomRes.resResCopy = item;
                    }
                }
            }
            OnResourceBattleUpdate?.Invoke();
            EventManager.Dispatch(HotfixEventId.ResourceBattleRefreshRedPoint);
        }
        public List<ResourceCopyConfig> GetAllResourceCopyConfig()
        {
            return AllResourceCopyConfig.ToList();
        }

        public ResourceCopyConfig GetResourceCopyConfigbyId(int id)
        {
            return AllResourceCopyConfig["Id"][id];
        }

        public List<ResourceCopy> GetAllResourceCopy()
        {
            return AllResourceCopy.ToList();
        }

        private bool IsRedPointById(int confid)
        {
            List<CustomResourceCopy> copys;
            if (CustomResourceCopyDic.TryGetValue(confid,out copys) && copys.Count > 0 && 
                GameDocument.Instance.PlayerManager.PlayerLv < copys[0].Copy.unlocklv)
            {
                return false; //未解锁
            }
            if (ResCopyResponseDic.ContainsKey(confid))
            {
                var resCopy = ResCopyResponseDic[confid];
                var conf = GetResourceCopyConfigbyId(confid);
                
                return resCopy.BuyTimes + conf.challengetimes - resCopy.ChallengeTimes > 0;
            }
            
            return true;
        }

        public void SetAllRedPoint(Action<bool, string> setting)
        {
            foreach (var resCopy in CustomResourceCopyDic)
            {
                setting?.Invoke(IsRedPointById(resCopy.Key), resCopy.Key.ToString());
            }
        }
        public override void Reset()
        {
            ResCopyResponseDic.Clear();
        }

        public async ETTask OnUnLockFunction()
        {
            GetClaimResCopy();
        }
    }
}

