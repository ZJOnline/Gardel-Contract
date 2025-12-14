using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary> 无尽成就阶段奖励 </summary>
    public class LLA_StepData
    {
        public int StepID { get; private set; }
        private int NodeCount;

        public LLA_StepData(EndlessAchivementConfig conf)
        {
            StepID = conf.stepid;
            NodeCount = conf.rewardlist.Count;
            for (int i = 0; i < NodeCount; i++)
            {
                int layerCount = conf.startlayer + (i * conf.layergap);
                NodeData node = new NodeData(layerCount, conf.rewardlist[i], StepID, i);
                if (i == NodeCount - 1)
                {
                    FinalNode = node;
                    node.ArtifactId = conf.artifactid;
                }
                else
                    StepNodeList.Add(node);
            }
        }

        /// <summary> 普通阶段节点 </summary>
        public List<NodeData> StepNodeList { get; private set; } = new List<NodeData>();
        /// <summary> 最终阶段节点 </summary>
        public NodeData FinalNode { get; private set; }

        public class NodeData
        {
            public int StepId { get; }
            public int NodeIndex { get; }
            public int LayerCount { get; private set; }
            public List<RewardView> RewardList { get; private set; } = new List<RewardView>();
            public int ArtifactId { get; set; }

            private NodeState m_state;

            public NodeData(int layerCount, int rewardId, int stepId, int nodeIndex)
            {
                StepId = stepId;
                NodeIndex = nodeIndex;
                LayerCount = layerCount;
                var rewardConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][rewardId];
                foreach (var rawData in rewardConf.showreward)
                {
                    RewardList.Add(new RewardView(rawData));
                }
            }

            public NodeState State
            {
                get
                {
                    if (m_state != NodeState.Claimed)
                    {
                        m_state = GameDocument.Instance.EndlessSpireManager.SaveSpireLv < LayerCount ? NodeState.NotClaimable : NodeState.Claimable;
                    }
                    return m_state;
                }
                set
                {
                    if (m_state == value) return;
                    m_state = value;

                    EventManager.Dispatch(HotfixEventId.OnStepNodeStateChanged, this);
                    GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.ENDLESSARCH_LEAF);
                }
            }

            public async ETTask BeginClaim()
            {
                CS_ClaimSpireAchievementReward request = new CS_ClaimSpireAchievementReward { StepId = StepId, NodeIndex = NodeIndex };
                var response = await MessageSendHelper.CsClaimspireachievementreward(request);
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    State = NodeState.Claimed;
                    GameDocument.Instance.EndlessSpireManager.RewardSuccessAction?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode);
                }
            }
        }

        public void Update(EndlessAchiementInfo data)
        {
            if (data.StepId == StepID)
            {
                foreach (var index in data.NodeIndex)
                {
                    if (index == NodeCount - 1)
                        FinalNode.State = NodeState.Claimed;
                    else
                        StepNodeList[index].State = NodeState.Claimed;
                }
            }
        }

        public void ResetState()
        {
            FinalNode.State = NodeState.NotClaimable;
            foreach (var node in StepNodeList)
                node.State = NodeState.NotClaimable;
        }

        public enum NodeState
        {
            /// <summary>
            /// 不能领取
            /// </summary>
            NotClaimable,
            /// <summary>
            /// 能够领取
            /// </summary>
            Claimable,
            /// <summary>
            /// 已领取
            /// </summary>
            Claimed
        }
    }
}
