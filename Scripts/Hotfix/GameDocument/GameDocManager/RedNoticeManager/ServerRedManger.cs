/* ========================================================================
*  服务器控制的红点逻辑，为了减少登录时向服务器发送协议量
*  红点id规则：
*  从右向左，个位十位表示根节点层级为1，百位层级为2，以此类的推
*  
* 作者：zxl 时间：2021/12/14 14:58:35
* 文件名：ServerRedManger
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
    /// 服务器控制的红点逻辑
    /// </summary>
    public class ServerRedManger : GameDocManagerBase
    {

        Dictionary<int, ServerRedNode> ServerRedNodeDic = new Dictionary<int, ServerRedNode>();
        /// <summary>
        /// 客户端是否能接管服务器红点的条件  key:红点id value 协议id
        /// </summary>
        Dictionary<int, List<int>> RedPoint_MsgIdDic = new Dictionary<int, List<int>>();
        Dictionary<int, List<int>> MsgId_RedPointDic = new Dictionary<int, List<int>>();
        HashSet<int> ReciveMsgsIds = new HashSet<int>();
        HashSet<int> ClientControlRedPoints = new HashSet<int>();
        protected override void OnInit()
        {
            var cfg = GameDoc.ExcelLoader.GetExcelData<ServerRedConfig>();
            HashSet<int> messageIds = new HashSet<int>();
            foreach (ServerRedConfig item in cfg)
            {
                ServerRedNodeDic.Add(item.id, new ServerRedNode(item));
                RedPoint_MsgIdDic.Add(item.id, item.clientctrlmessageid);
                foreach (var id in item.clientctrlmessageid)
                {
                    messageIds.Add(id);
                    if (!MsgId_RedPointDic.ContainsKey(id))
                    {
                        MsgId_RedPointDic.Add(id, new List<int>());
                    }
                    MsgId_RedPointDic[id].Add(item.id);
                }
            }
            foreach (var item in ServerRedNodeDic)
            {
                int parentId = item.Value.Id.GetParentId();
                if (parentId > 0 && ServerRedNodeDic.TryGetValue(parentId, out var parentNode))
                {
                    item.Value.Init(parentNode);
                }
            }
            foreach (var item in ServerRedNodeDic)
            {
                int parentId = item.Value.Id.GetParentId();
                if (parentId > 0 && ServerRedNodeDic.TryGetValue(parentId, out var parentNode))
                {
                    item.Value.Init(parentNode);
                }
            }
            foreach (var item in ServerRedNodeDic)
            {
                if (item.Value.IsLeaf)
                    item.Value.InitAllParent();
            }
            foreach (var id in messageIds)
            {
                MessageDispatcher.AddListener((ushort)id, (o) =>
                {
                    ReciveMsgsIds.Add(id);
                    CheckClientCtrlRedPoint(id);
                });
            }
            EventManager.Regist(HotfixEventId.ReadServerRedPoint, OnReadServerRedPoint);
        }

        private void OnReadServerRedPoint(object obj)
        {
            if (obj is RedPointId id)
            {
                var redPoint = GetServerRedNode(id);
                if (redPoint.IsLeaf && redPoint.RedType == SeverRedType.Look && redPoint.Value)
                    Req_RedPointRead(id);
            }
        }

        private bool IsRedPointReciveAllMsg(int redPointId)
        {
            if (RedPoint_MsgIdDic.TryGetValue(redPointId, out var msgIds))
            {
                foreach (var msgId in msgIds)
                {
                    if (!ReciveMsgsIds.Contains(msgId))
                    {
                        return false;
                    }
                }
            }
            else
            {
                Debug.LogError("配置错误。。。");
                return false;
            }
            return true;
        }

        /// <summary>
        /// 判断客户端是否能控制红点
        /// </summary>
        void CheckClientCtrlRedPoint(int messageId)
        {
            RepeatedField<RedPointId> clientRedPoints = new RepeatedField<RedPointId>();
            if (MsgId_RedPointDic.TryGetValue(messageId, out var redPoints))
            {
                foreach (var redPointId in redPoints)
                {
                    if (!HasClientControl(redPointId))
                    {
                        if (IsRedPointReciveAllMsg(redPointId))
                        {
                            clientRedPoints.Add((RedPointId)redPointId);
                        }
                    }
                }
            }
            if (clientRedPoints.count > 0)
                Req_RedPointClientControl(clientRedPoints);
        }
        public override void Reset()
        {
            ReciveMsgsIds.Clear();
            ClientControlRedPoints.Clear();
        }
        [MessageHandler(MessageId.SC_RedPointAll)]
        public void OnSC_RedPointAll(SC_RedPointAll msg)
        {
            InitAllRedPoint(msg.RedPoint);
        }
        [MessageHandler(MessageId.SC_RedPointOne)]
        public void OnSC_RedPointOne(SC_RedPointOne msg)
        {
            UpdateNodeState(msg.RedPoint);
        }
        public async void Req_RedPointRead(RedPointId id)
        {
            var response = await MessageSendHelper.CsRedpointread(new CS_RedPointRead() { Id = id });
            var node = GetServerRedNode(id);
            if (node != null)
            {
                node.Value = false;
            }
        }
        public async void Req_RedPointClientControl(RepeatedField<RedPointId> idList)
        {
            var response = await MessageSendHelper.CsRedpointclientcontrol(new CS_RedPointClientControl() { RedPointId = idList });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                foreach (var item in idList)
                {
                    ClientControlRedPoints.Add((int)item);
                }
                foreach (var id in idList)
                {
                    var redNode = GetServerRedNode(id);
                    redNode.RefreshAllParentState();
                }

            }
        }

        public void UpdateNodeState(int id, bool value)
        {
            var node = GetServerRedNode(id);
            if (node != null)
            {
                node.Value = value;
            }
        }

        private void UpdateNodeState(RedPointInfo item)
        {
            UpdateNodeState((int)item.Id, item.State == 1);
        }
        void InitAllRedPoint(RepeatedField<RedPointInfo> list)
        {
            foreach (var item in list)
            {
                UpdateNodeState(item);

            }
        }



        private ServerRedNode GetServerRedNode(int id)
        {
            if (ServerRedNodeDic.TryGetValue(id, out var value))
            {
                return value;
            }
            return null;
        }

        public ServerRedNode GetServerRedNode(RedPointId id)
        {
            return GetServerRedNode((int)id);
        }
        /// <summary>
        /// 获得红点状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool GetRedNodeValue(int id)
        {
            var node = GetServerRedNode(id);
            if (node != null)
            {
                return node.Value;
            }
            return false;
        }

        /// <summary>
        /// 是否由客户端控制红点
        /// </summary>
        /// <param name="redPointId"></param>
        /// <returns></returns>
        public bool HasClientControl(int redPointId)
        {
            return ClientControlRedPoints.Contains(redPointId);
        }
    }
}