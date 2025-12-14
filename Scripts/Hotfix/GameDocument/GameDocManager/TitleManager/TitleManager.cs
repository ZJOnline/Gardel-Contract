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
    public partial class TitleManager : GameDocManagerBase
    {
        MultiKeyDictionary<NewTitleSytemConfig> titleConfig { get => GameDocument.Instance.ExcelLoader.GetExcelData<NewTitleSytemConfig>(); }
        public int CurEquipId;
        /// <summary>
        /// 已解锁的所有称号
        /// </summary>
        public Dictionary<int, NewTitleInfo> UnLockTiles = new Dictionary<int, NewTitleInfo>();
        public List<NewTitleSytemConfig> TitleConfigList;
        public event System.Action<int, int> EquipAction;
        public event System.Action<int> UnEquipAction;
        protected override void OnInit()
        {
            TitleConfigList = titleConfig.ToList();
        }
        public override void Reset()
        {

        }
        public void InitTitle(NewTitle newTitle)
        {
            UnLockTiles.Clear();
            CurEquipId = 0;
            if (newTitle == null)
            {
                return;
            }
            CurEquipId = newTitle.CurEquip;
            foreach (var it in newTitle.Info)
            {
                UnLockTiles.Add(it.CfgId, it);
            }
        }
        public NewTitleSytemConfig GetTitleCfg(int titleId)
        {
            return titleConfig["id"][titleId];
        }
        public NewTitleInfo GetNewTitleInfo(int titleId)
        {
            if (!UnLockTiles.ContainsKey(titleId))
            {
                return null;
            }
            return UnLockTiles[titleId];
        }
        /// <summary>
        /// 称号是否锁住
        /// </summary>
        /// <param name="titleId"></param>
        /// <returns></returns>
        public bool IsTitleLock(int titleId)
        {
            var titleInfo = GetNewTitleInfo(titleId);
            bool isLock = false;
            if (titleInfo == null)
            {
                isLock = true;
            }
            else
            {
                if (titleInfo.ExpireStamp > 0 && titleInfo.ExpireStamp <= CommonTools.CurrentTimestamp)
                {
                    isLock = true;
                }
                else
                {
                    isLock = false;
                }
            }
            return isLock;
        }
        Dictionary<int, int> propertys = new Dictionary<int, int>();
        public List<Vector2Int> GetTitlesProperty(List<int> titles, List<Vector2Int> sumPropertyList)
        {
            propertys.Clear();
            sumPropertyList.Clear();
            foreach (var it in titles)
            {
                var cfg = GetTitleCfg(it);
                if (cfg == null) {
                    Debug.LogError($"not find id: {it} in Hotfix_NewTitleSytemConfig");
                    continue;
                }
                foreach (var list in cfg.addproperty)
                {
                    if (propertys.ContainsKey(list[0]))
                    {
                        propertys[list[0]] += list[1];
                    }
                    else
                    {
                        propertys.Add(list[0], list[1]);
                    }
                }
            }
            foreach (var item in propertys)
            {
                sumPropertyList.Add(new Vector2Int() { x = item.Key, y = item.Value });
            }
            return sumPropertyList;
        }
        #region 协议
        [MessageHandler(MessageId.SC_AddNewTitle)]
        public void OnAddNewTitle(SC_AddNewTitle title)
        {
            foreach (var it in title.NewTitles)
            {
                if (UnLockTiles.ContainsKey(it.CfgId))
                {
                    UnLockTiles[it.CfgId] = it;
                }
                else
                {
                    UnLockTiles.Add(it.CfgId, it);
                }
            }
        }
        [MessageHandler(MessageId.SC_NewTitleExpire)]
        public void OnAddNewTitleExpire(SC_NewTitleExpire response)
        {
            foreach (var it in response.TitleIds)
            {
                if (UnLockTiles.ContainsKey(it))
                {
                    UnLockTiles.Remove(it);
                }
                if (CurEquipId == it) {
                    CurEquipId = 0;
                    UnEquipAction?.Invoke(it);
                }
            }
            
        }
        public async void ReqEquipNewTitle(int titleId)
        {
            var response = await MessageSendHelper.CsEquipnewtitle(new CS_EquipNewTitle() { NewTitleId = titleId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                int lastEquiId = CurEquipId;
                CurEquipId = titleId;
                EquipAction?.Invoke(lastEquiId, CurEquipId);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }
        public async void ReqDischargeNewTitle(int titleId)
        {
            var response = await MessageSendHelper.CsUnequipnewtitle(new CS_UnEquipNewTitle() { NewTitleId = titleId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CurEquipId = 0;
                UnEquipAction?.Invoke(titleId);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }
        #endregion
    }
}