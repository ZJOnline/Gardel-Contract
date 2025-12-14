/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/14 19:25:30
* 文件名：ServerRedNode
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 红点类型
    /// </summary>
    public enum SeverRedType
    {
        Normal,
        /// <summary>
        /// 查看后消失类红点
        /// </summary>
        Look,
        /// <summary>
        /// 每次登陆提醒红点
        /// </summary>
        Login
    }
    public class ServerRedNode
    {
        /// <summary>
        /// 红点id
        /// </summary>
        public int Id;
        /// <summary>
        /// 红点类型
        /// </summary>
        public SeverRedType RedType;
        /// <summary>
        /// 是否是子节点
        /// </summary>
        public bool IsLeaf => ChildList == null || ChildList.Count == 0;
        bool m_Value = false;
        public bool Value
        {
            get
            {
                if (IsLeaf)
                {
                    return !GameDocument.Instance.ServerRedManger.HasClientControl(Id) && m_Value;
                }
                else
                {
                    foreach (var item in ChildList)
                    {
                        if (item.Value)
                            return true;
                    }
                    return false;
                }
            }
            set
            {
                if (IsLeaf && m_Value != value)
                {
                    m_Value = value;
                    RefreshAllParentState();
                }
            }
        }
        public void RefreshAllParentState()
        {
            EventManager.Dispatch(EventId.OnServerRedPointUpdate, allParent);
        }
        /// <summary>
        /// 包含自己和父节点到根节点
        /// </summary>
        HashSet<int> allParent = null;

        public ServerRedNode ParentNode { get; private set; }
        public List<ServerRedNode> ChildList { get; private set; } = null;

        public ServerRedNode(ServerRedConfig cfg)
        {
            Id = cfg.id;
            RedType = (SeverRedType)cfg.redtype;
        }
        public ServerRedNode(int id, SeverRedType redType)
        {
            Id = id;
            RedType = redType;
        }
        /// <summary>
        /// 所有父节点设置后，需要调用该函数
        /// </summary>
        public void InitAllParent()
        {
            allParent = new HashSet<int>();
            allParent.Add((int)Id);
            FindAllParent(ref allParent);
        }

        public void Init(ServerRedNode parent)
        {
            ParentNode = parent;
            ParentNode.AddChildNode(this);
        }
        private void AddChildNode(ServerRedNode child)
        {
            if (ChildList == null)
                ChildList = new List<ServerRedNode>();
            ChildList.Add(child);
        }
        public void FindAllParent(ref HashSet<int> list)
        {
            if (ParentNode != null)
            {
                list.Add((int)ParentNode.Id);
                ParentNode.FindAllParent(ref list);
            }
        }
    }
}