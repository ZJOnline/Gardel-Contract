using System;
namespace GameClass
{
    public enum MistPathNodeState
    {
        None = -1,
        Wakable = 0,
        UnWakable = 1,
    }

    public struct MistAStarPathNode : IEquatable<MistAStarPathNode>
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

        public byte State;

        public MistAStarPathNode(int x, int y)
        {
            X = x;
            Y = y;
            G = 0;
            H = 0;
            F = 0;
            ID = x * 1000 + y;
            State = 0;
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

        public bool Equals(MistAStarPathNode other)
        {
            return ID == other.ID;
        }

        public override bool Equals(object obj)
        {
            if (obj is MistAStarPathNode node)
            {
                return Equals(node);
            }
            return false;
        }

        public override int GetHashCode()
        {
            return ID;
        }

        public static bool operator ==(MistAStarPathNode nodeA, MistAStarPathNode nodeB)
        {
            return nodeA.ID == nodeB.ID;
        }

        public static bool operator !=(MistAStarPathNode nodeA, MistAStarPathNode nodeB)
        {
            return nodeA.ID != nodeB.ID;
        }
    }
}