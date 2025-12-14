/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/20 10:54:58
* 文件名：CrossArenaHonorManager
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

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
    /// <summary>
    /// 0未完成1完成可领奖2完成
    /// </summary>
    public enum CAHonorMissionState
    {
        /// <summary>
        /// 未完成
        /// </summary>
        Unfinished,
        /// <summary>
        /// 完成未领取
        /// </summary>
        FinishedNotReceived,
        /// <summary>
        /// 已领取
        /// </summary>
        AlreadyReceived
    }
    public enum CAHonorBigType
    {
        /// <summary>
        /// 擂台
        /// </summary>
        LT = 1,
        /// <summary>
        /// 综合
        /// </summary>
        Composite,

    }
    /// <summary>
    /// 擂台赛成就
    /// </summary>
    public class CrossArenaHonorManager : GameDocManagerBase
    {
        List<Proto.CrossArenaHonor> allList = new List<Proto.CrossArenaHonor>();
        public List<Proto.CrossArenaHonor> AllList { get => allList; private set => allList = value; }
        public event System.Action GetHonorList;
        public event System.Action<List<int>> UpdateListAction;
        public event System.Action<List<Proto.CrossArenaHonor>> HonorUpdateAction;
        /// <summary>
        /// 红点更新
        /// </summary>
        public event System.Action CanGetAwardUpdate;
        public Dictionary<int, long> CrossArenaHonorHis = new Dictionary<int, long>();
        public int CanGetAwardCount => AllList.Where((s) =>
        {
            return s.State == 1;
        }).Count();

        MultiKeyDictionary<Excel.CrossArenaHonor> CrossArenaHonorCfg;
        MultiKeyDictionary<Excel.CrossArenaHonorBigTypeCfg> CrossArenaHonorBigTypeCfg;
        MultiKeyDictionary<Excel.CrossArenaHonorGroupCfg> CrossArenaHonorGroupCfg;
        MultiKeyDictionary<CrossArenaHonorHisCfg> CrossArenaHonorHisCfgs;
        public List<CrossArenaHonorGroupCfg> CrossArenaHonorGroupCfgList { get; private set; }
        Dictionary<int, CrossArenaHonorHisCfg> hisCfgDic = new Dictionary<int, CrossArenaHonorHisCfg>();

        /// <summary>
        /// 陈列室类型
        /// </summary>
        public const int HisType = 4;
        protected override void OnInit()
        {
            CrossArenaHonorCfg = GameDoc.ExcelLoader.GetExcelData<Excel.CrossArenaHonor>();
            CrossArenaHonorBigTypeCfg = GameDoc.ExcelLoader.GetExcelData<CrossArenaHonorBigTypeCfg>();
            CrossArenaHonorGroupCfg = GameDoc.ExcelLoader.GetExcelData<CrossArenaHonorGroupCfg>();
            CrossArenaHonorGroupCfgList = CrossArenaHonorGroupCfg.ToList();
            CrossArenaHonorHisCfgs = GameDoc.ExcelLoader.GetExcelData<CrossArenaHonorHisCfg>();
            foreach (CrossArenaHonorHisCfg item in CrossArenaHonorHisCfgs)
            {
                hisCfgDic.Add(item.id, item);
            }
        }
        public List<Excel.CrossArenaHonor> GetCfgListByBigType(int bigType)
        {
            List<Excel.CrossArenaHonor> cfgList = new List<Excel.CrossArenaHonor>();
            foreach (Excel.CrossArenaHonor cfg in CrossArenaHonorCfg)
            {
                if (cfg.bigtype == bigType)
                    cfgList.Add(cfg);
            }
            return cfgList;
        }
        public Excel.CrossArenaHonor GetCrossArenaHonorCfg(int id)
        {
            return CrossArenaHonorCfg["id"][id];
        }
        public Excel.CrossArenaHonorBigTypeCfg GetCrossArenaHonorBigTypeCfg(int bigType)
        {
            return CrossArenaHonorBigTypeCfg["bigtype"][bigType];
        }
        public Excel.CrossArenaHonorGroupCfg GetCrossArenaHonorGroupCfg(int group)
        {
            return CrossArenaHonorGroupCfg["group"][group];
        }
        public CrossArenaHonorHisCfg GetCrossArenaHonorHisCfg(int id)
        {
            return hisCfgDic[id];
        }
        public List<Proto.CrossArenaHonor> GetListByBigType(int type)
        {
            return allList.Where(s =>
            {
                var cfg = GetCrossArenaHonorCfg(s.Id);
                return cfg != null && cfg.bigtype == type;
            }).ToList();
        }
        public Proto.CrossArenaHonor FinFristDataByType(int type)
        {
            var item = AllList.FirstOrDefault((s) =>
             {
                 var cfg = GetCrossArenaHonorCfg(s.Id);
                 return cfg != null && cfg.bigtype == type;
             });
            return item;
        }
        public override void Reset()
        {
            allList.Clear();
            CrossArenaHonorHis.Clear();
        }

        public async void ReqCS_CrossArenaHonor()
        {
            var req = await MessageSendHelper.CsCrossarenahonor(new CS_CrossArenaHonor());
            if (req.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                AllList = SortHonorList(req.Infos);
                GetHonorList?.Invoke();
                CanGetAwardUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(req.RetCode);
            }
        }
        public async void ReqCS_CrossArenaHonorJL(List<int> idList)
        {
            var req = await MessageSendHelper.CsCrossarenahonorjl(new CS_CrossArenaHonorJL() { Id = new RepeatedField<int> { idList } });
            if (req.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var id in idList)
                {
                    var item = AllList.FirstOrDefault(s => s.Id == id);
                    item.State = 2;
                }

                AllList = SortHonorList(AllList);
                UpdateListAction?.Invoke(idList);
                CanGetAwardUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(req.RetCode);
            }
        }
        public async void ReqCS_CrossArenaHonorHis(System.Action HonorHisUpdateAction)
        {
            var req = await MessageSendHelper.CsCrossarenahonorhis(new CS_CrossArenaHonorHis());
            if (req.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CrossArenaHonorHis.Clear();
                for (int i = 0; i < req.Id.Count; i++)
                {
                    int id = req.Id[i];
                    long time = req.Flishtime[i];
                    CrossArenaHonorHis.Add(id, time);
                }
                HonorHisUpdateAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(req.RetCode);
            }
        }
        [MessageHandler(MessageId.SC_CrossArenaHonorRef)]
        void OnSC_CrossArenaHonorRef(SC_CrossArenaHonorRef update)
        {
            foreach (var info in update.Info)
            {
                var index = AllList.FindIndexEx(s => s.Id == info.Id);
                if (index >= 0)
                {
                    AllList[index] = info;
                    //Debug.LogError($"SC_CrossArenaHonor.infos not find id:{update.Info.Id}");
                }
                else
                {
                    AllList.Add(info);
                }
            }

            AllList = SortHonorList(AllList);
            CanGetAwardUpdate?.Invoke();
            HonorUpdateAction?.Invoke(update.Info.ToList());
        }

        public List<Proto.CrossArenaHonor> SortHonorList(IList<Proto.CrossArenaHonor> list)
        {
            var ie = list.OrderByDescending(s => s.Curr);
            ie = ie.OrderByDescending((s) =>
              {
                  int stateNumber = 0;
                  switch ((CAHonorMissionState)s.State)
                  {
                      case CAHonorMissionState.Unfinished:
                          break;
                      case CAHonorMissionState.FinishedNotReceived:
                          stateNumber = 1;
                          break;
                      case CAHonorMissionState.AlreadyReceived:
                          stateNumber = -1;
                          break;
                      default:
                          break;
                  }
                  return stateNumber;
              });
            return ie.ToList();
        }

    }
}