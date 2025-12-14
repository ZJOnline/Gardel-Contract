/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/13 20:30:39
* 文件名：CrossArenaVipModuleManager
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
    public class CrossArenaVipModule
    {
        public class CAVipModule
        {
            public bool IsUnLock;
            public CrossArenaVipModuleCfg Cfg;
            public bool IsShowLockState;
            public CAVipModule(CrossArenaVipModuleCfg cfg, bool isUnlock, bool isShowLockState)
            {
                IsUnLock = isUnlock;
                Cfg = cfg;
                IsShowLockState = isShowLockState;
            }
        }
        List<CrossArenaVipModuleCfg> vipModuleCfgs = new List<CrossArenaVipModuleCfg>();
        public CrossArenaVipModule(int id)
        {
            vipModuleCfgs = GameDocument.Instance.CrossArenaVipModuleManager.GetModulesById(id);
        }
        public List<CAVipModule> GetModuleList(int vipLvl, bool isOnlyCurrentLvl)
        {
            List<CAVipModule> list = new List<CAVipModule>();
            foreach (var item in vipModuleCfgs)
            {
                if (!isOnlyCurrentLvl || item.viplvl == vipLvl)
                {
                    CAVipModule module = new CAVipModule(item, vipLvl >= item.viplvl, !isOnlyCurrentLvl);
                    list.Add(module);
                }
            }
            return list;
        }
    }
    /// <summary>
    /// 擂台赛特权模块
    /// </summary>
    public class CrossArenaVipModuleManager : GameDocManagerBase
    {
        Dictionary<int, CrossArenaLvCfg> CrossArenaLvCfgDic = new Dictionary<int, CrossArenaLvCfg>();
        /// <summary>
        /// Vector2Int:id 特权等级 value:表示该特权模块该等级有的特权配置，如果为null表示，等级太低未解锁
        /// </summary>
        Dictionary<Vector2Int, CrossArenaVipModuleCfg> CrossArenaVipModuleCfgDic = new Dictionary<Vector2Int, CrossArenaVipModuleCfg>();
        /// <summary>
        /// 一个特权模块的所有等级配置 key 为特权模块id
        /// </summary>
        Dictionary<int, List<CrossArenaVipModuleCfg>> CrossArenaVipListModuleDic = new Dictionary<int, List<CrossArenaVipModuleCfg>>();
        /// <summary>
        /// 每个等级所拥有的特权模块（包含之前等级的）
        /// </summary>
        Dictionary<int, List<CrossArenaVipModuleCfg>> ModuleVipLvlListDic = new Dictionary<int, List<CrossArenaVipModuleCfg>>();
        /// <summary>
        /// 每个等级所激活的新的特权模块（未包含之前等级的）
        /// </summary>
        Dictionary<int, List<CrossArenaVipModuleCfg>> UnLockModuleVipLvlListDic = new Dictionary<int, List<CrossArenaVipModuleCfg>>();
        Dictionary<int, CrossArenaVipModule> CrossArenaVipModuleDic = new Dictionary<int, CrossArenaVipModule>();
        /// <summary>
        /// 一个特权模块的所有等级配置 key 为特权模块id
        /// </summary>
        int maxVipLvl;
        const int minVipLvl = 1;
        List<int> AllModuleIds = new List<int>();

        /// <summary>
        /// Vector2Int:id 特权等级 value:表示该特权模块该等级有的特权配置，如果为null表示，等级太低未解锁
        /// </summary>
        Dictionary<Vector2Int, HotfixExcel.Hotfix_CrossArenaVipModuleCfg> HotfixCrossArenaVipModuleCfgDic = new Dictionary<Vector2Int, HotfixExcel.Hotfix_CrossArenaVipModuleCfg>();

        public int PlayerPrefVipLvl
        {
            get
            {
                var prefsLvl = PlayerPrefsUtils.GetInt(PlayerPrefsUtils.CrossArenaVipLvl);
                prefsLvl = Mathf.Max(1, prefsLvl);
                return prefsLvl;
            }
        }
        protected override void OnInit()
        {
            var lvlCfg = GameDoc.ExcelLoader.GetExcelData<CrossArenaLvCfg>();
            var moduleCfg = GameDoc.ExcelLoader.GetExcelData<CrossArenaVipModuleCfg>();
            var hotfixModuleCf = GameDoc.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_CrossArenaVipModuleCfg>();
            foreach (CrossArenaLvCfg cfg in lvlCfg)
            {
                CrossArenaLvCfgDic.Add(cfg.lv, cfg);
                maxVipLvl = Mathf.Max(maxVipLvl, cfg.lv);
            }
            foreach (CrossArenaVipModuleCfg cfg in moduleCfg)
            {
                var key = new Vector2Int(cfg.id, cfg.viplvl);
                if (!CrossArenaVipModuleCfgDic.ContainsKey(key))
                {
                    AddModulCfg(key, cfg);
                }
                if (!CrossArenaVipListModuleDic.ContainsKey(cfg.id))
                {
                    CrossArenaVipListModuleDic.Add(cfg.id, new List<CrossArenaVipModuleCfg>());
                }
                CrossArenaVipListModuleDic[cfg.id].Add(cfg);
                if (!AllModuleIds.Contains(cfg.id))
                {
                    AllModuleIds.Add(cfg.id);
                }
                if (!UnLockModuleVipLvlListDic.ContainsKey(cfg.viplvl))
                {
                    UnLockModuleVipLvlListDic.Add(cfg.viplvl, new List<CrossArenaVipModuleCfg>());
                }
                UnLockModuleVipLvlListDic[cfg.viplvl].Add(cfg);
            }
            foreach (var id in AllModuleIds)
            {
                for (int i = maxVipLvl; i >= minVipLvl; i--)
                {
                    var key = new Vector2Int(id, i);
                    var cfg = GetCrossArenaVipModule(id, i);
                    if (i > minVipLvl && cfg == null)//用之前的特权模块填补
                    {
                        for (int j = i - 1; j >= minVipLvl; j--)
                        {
                            var lastCfg = GetCrossArenaVipModule(id, j);
                            if (lastCfg != null)
                            {
                                AddModulCfg(key, lastCfg);
                                break;
                            }
                        }
                    }
                }
            }
            foreach (var item in CrossArenaVipListModuleDic)
            {
                CrossArenaVipModuleDic.Add(item.Key, new CrossArenaVipModule(item.Key));
            }
            foreach (HotfixExcel.Hotfix_CrossArenaVipModuleCfg cfg in hotfixModuleCf)
            {
                var key = new Vector2Int(cfg.id, cfg.viplvl);
                if (!HotfixCrossArenaVipModuleCfgDic.ContainsKey(key))
                {
                    HotfixCrossArenaVipModuleCfgDic.Add(key, cfg);
                }
            }
        }


        private void AddModulCfg(UnityEngine.Vector2Int key, CrossArenaVipModuleCfg cfg)
        {
            CrossArenaVipModuleCfgDic.Add(key, cfg);
            int lvl = key.y;
            if (!ModuleVipLvlListDic.ContainsKey(lvl))
            {
                ModuleVipLvlListDic.Add(lvl, new List<CrossArenaVipModuleCfg>());
            }
            ModuleVipLvlListDic[lvl].Add(cfg);
        }
        public override void Reset()
        {

        }
        /// <summary>
        ///vipLvl <0表示使用自己的特权等级
        /// </summary>
        /// <param name="moduleId"></param>
        /// <param name="vipLvl"> <0表示使用自己的特权等级 </param>
        /// <returns></returns>
        public string GetVipModelTip(int moduleId, int vipLvl = -1)
        {
            if (vipLvl < 0)
            {
                vipLvl = GameDoc.ContestArenaManager.LvGrade;
            }
            var moduleCfg = GetCrossArenaVipModule(moduleId, vipLvl);
            if (moduleCfg != null)
            {
                return string.Format(GameDocument.Instance.StrLib[2970], GameDocument.Instance.ContestArenaManager.LvGrade, GameDocument.Instance.StrLib[moduleCfg.desc]);
            }
            else
            {
                return string.Empty;
            }

        }
        //public CrossArenaVipModuleCfg GetCrossArenaVipModule(CrossArenaVipModuleEnum moduleId, int vipLvl)
        //{
        //    return GetCrossArenaVipModule(moduleId, vipLvl);
        //}
        public CrossArenaVipModuleCfg GetCrossArenaVipModule(int moduleId, int vipLvl)
        {
            var key = new Vector2Int(moduleId, vipLvl);
            if (CrossArenaVipModuleCfgDic.TryGetValue(key, out var value))
            {
                return value;
            }
            return null;
        }
        public List<CrossArenaVipModuleCfg> GetSelfModuleListByVipLvl()
        {
            return GetModuleListByVipLvl(GameDoc.ContestArenaManager.LvGrade);
        }
        /// <summary>
        /// 获得该等级获得的所有的
        /// </summary>
        /// <param name="vipLvl"></param>
        /// <returns></returns>
        public List<CrossArenaVipModuleCfg> GetModuleListByVipLvl(int vipLvl)
        {
            if (ModuleVipLvlListDic.TryGetValue(vipLvl, out var value))
            {
                return value;
            }
            return null;
        }
        public List<CrossArenaVipModuleCfg> GetModulesById(int id)
        {
            if (CrossArenaVipListModuleDic.TryGetValue(id, out var value))
            {
                return value;
            }
            return null;
        }
        /// <summary>
        /// 获得vip功能模块
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public CrossArenaVipModule GeVipModuleById(int id)
        {
            if (CrossArenaVipModuleDic.TryGetValue(id, out var value))
            {
                return value;
            }
            return null;
        }
        public List<CrossArenaVipModuleCfg> GetUnlockModulesById(int lvl)
        {
            if (UnLockModuleVipLvlListDic.TryGetValue(lvl, out var value))
            {
                return value;
            }
            return null;
        }
        /// <summary>
        /// 获得下一级解锁的功能模块
        /// </summary>
        /// <param name="vipLvl"></param>
        /// <returns></returns>
        public List<CrossArenaVipModuleCfg> GetNextLvlUnlockModule(int vipLvl)
        {
            if (vipLvl < maxVipLvl)
            {
                return GetUnlockModulesById(vipLvl + 1);
            }
            return default;
        }
        public CrossArenaLvCfg GetCrossArenaLvCfg(int lvl)
        {
            if (CrossArenaLvCfgDic.TryGetValue(lvl, out var value))
            {
                return value;
            }
            return null;
        }
        public HotfixExcel.Hotfix_CrossArenaVipModuleCfg GetHotfixCrossArenaVipModule(int moduleId, int vipLvl)
        {
            var key = new Vector2Int(moduleId, vipLvl);
            if (HotfixCrossArenaVipModuleCfgDic.TryGetValue(key, out var value))
            {
                return value;
            }
            return null;
        }
        public HotfixExcel.Hotfix_CrossArenaLvCfg GetHotfixCrossArenaLvCfg(int lvl)
        {
            var cfg = GameDoc.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_CrossArenaLvCfg>()["lv"][lvl];
            return cfg;
        }
        public void SavePrefVipLvl(int lvl)
        {
            PlayerPrefsUtils.SetInt(PlayerPrefsUtils.CrossArenaVipLvl, lvl);
        }

    }
}
