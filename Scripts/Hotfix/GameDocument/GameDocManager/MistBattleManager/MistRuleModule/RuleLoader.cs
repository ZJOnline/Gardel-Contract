using ETModel;
using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Assertions;

namespace ETHotfix.GameManager.MistRule
{
    public class RuleLoader
    {
        Dictionary<EnumMistRuleKind, MistRule> m_ruleDict = new Dictionary<EnumMistRuleKind, MistRule>();
        HashSet<EnumMistRuleKind> m_loadedRules = new HashSet<EnumMistRuleKind>();

        CommonRule m_commonRuleCache;
        public CommonRule CommonRule
        {
            get
            {
                if (m_commonRuleCache == null)
                    m_commonRuleCache = GetRuleInstance<CommonRule>(EnumMistRuleKind.EmrkCommon);

                return m_commonRuleCache;
            }
        }
        GhostBusterRule m_GhostBusterRuleCache;
        public GhostBusterRule GhostBusterRule
        {
            get
            {
                if (m_GhostBusterRuleCache == null)
                    m_GhostBusterRuleCache = GetRuleInstance<GhostBusterRule>(EnumMistRuleKind.EmrkGhostBuster);

                return m_GhostBusterRuleCache;
            }
        }

        MazeRule m_mazeRuleCache;
        public MazeRule MazeRule
        {
            get
            {
                if (m_mazeRuleCache == null)
                    m_mazeRuleCache = GetRuleInstance<MazeRule>(EnumMistRuleKind.EmrkMaze);

                return m_mazeRuleCache;
            }
        }

        UniversalRule _m_universalRuleCache;
        public UniversalRule UniversalRule
        {
            get
            {
                if (_m_universalRuleCache == null)
                    _m_universalRuleCache = GetRuleInstance<UniversalRule>(EnumMistRuleKind.EmrkNull);

                return _m_universalRuleCache;
            }
        }

        /// <summary> 加载规则 </summary>
        public void LoadRule(EnumMistRuleKind rule)
        {
            if (m_loadedRules.Add(rule))
            {
                Debug.Log($"<color=#1BC4C6>加载规则{rule}</color>");
                m_ruleDict[rule].Loaded();
                EventManager.Dispatch(HotfixEventId.MistRuleLoaded, rule);
            }
        }

        /// <summary> 卸载规则 </summary>
        public void UnloadRule(EnumMistRuleKind rule)
        {
            if (m_loadedRules.Remove(rule))
            {
                Debug.Log($"<color=#1BC4C6>卸载规则{rule}</color>");
                m_ruleDict[rule].Unloaded();
                EventManager.Dispatch(HotfixEventId.MistRuleUnLoaded, rule);
            }
        }

        /// <summary> 刷新当前地图需要加载的模块,并加载缺失的模块，移除不需要的模块 </summary>
        /// <param name="currentLevel"></param>
        public void RefreshRuleLoad(int mapConfId)
        {
            var mapConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistWorldMapConfig>()["mapid"][mapConfId];
            //Assert.IsNotNull(mapConf, "地图配置未找到");
            //准备需要加载的规则
            HashSet<EnumMistRuleKind> needLoad = new HashSet<EnumMistRuleKind>();
            //增加Null规则，作为通用规则
            needLoad.Add(EnumMistRuleKind.EmrkNull);
            needLoad.Add((EnumMistRuleKind)mapConf.maprule);

            //移除不需要加载的规则，调用需要加载的规则的Loaded方法
            HashSet<EnumMistRuleKind> currentLoaded = new HashSet<EnumMistRuleKind>(m_loadedRules);
            foreach (var loadedRule in currentLoaded)
            {
                if (needLoad.Contains(loadedRule)) m_ruleDict[loadedRule].Loaded();
                else UnloadRule(loadedRule);
            }
            //增加需要加载的规则
            foreach (var needLoadedRule in needLoad)
            {
                LoadRule(needLoadedRule);
            }
        }

        /// <summary> 卸载所有规则 </summary>
        public void UnloadAllRule()
        {
            foreach (var loadedRules in m_loadedRules.ToArray())
            {
                UnloadRule(loadedRules);
            }
        }

        public async ETTask LoginRequest()
        {
            foreach (var rule in m_ruleDict.Values)
            {
                await rule.UpdateRequest();
            }
        }

        public void ReceiveRoomInfoPostHandler()
        {
            foreach (var rule in m_loadedRules)
            {
                m_ruleDict[rule].ReceiveRoomInfoPostHandler();
            }
        }

        public void Init()
        {
            foreach (var ruleEnum in Enum.GetValues(typeof(EnumMistRuleKind)))
                InitRule((EnumMistRuleKind)ruleEnum);
        }

        public void Reset()
        {
            foreach (var rule in m_ruleDict.Values) rule.Reset();
            m_loadedRules.Clear();
            m_loadedRules.Add(EnumMistRuleKind.EmrkNull);
        }

        public T GetRuleInstance<T>(EnumMistRuleKind ruleType) where T : MistRule
        {
            m_ruleDict.TryGetValue(ruleType, out MistRule value);
            return value as T;
        }

        public IEnumerable<MistRule> GetAllRules()
        {
            return m_ruleDict.Values;
        }

        public IEnumerable<EnumMistRuleKind> GetLoadedRule()
        {
            return m_loadedRules;
        }

        public bool CheckRuleLoaded(EnumMistRuleKind ruleType)
        {
            return m_loadedRules.Contains(ruleType);
        }

        public bool CheckRuleContains(HashSet<EnumMistRuleKind> ruleSets)
        {
            return m_loadedRules.Overlaps(ruleSets);
        }

        void InitRule(EnumMistRuleKind ruleType)
        {
            if (!m_ruleDict.ContainsKey(ruleType))
            {
                switch (ruleType)
                {
                    case EnumMistRuleKind.EmrkNull: m_ruleDict.Add(ruleType, new UniversalRule()); break;
                    case EnumMistRuleKind.EmrkCommon: m_ruleDict.Add(ruleType, new CommonRule()); break;
                    case EnumMistRuleKind.EmrkGhostBuster: m_ruleDict.Add(ruleType, new GhostBusterRule()); break;
                    case EnumMistRuleKind.EmrkMaze: m_ruleDict.Add(ruleType, new MazeRule()); break;
                    case EnumMistRuleKind.EmrkNewbee: m_ruleDict.Add(ruleType, new NewbeeRule()); break;
                }
                m_ruleDict.TryGetValue(ruleType, out MistRule value);
                value?.Init();
            }
        }


    }
}
