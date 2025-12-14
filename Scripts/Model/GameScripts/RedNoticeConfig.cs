using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class RedNoticeConfig : ScriptableObject
    {
        [SerializeField]
        public List<RedNoticeTree> TreeList;

        public Dictionary<string, RedNoticeTreeNode> AllTreeNode
        {
            get
            {
                return FixTreeNameDuplicate();
            }
        }

        public Dictionary<string, RedNoticeTreeNode> FixTreeNameDuplicate()
        {
            var res = new Dictionary<string, RedNoticeTreeNode>();
            foreach (var tree in TreeList)
            {
                foreach (RedNoticeTreeNode node in tree.GetAllNodes())
                {
                    int i = 1;
                    var nodeName = node.Name;
                    while (true)
                    {
                        if (res.ContainsKey(node.Name))
                            node.Name = nodeName + i++;
                        else
                        {
                            res.Add(node.Name, node);
                            break;
                        }
                    }
                }
            }

            return res;
        }
    }

    [Serializable]
    public class RedNoticeTree
    {
        [SerializeField]
        public RedNoticeTreeNode RootNode;
        [SerializeField]
        public string TreeName;
        const string RootStr = "Root";

        public RedNoticeTree(string treeName)
        {
            TreeName = treeName;
            RootNode = new RedNoticeTreeNode(RootStr);
        }

        public List<RedNoticeTreeNode> GetAllNodes()
        {
            List<RedNoticeTreeNode> res = new List<RedNoticeTreeNode>();
            AddChildrenNode(ref res, RootNode);

            return res;
        }

        void AddChildrenNode(ref List<RedNoticeTreeNode> list, RedNoticeTreeNode rootNode)
        {
            if (!list.Contains(rootNode))
                list.Add(rootNode);

            foreach (var node in rootNode.Children)
            {
                node.ParentNode = rootNode;
                AddChildrenNode(ref list, node);
            }
        }
    }
    /// <summary>
    /// 红点节点类型
    /// </summary>
    public enum RedNodeType
    {
        /// <summary>
        /// 通用节点
        /// </summary>
        Normal = 0,
        /// <summary>
        /// 实例节点
        /// </summary>
        Ins
    }
    [Serializable]
    public class RedNoticeTreeNode
    {
        [SerializeField]
        public List<RedNoticeTreeNode> Children = new List<RedNoticeTreeNode>();
        [SerializeField]
        public string Name;
        public RedNodeType NodeType;

        public bool IsLeaf => Children.Count == 0;

        [NonSerialized]
        Dictionary<string, RedNoticeTreeNode> m_InstanceNodeDict;
        public Dictionary<string, RedNoticeTreeNode> InstanceNodeDict
        {
            get
            {
                if (m_InstanceNodeDict == null)
                    m_InstanceNodeDict = new Dictionary<string, RedNoticeTreeNode>();

                return m_InstanceNodeDict;
            }

        }
        [NonSerialized]
        public string InstanceId;
        [SerializeField]
        public RedNoticeTreeNode ParentNode;

        [NonSerialized]
        private bool m_hasNotice;
        /// <summary> 指示该节点是否有红点提示 </summary>
        public bool HasNotice
        {
            get
            {
                if (IsLeaf)
                {
                    return m_hasNotice;
                }
                else
                {
                    if (NodeType == RedNodeType.Ins)
                    {
                        if (string.IsNullOrEmpty(InstanceId))
                            return false;
                        foreach (var child in Children)
                        {
                            if (child.InstanceNodeDict.TryGetValue(InstanceId, out var instanceChild))
                            {
                                if (instanceChild.HasNotice)
                                    return true;
                            }
                        }
                    }
                    else
                    {
                        foreach (var child in Children)
                        {
                            if (child.HasNotice)
                                return true;
                            else
                            {
                                foreach (var instanceChild in child.InstanceNodeDict.Values)
                                {
                                    if (instanceChild.HasNotice)
                                        return true;
                                }
                            }
                        }
                    }
                    return false;
                }
            }
            set
            {
                if (IsLeaf && m_hasNotice != value)
                {
                    m_hasNotice = value;
                    if (parentTreeNodes == null) parentTreeNodes = new List<string>();

                    parentTreeNodes.Clear();
                    parentTreeNodes.Add(Name);
                    GetParentTreeNodeName(ref parentTreeNodes);
                    ClientRedPointComp.RaiseRedNodeStateChange(parentTreeNodes, InstanceId);
                }
            }
        }

        [NonSerialized]
        private List<string> parentTreeNodes;
        private void GetParentTreeNodeName(ref List<string> parentTreeNode)
        {
            if (ParentNode == null) return;

            if (!parentTreeNode.Contains(ParentNode.Name))
                parentTreeNode.Add(ParentNode.Name);
            ParentNode.GetParentTreeNodeName(ref parentTreeNode);
        }

        public RedNoticeTreeNode(string name)
        {
            Name = name;
        }
        public void Reset()
        {
            m_InstanceNodeDict = null;
            m_hasNotice = false;
        }
    }
}
