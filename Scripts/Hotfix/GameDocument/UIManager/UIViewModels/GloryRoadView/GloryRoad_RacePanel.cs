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
    public partial class GloryRoad_RacePanel : UIControllerBase
    {

        [UIFieldInit("Nodes")]
        public List<ETHotfix.GloryRoad_RacePanel_Node> Nodes;
        [UIFieldInit("lines")]
        public List<ETHotfix.GloryRoad_RacePanel_Line> lines;

        /// <summary>
        /// 数组索引
        /// </summary>
        [UISerializable]
        public int ArrayIndex = 0;
        [UISerializable]
        public EnumScheduleGroup EnumGlory = EnumScheduleGroup.Egrs6432;

        GloryRoadManager manager;
        public List<BinaryTreeNode<GloryRoad_RacePanel_Node>> BinaryTrees = new List<BinaryTreeNode<GloryRoad_RacePanel_Node>>();
        BinaryTreeCollection<GloryRoad_RacePanel_Node> BinaryTreeCollection;
        Dictionary<int, GloryRoad_RacePanel_Node> nodeDic = new Dictionary<int, GloryRoad_RacePanel_Node>();
        List<BinaryTreeNode<int>> NodesByLayerNumber = new List<BinaryTreeNode<int>>();
        int endLayer;
        List<BinaryTreeNode<int>> inoderIdList = new List<BinaryTreeNode<int>>();
        /// <summary>
        /// 自己所在的组号
        /// </summary>
        public int SelfIndex = -1;
        List<BinaryTreeNode<int>> _64NodesByLayerNumber = null;
        //Dictionary<GloryRoad_RacePanel_Node, GameObject> Lines = new Dictionary<GloryRoad_RacePanel_Node, GameObject>();
        public bool HasGroup => NodesByLayerNumber == null ? false : NodesByLayerNumber.Count > 1;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.GloryRoadManager;
            foreach (var item in Nodes)
            {
                var node = new BinaryTreeNode<GloryRoad_RacePanel_Node>(item);
                BinaryTrees.Add(node);
            }
            BinaryTreeCollection = new BinaryTreeCollection<GloryRoad_RacePanel_Node>(BinaryTrees, 4);
            DrawLines();
            var list = manager.StageGroupLayerRange[EnumGlory];
            int startLayer = list[0];
            endLayer = list[1];


            NodesByLayerNumber = manager.TreeCollection.GetNodesByLayerNumber(startLayer);
            if (HasGroup && manager.IsGetTreeData)//只有一组的情况
            {
                UpdateArrayIndex();
            }

        }

        protected override void OnShow()
        {
            manager.GloryRoadBattleUpdate += Manager_GloryRoadBattleUpdate;
            manager.ClaimGloryRoadBattleTreeAction += Manager_ClaimGloryRoadBattleTreeAction;
            if (manager.IsGetTreeData)
            {
                InitSelfGroup();
                UpdateArrayIndex();
            }
        }

        protected override void OnHide()
        {
            manager.GloryRoadBattleUpdate -= Manager_GloryRoadBattleUpdate;
            manager.ClaimGloryRoadBattleTreeAction -= Manager_ClaimGloryRoadBattleTreeAction;
        }


        private void Manager_ClaimGloryRoadBattleTreeAction()
        {
            InitSelfGroup();
            UpdateArrayIndex();
        }
        private void Manager_GloryRoadBattleUpdate()
        {
            UpdateArrayIndex();
        }
        public void InitSelfGroup()
        {
            SelfIndex = -1;
            if (EnumGlory == EnumScheduleGroup.Egrs6432)
            {
                var playerId = GameDocument.Instance.PlayerManager.PlayerId;
                if (manager.NodePlayerDic.ContainsKey(playerId))
                {
                    for (int i = 0; i < NodesByLayerNumber.Count; i++)
                    {
                        NodesByLayerNumber[i].InorderSearch((s) =>
                        {
                            var player = manager.GetNodePlayerInfoByNodeId(s.Data);
                            if (player != null && player.PlayerIdx == playerId)
                            {
                                ArrayIndex = i;
                                SelfIndex = i;
                            }
                        });
                    }
                }
            }
        }
        public void ChangeIndex(int changeValue)
        {
            ArrayIndex += changeValue;
            ArrayIndex = GetIndex(ArrayIndex);
            UpdateArrayIndex();
        }
        public int GetIndex(int index)
        {
            if (index < 0)
            {
                index += NodesByLayerNumber.Count;
            }
            else
            {
                index = index % NodesByLayerNumber.Count;
            }
            return index;
        }
        private void UpdateArrayIndex()
        {
            int index = 0;
            var headNode = NodesByLayerNumber[ArrayIndex];
            inoderIdList.Clear();
            headNode.InorderSearch((s) =>
            {
                inoderIdList.Add(s);
            }, endLayer);
            nodeDic.Clear();
            BinaryTreeCollection.InorderSearch(s =>
            {
                BinaryTreeNode<int> node = inoderIdList[index];
                int id = node.Data;
                int topLayer = 1;
                switch (EnumGlory)
                {
                    case EnumScheduleGroup.Egrs21:
                        topLayer = 1;
                        break;
                    case EnumScheduleGroup.Egrs84:
                        topLayer = 2;
                        break;
                    case EnumScheduleGroup.Egrs6432:
                        topLayer = 4;
                        break;
                }
                s.Data.SetInfo(inoderIdList[index], endLayer, topLayer);
                if (nodeDic.ContainsKey(id))
                {
                    Debug.LogError($"the same Key has already been added.key:{id}");
                }
                else
                {
                    nodeDic.Add(id, s.Data);
                }
                index++;
            });
        }

        public void UpdateView(List<int> ids)
        {
            foreach (var id in ids)
            {
                if (nodeDic.ContainsKey(id))
                    nodeDic[id].NodeChange();
            }
        }



        //List<Vector2> tempPosList = new List<Vector2>();
        //float minError = 0.1f;
        //const string BrightColorFormat = "#ffac28";
        //const string DarkColorFormat = "#6e6e6e";


        private void DrawLines()
        {
            int index = 0;
            BinaryTreeCollection.InorderSearch((s) =>
            {
                if (!s.IsLeaf)
                {
                    var node = s.Data;
                    GloryRoad_RacePanel_Node leftNode = s.LeftTree.Data;//左子节点
                    GloryRoad_RacePanel_Node rightNode = s.RightTree.Data;//右子节点
                    var leftObj = lines[index];
                    index++;
                    var rightObj = lines[index];
                    index++;
                    if (node.gameObject.activeSelf)
                    {
                        node.InitLine(leftObj.gameObject, rightObj.gameObject);
                    }
                }
            });
        }

        //private void DrawNodeLine(GloryRoad_RacePanel_Node targetNode, int index)
        //{
        //    //var targetPos = targetNode.gameObject.transform.position;
        //    //var nodePos = node.gameObject.transform.position;
        //    //tempPosList.Clear();
        //    //if (Mathf.Abs(targetPos.x - nodePos.x) <= minError || Mathf.Abs(targetPos.y - nodePos.y) <= minError)
        //    //{//一条直线
        //    //    tempPosList.Add(nodePos);
        //    //    tempPosList.Add(targetPos);
        //    //}
        //    //else
        //    //{

        //    //    tempPosList.Add(nodePos);
        //    //    tempPosList.Add(new Vector2() { x = nodePos.x, y = targetPos.y });
        //    //    tempPosList.Add(targetPos);
        //    //}
        //    //DrawLineUtils.DrawBrokenLine(tempPosList, lineParent.transform, DarkColorFormat);
        //    //var targetLine = DrawLineUtils.DrawBrokenLine(tempPosList, lineParent.transform, BrightColorFormat).gameObject;
        //    var targetLine = lines[index];
        //    Lines.Add(targetNode, targetLine.gameObject);
        //    targetLine.gameObject.SetActive(false);
        //    //targetLine.gameObject.name = targetLine.gameObject.name + "+" + index.ToString();
        //}

    }
}