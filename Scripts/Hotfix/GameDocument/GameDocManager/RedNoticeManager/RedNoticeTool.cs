using GameClass;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class RedNoticeTool
    {
        private Dictionary<string, RedNoticeTreeNode> AllTreeNode;
        private RedNodeResetDataConfig ResetableNodeConfig;
        private GameDocument m_gameDoc;
        /// <summary>
        /// 获得一个指定名称的节点的状态值
        /// </summary>
        /// <param name="nodeName"></param>
        /// <returns></returns>
        public bool GetNodeState(string nodeName, string instanceId = null)
        {
            if (AllTreeNode.TryGetValue(nodeName, out RedNoticeTreeNode value))
            {
                switch (value.NodeType)
                {
                    case RedNodeType.Normal:
                        if (!string.IsNullOrEmpty(instanceId) && value.IsLeaf)
                        {
                            if (value.InstanceNodeDict.TryGetValue(instanceId, out RedNoticeTreeNode instanceNode))
                            {
                                return instanceNode.HasNotice;
                            }
                        }
                        return value.HasNotice;
                    case RedNodeType.Ins:
                        if (string.IsNullOrEmpty(instanceId))
                        {
                            return false;
                        }
                        else if (value.InstanceNodeDict.TryGetValue(instanceId, out RedNoticeTreeNode instanceNode))
                        {
                            return instanceNode.HasNotice;
                        }
                        return false;
                    default:
                        return false;
                }
            }
            else
            {
                Debug.LogWarning($"没有找到名为{nodeName}的红点树节点");
                return false;
            }
        }

        public void UpdateNodeState(string nodeName, string instanceId = null)
        {
            var res = RedNoticeHandler.HandleRedState(nodeName, instanceId);
            SetNodeState(nodeName, res.state, res.instanceId);
        }

        /// <summary>
        /// 设置一个红点节点的状态,只对叶子节点有效(所有红点状态在初始化时都将重置为false)
        /// </summary>
        /// <param name="nodeName"></param>
        /// <param name="state"></param>
        public void SetNodeState(string nodeName, bool state, string instanceObj = null)
        {
            if (AllTreeNode.TryGetValue(nodeName, out RedNoticeTreeNode value))
            {
                if (value.IsLeaf)
                {
                    if (string.IsNullOrEmpty(instanceObj))
                        value.HasNotice = state;
                    else
                    {
                        SetNodeStateByInsId(value, instanceObj, state);
                    }
                }
                else Debug.LogWarning($"对非叶子节点{nodeName}设置状态的操作无效");
            }
            else
                Debug.LogWarning($"没有找到名为{nodeName}的红点树节点");
        }
        /// <summary>
        /// 递归找到所有实例节点
        /// </summary>
        /// <param name="value"></param>
        /// <param name="instanceStr"></param>
        /// <param name="state"></param>
        void SetNodeStateByInsId(RedNoticeTreeNode value, string instanceStr, bool state)
        {
            if (!value.InstanceNodeDict.ContainsKey(instanceStr))
            {
                value.InstanceNodeDict.Add(instanceStr, new RedNoticeTreeNode(value.Name) { InstanceId = instanceStr, ParentNode = value, Children = value.Children });
            }
            value.InstanceNodeDict[instanceStr].HasNotice = state;
            if (value.ParentNode != null && value.ParentNode.NodeType == RedNodeType.Ins)//只有实例节点才能上传到父节点的InstanceNodeDict里
            {
                SetNodeStateByInsId(value.ParentNode, instanceStr, state);
            }

        }

        /// <summary>
        /// 设置一个叶子节点状态为False,并且在指定时间(服务器时间)后重置为True
        /// </summary>
        /// <param name="nodeName"></param>
        /// <param name="ResetTime"></param>
        public void SetNodeStateFalse(string nodeName, TimeSpan resetTime)
        {
            SetNodeState(nodeName, false);
            DateTime svrTime = CommonTools.ServerTime.Date;
            svrTime.AddDays(1);
            svrTime.Add(resetTime);
            ResetableNodeConfig.SetNodeStateFalse(nodeName, GameDocument.Instance.PlayerManager.PlayerIdInLong, svrTime);
            PlayerPrefsTool.REDNODE_RESETABLE_CONFIG.SetValue(ResetableNodeConfig.ToString());
        }
        #region 硬盘状态
        //string trueSuffix = "-1";
        //string falseSuffix = "-0";
        ///// <summary>
        ///// 设置硬盘状态，用于有新东西需要查看显示红点
        ///// </summary>
        ///// <param name="nodeName"></param>
        ///// <param name="id"></param>
        ///// <param name="state"></param>
        //public void SetNodeSateAndSaveDisk(string nodeName, bool state, string id)
        //{
        //    if (string.IsNullOrEmpty(id))
        //        return;
        //    string falseStr = id + falseSuffix;//0表示false 1表示true
        //    string trueStr = id + trueSuffix;
        //    if (PlayerPrefsUtils.HasValue(nodeName, falseStr))
        //    {
        //        if (state)
        //            PlayerPrefsUtils.SetString(nodeName, PlayerPrefsUtils.GetString(nodeName).Replace(falseStr, trueStr));
        //    }
        //    else if (PlayerPrefsUtils.HasValue(nodeName, trueStr))
        //    {
        //        if (!state)
        //            PlayerPrefsUtils.SetString(nodeName, PlayerPrefsUtils.GetString(nodeName).Replace(trueStr, falseStr));
        //    }
        //    else
        //    {
        //        if (state)
        //        {
        //            PlayerPrefsUtils.AddVale(nodeName, trueStr);
        //        }
        //        else
        //        {
        //            PlayerPrefsUtils.AddVale(nodeName, falseStr);
        //        }
        //    }
        //    if (DiskStates.ContainsKey(nodeName))
        //    {
        //        var index = DiskStates[nodeName].FindIndexEx((it) => it.Item1 == id);
        //        if (index != -1)
        //        {
        //            DiskStates[nodeName].RemoveAt(index);
        //        }
        //        DiskStates[nodeName].Add((id, state));
        //    }
        //    else
        //    {
        //        DiskStates.Add(nodeName, new List<(string, bool)>() { (id, state) });
        //    }
        //    SetNodeState(nodeName, state, id);
        //}
        //public void InitDiskState()
        //{
        //    DiskStates = new Dictionary<string, List<(string, bool)>>();
        //    foreach (var it in PlayerPrefsUtils.GetAllString())
        //    {
        //        DiskStates.Add(it.Key, new List<(string, bool)>());
        //        foreach (var item in it.Value)
        //        {
        //            string id = "";
        //            if (item.Contains(trueSuffix))
        //            {
        //                id = item.Replace(trueSuffix, "");
        //                DiskStates[it.Key].Add((id, true));
        //                SetNodeState(it.Key, true, id);
        //            }
        //            else if (item.Contains(falseSuffix))
        //            {
        //                id = item.Replace(falseSuffix, "");
        //                DiskStates[it.Key].Add((id, false));
        //                SetNodeState(it.Key, false, id);
        //            }
        //        }
        //    }
        //}
        #endregion
        public void Init(GameDocument gameDoc)
        {
            m_gameDoc = gameDoc;
            //加载红点更新处理逻辑
            RedNoticeHandler.Init();

            //加载红点树配置
            gameDoc.ResourcesManager.LoadBundle(ProjectStringConfig.BUNDLE_NAME_REDNOTICE_TREE);
            var config = (RedNoticeConfig)gameDoc.ResourcesManager.GetAsset(
                ProjectStringConfig.BUNDLE_NAME_REDNOTICE_TREE,
                Path.GetFileNameWithoutExtension(ProjectStringConfig.NAME_REDNOTICE_CONFIG)
                );

            AllTreeNode = config.AllTreeNode;

            //ResetableNodeConfig = RedNodeResetDataConfig.Parse(PlayerPrefsTool.REDNODE_RESETABLE_CONFIG.GetValue());
        }

        //public void Update()
        //{
        //    if (m_gameDoc == null) return;

        //    if (string.IsNullOrEmpty(m_gameDoc.PlayerManager.PlayerId)) return;

        //    var playerId = m_gameDoc.PlayerManager.PlayerIdInLong;
        //    var serverTime = CommonTools.ServerTime;
        //    foreach (var resetableNode in ResetableNodeConfig.ConfigList)
        //    {
        //        if (resetableNode.PlayerId == playerId)
        //        {
        //            resetableNode.UpdateState(serverTime);
        //            SetNodeState(resetableNode.NodeName, resetableNode.State);
        //        }
        //    }
        //}

        public void Reset()
        {
            foreach (var node in AllTreeNode.Values)
                node.Reset();
        }

        [Serializable]
        public class RedNodeResetDataConfig
        {
            public List<RedNodeResetData> ConfigList = new List<RedNodeResetData>();

            public void SetNodeStateFalse(string nodeName, long playerId, DateTime resetTime)
            {
                foreach (var redNodeData in ConfigList)
                {
                    if (redNodeData.PlayerId == playerId && redNodeData.NodeName == nodeName)
                    {
                        redNodeData.State = false;
                        redNodeData.ResetTime = resetTime;
                        return;
                    }
                }

                ConfigList.Add(new RedNodeResetData
                {
                    NodeName = nodeName,
                    PlayerId = playerId,
                    ResetTime = resetTime,
                    State = false
                });
            }

            public override string ToString()
            {
                return Newtonsoft.Json.JsonConvert.SerializeObject(this);
            }

            public static RedNodeResetDataConfig Parse(string jsonStr)
            {
                RedNodeResetDataConfig res = null;
                try
                {
                    res = Newtonsoft.Json.JsonConvert.DeserializeObject<RedNodeResetDataConfig>(jsonStr);
                }
                finally
                {
                    if (res == null)
                        res = new RedNodeResetDataConfig();
                }

                return res;
            }
        }
        [Serializable]
        public class RedNodeResetData
        {
            public long PlayerId;
            public string NodeName;
            public DateTime ResetTime;
            public bool State;

            public void UpdateState(DateTime dateTimeNow)
            {
                if (State == false)
                {
                    State = ResetTime < dateTimeNow;
                }
            }
        }
    }
}
