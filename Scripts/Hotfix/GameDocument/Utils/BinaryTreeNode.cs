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
    /// 二叉树集合
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BinaryTreeCollection<T>
    {
        private List<BinaryTreeNode<T>> treeNodes;
        /// <summary>
        /// 按层分布
        /// </summary>
        private Dictionary<int, List<BinaryTreeNode<T>>> layerNodes = new Dictionary<int, List<BinaryTreeNode<T>>>();
        private BinaryTreeNode<T> head;

        public BinaryTreeNode<T> Head { get => head; }

        public BinaryTreeCollection(List<BinaryTreeNode<T>> treeNodes, int maxLayer)
        {
            InitBinaryTreeByLayer(maxLayer, treeNodes);
        }
        /// <summary>
        /// 根据字典构造二叉树
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="endLineCount">最后一行的数量</param>
        /// <param name="treeNodes"></param>
        private void InitBinaryTreeByEndLineCount(int endLineCount, List<BinaryTreeNode<T>> treeNodes)
        {
            int maxLayer = (int)Mathf.Log(endLineCount, 2) + 1;
            InitBinaryTreeByLayer(maxLayer, treeNodes);
        }
        private void InitBinaryTreeByLayer(int maxLayer, List<BinaryTreeNode<T>> treeNodes)
        {
            this.treeNodes = treeNodes;
            if (treeNodes.Count > 0)
            {
                head = treeNodes[0];
            }
            int index = 0;
            List<BinaryTreeNode<T>> nextLayerNodes = new List<BinaryTreeNode<T>>();//下一层点数
            List<BinaryTreeNode<T>> currentLayerNodes = new List<BinaryTreeNode<T>>();//当前层点数

            for (int layer = 1; layer <= maxLayer; layer++)//一层层布置
            {
                currentLayerNodes.Clear();
                int currentLineCount = (int)Mathf.Pow(2, layer - 1f);
                if (nextLayerNodes.Count > 0)
                {
                    foreach (var node in nextLayerNodes)
                    {
                        node.Layer = layer;
                        currentLayerNodes.Add(node);
                        if (!layerNodes.ContainsKey(layer))
                        {
                            layerNodes.Add(layer, new List<BinaryTreeNode<T>>());
                        }
                        layerNodes[layer].Add(node);
                    }
                }
                else
                {
                    for (int i = 0; i < currentLineCount; i++)//当层点
                    {
                        int key = index + i;
                        if (treeNodes.Count > key)
                        {
                            BinaryTreeNode<T> node = treeNodes[key];
                            currentLayerNodes.Add(node);
                            node.Layer = layer;
                            if (!layerNodes.ContainsKey(layer))
                            {
                                layerNodes.Add(layer, new List<BinaryTreeNode<T>>());
                            }
                            layerNodes[layer].Add(node);
                        }
                    }
                }
                nextLayerNodes.Clear();
                if (layer < maxLayer)
                {
                    int nextLineCount = (int)Mathf.Pow(2, layer);
                    for (int i = 0; i < nextLineCount; i++)//下一层点
                    {
                        int key = index + currentLineCount + i;
                        if (treeNodes.Count > key)
                        {
                            BinaryTreeNode<T> node = treeNodes[key];
                            nextLayerNodes.Add(node);
                        }
                    }
                }
                index += currentLineCount;
                if (nextLayerNodes.Count > 0)
                {
                    for (int i = 0; i < currentLayerNodes.Count; i++)
                    {
                        if (nextLayerNodes.Count > i * 2)
                        {
                            currentLayerNodes[i].LeftTree = nextLayerNodes[i * 2];
                        }
                        if (nextLayerNodes.Count > (i * 2 + 1))
                        {
                            currentLayerNodes[i].RightTree = nextLayerNodes[i * 2 + 1];
                        }
                    }
                }
            }
        }
        public List<BinaryTreeNode<T>> GetNodesByLayerNumber(int layer)
        {
            if (layerNodes.ContainsKey(layer))
            {
                return layerNodes[layer];
            }
            return null;
        }
        public void InorderSearch(System.Action<BinaryTreeNode<T>> onfinsh, int endLayer = -1)
        {
            if (head != null)
            {
                head.InorderSearch(onfinsh, endLayer);
            }
        }
    }
    /// <summary>
    /// 二叉树节点
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BinaryTreeNode<T>
    {
        public BinaryTreeNode<T> LeftTree;
        public BinaryTreeNode<T> RightTree;
        public T Data;
        public int Layer;
        public BinaryTreeNode(T data, int layer)
        {
            Data = data;
            Layer = layer;
        }
        public BinaryTreeNode(T data)
        {
            Data = data;
        }
        public BinaryTreeNode()
        {
        }
        /// <summary>
        /// 中序遍历到endlayer层结束
        /// </summary>
        /// <param name="onfinsh"></param>
        /// <param name="endLayer">终点层级-1表示到达子节点</param>
        public void InorderSearch(System.Action<BinaryTreeNode<T>> onfinsh, int endLayer = -1)
        {
            if (endLayer > 0)
            {
                if (LeftTree?.Layer <= endLayer)
                {
                    LeftTree?.InorderSearch(onfinsh, endLayer);
                }
                if (Layer <= endLayer)
                    onfinsh?.Invoke(this);
                if (RightTree?.Layer <= endLayer)
                {
                    RightTree?.InorderSearch(onfinsh, endLayer);
                }
            }
            else
            {
                LeftTree?.InorderSearch(onfinsh, endLayer);
                onfinsh?.Invoke(this);
                RightTree?.InorderSearch(onfinsh, endLayer);
            }

        }
        public bool IsLeaf
        {
            get => LeftTree == null && RightTree == null;
        }
    }
}