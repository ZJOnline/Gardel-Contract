using System;

namespace FightLogic_Model.Scripts.Core.Path.AStar
{

    public enum PathNodeState
    {
        None = -1,
        Wakable = 0,
        UnWakable = 1,
    }

    public struct AStarPathNode : IEquatable<AStarPathNode>
    {
        public readonly int ID;
        public readonly int X;
        public readonly int Y;

        //当前点与起始点的距离
        public int G;
        //当前点与目标点的距离
        public int H;
        //总值
        public int F;

#if OpenStaticObstacle
        public byte State;
#endif
        public AStarPathNode(int x, int y)
        {
            X = x;
            Y = y;
            G = 0;
            H = 0;
            F = 0;
            ID = x * 1000 + y;
#if OpenStaticObstacle
            State = 0;
#endif
        }

        public void SetG(int g)
        {
            G = g;
            RefreshF();
        }

        public void SetH(int h)
        {
            H = h;
            RefreshF();
        }

        public void SetGAndH(int g, int h)
        {
            G = g;
            H = h;
            RefreshF();
        }

        private void RefreshF()
        {
            F = G + H;
        }

        public bool Equals(AStarPathNode other)
        {
            return ID == other.ID;
        }

        public override bool Equals(object obj)
        {
            if(obj is AStarPathNode node)
            {
                return Equals(node);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public static bool operator ==(AStarPathNode nodeA, AStarPathNode nodeB)
        {
            return nodeA.ID == nodeB.ID;
        }

        public static bool operator !=(AStarPathNode nodeA, AStarPathNode nodeB)
        {
            return nodeA.ID != nodeB.ID;
        }
    }
}
