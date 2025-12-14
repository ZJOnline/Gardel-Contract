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
    public partial class GloryRoad_RacePanel_Node : UIControllerBase
    {
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("unplayer")]
        public CImage unplayer;
        [UIFieldInit("recordBtn")]
        public CImage recordBtn_Image;
        [UIFieldInit("recordBtn")]
        public ButtonEx recordBtn_ButtonEx;
        [UIFieldInit("number")]
        public UnityEngine.UI.Text number;
        [UIFieldInit("nickName")]
        public UnityEngine.UI.Text nickName;
        [UIFieldInit("championMark")]
        public CImage championMark;
        [UIFieldInit("SmallNewTitleMark")]
        public ETHotfix.NewTitleMark SmallNewTitleMark;
        [UIFieldInit("playerNode")]
        public UnityEngine.GameObject playerNode;
        [UIFieldInit("lookTeam")]
        public CImage lookTeam_Image;
        [UIFieldInit("lookTeam")]
        public ButtonEx lookTeam_ButtonEx;

        public UnityEngine.GameObject leftLine;
        public UnityEngine.GameObject rightLine;

        int leftNodeWin = 0;
        int rightNodeWin = 0;
        GloryRoadManager manager;
        public BinaryTreeNode<int> node;
        private int maxLvl;
        public bool IsBottom => node.IsLeaf || node.Layer >= maxLvl;
        /// <summary>
        /// 顶部玩家的层级（针对于某个树的如：64-32的8强）
        /// </summary>
        int m_topLayer;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.GloryRoadManager;
            recordBtn_ButtonEx.onClick.Add(OnRecord);
            lookTeam_ButtonEx.onClick.Add(OnLook);
            if (RecordDifferencesSetting.EnableRecord)
            {
                lookTeam_ButtonEx.gameObject.SetActive(false);
                recordBtn_ButtonEx.gameObject.SetActive(true);
            }
            else
            {
                lookTeam_ButtonEx.gameObject.SetActive(true);
                recordBtn_ButtonEx.gameObject.SetActive(false);
            }
        }

        private void OnLook()
        {
            if (manager.NodeMessageDic.ContainsKey(node.Data))
            {
                string title = null;
                var nodeMessage = manager.NodeMessageDic[node.Data];
                if (nodeMessage.Win == 0)
                { //最新阵容
                    title = GameDocument.Instance.StrLib[9235];
                }
                else
                { //历史阵容
                    title = GameDocument.Instance.StrLib[9234];
                }
                manager.ReqClaimGloryRoadNodeTeamRecord(node.Data, (s) => GameDocument.Instance.UIManager.ShowUI<MainLinePassTeam>().SetData(s, title)); ;
            }
        }

        private void OnRecord()
        {
            if (manager.NodeMessageDic.ContainsKey(node.Data))
            {
                var nodeMessage = manager.NodeMessageDic[node.Data];
                if (!string.IsNullOrEmpty(nodeMessage.LinkBattleRecordId))
                {
                    RecordDifferencesSetting.ShowBattleDetailView(long.Parse(nodeMessage.LinkBattleRecordId));
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[9275]);
                }
            }
            else
            {
                Debug.LogError($"NodeMessageDic not contains {node.Data}");
            }
        }

        public void SetInfo(BinaryTreeNode<int> id, int maxLvl, int topLayer)
        {
            this.node = id;
            this.maxLvl = maxLvl;
            m_topLayer = topLayer;
            UpdateView();
        }
        public void InitLine(GameObject leftLine, GameObject rightLine)
        {
            this.leftLine = leftLine;
            this.rightLine = rightLine;
        }
        bool noPlayer => (!(manager.NodeMessageDic.ContainsKey(node.Data) && !string.IsNullOrEmpty(manager.NodeMessageDic[node.Data].PlayerIdx)));
        public void UpdateView()
        {

            //设置线
            if (!IsBottom)
            {
                if (noPlayer)
                {
                    if (leftLine != null)
                        leftLine.gameObject.SetActive(false);
                    if (rightLine != null)
                        rightLine.gameObject.SetActive(false);
                }
                else
                {
                    var leftWin = GetLeftNodeWin();
                    if (leftLine != null)
                        leftLine.gameObject.SetActive(leftWin == 1);//left 胜利
                    if (rightLine != null)
                        rightLine.gameObject.SetActive(leftWin == 2);//left 失败
                }
            }
            if (noPlayer)
            {
                unplayer.gameObject.SetActive(true);
                playerNode.SetActive(false);
                number.text = manager.GetNodeNumberByLayer(node.Layer).ToString();
            }
            else
            {
                var nodeMessage = manager.NodeMessageDic[node.Data];
                var playerIdx = nodeMessage.PlayerIdx;
                var nodePlayer = manager.NodePlayerDic[playerIdx];
                PlayerHeadItem.SetInfo(nodePlayer.AvatarBorder, nodePlayer.Avatar, nodePlayer.AvatarBorderRank, nodePlayer.PlayerIdx);
                if (GameDocument.Instance.PlayerManager.PlayerId == playerIdx)
                {
                    nickName.color = Color.green;
                }
                else
                {
                    nickName.color = Color.white;
                }
                nickName.text = nodePlayer.Name;
                SmallNewTitleMark.SetInfo(nodePlayer.NewTitleId);



                if (node.Layer == m_topLayer)
                {
                    championMark.gameObject.SetActive(true);
                    PlayerHeadItem.ResumeGray();
                }
                else
                {
                    bool isWin = IsWinInCurrentGourp();
                    if (isWin)
                    {
                        PlayerHeadItem.ResumeGray();
                    }
                    else
                    {
                        PlayerHeadItem.SetGray();
                    }
                    championMark.gameObject.SetActive(false);
                }
                unplayer.gameObject.SetActive(false);
                playerNode.gameObject.SetActive(true);
                recordBtn_ButtonEx.gameObject.SetActive(RecordDifferencesSetting.EnableRecord && !node.IsLeaf);

            }

        }
        /// <summary>
        /// 在当前分组是不是胜利
        /// </summary>
        /// <returns></returns>
        bool IsWinInCurrentGourp()
        {
            bool isWin = true;
            if (manager.NodeMessageDic.ContainsKey(node.Data))
            {
                var playerIdx = manager.NodeMessageDic[node.Data].PlayerIdx;
                manager.TreeCollection.InorderSearch((s) =>
                {
                    if (manager.NodeMessageDic.ContainsKey(s.Data))
                    {
                        var nodeMessage = manager.NodeMessageDic[s.Data];
                        var idx = nodeMessage.PlayerIdx;
                        if (idx == playerIdx)
                        {
                            if (s.Layer <= m_topLayer)
                            {
                                isWin = true;
                                return;
                            }
                            if (s.Layer > m_topLayer && nodeMessage.Win == 2)
                            {
                                isWin = false;
                                return;
                            }
                        }
                    }
                });
            }
            return isWin;
        }
        protected override void OnShow()
        {
            if (node != null)
                UpdateView();
        }
        protected override void OnHide()
        {
        }
        float animationTime = 0.5f;
        public async void NodeChange()
        {
            if (noPlayer)
            {
                return;
            }
            if (leftNodeWin == 0)
            {
                if (!IsBottom)
                {
                    var leftWin = GetLeftNodeWin();
                    if (leftWin != 0)
                    { //发生了战斗需要表现动画
                        if (leftWin == 1)
                        {
                            //播放左边的流光特效
                            await animationTime;
                        }
                        else
                        {
                            //播放右边边的流光特效
                            await animationTime;
                        }
                    }
                }
                UpdateView();
            }
            else
            {
                UpdateView();
            }

        }
        public int GetLeftNodeWin()
        {
            int leftId = node.LeftTree.Data;
            int rightId = node.RightTree.Data;
            int leftWin = 0;
            if (!manager.IsGetTreeData)
            {
                return leftWin;
            }
            if (manager.NodeMessageDic.ContainsKey(leftId))
            {
                var leftNode = manager.NodeMessageDic[leftId];
                leftWin = leftNode.Win;
            }
            else if (manager.NodeMessageDic.ContainsKey(rightId))
            {
                var rightNode = manager.NodeMessageDic[rightId];
                if (rightNode.Win == 1)
                {
                    leftWin = 2;
                }
                else if (rightNode.Win == 2)
                {
                    leftWin = 1;
                }
                else
                {
                    leftWin = rightNode.Win;
                }

            }
            else
            {
                bool hasMessageNode = false;
                bool hasPlayeId = false;
                if (manager.NodeMessageDic.ContainsKey(node.Data))
                {
                    hasMessageNode = true;
                    Debug.Log("PlayerId=>" + manager.NodeMessageDic[node.Data].PlayerIdx);
                }
                if (!string.IsNullOrEmpty(manager.NodeMessageDic[node.Data].PlayerIdx))
                {
                    hasPlayeId = true;
                }
                Debug.LogError($"{node.Data}左右子节点未找到玩家信息" + (hasMessageNode ? "有节点" : string.Empty) + (hasPlayeId ? "有playerId" : manager.NodeMessageDic[node.Data].PlayerIdx));
            }
            return leftWin;
        }

    }
}