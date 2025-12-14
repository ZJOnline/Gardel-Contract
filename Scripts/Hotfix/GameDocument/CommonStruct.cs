//using UnityEngine;
//using System.Collections;

//public struct Vector2Int
//{
//    public int x;
//    public int y;

//    public Vector2Int(int item1, int item2)
//    {
//        this.x = item1;
//        this.y = item2;
//    }
//    public override bool Equals(object obj)
//    {
//        if (obj is Vector2Int other)
//        {
//            return other.x == x && other.y == y;
//        }

//        return false;
//    }
//    public override int GetHashCode()
//    {
//        return x.GetHashCode() ^ y.GetHashCode();
//    }
//}
//public struct Vector3Int
//{   
//    public int x;
//    public int y;
//    public int z;

//    public Vector3Int(int item1, int item2, int item3)
//    {
        
//        this.x = item1;
//        this.y = item2;
//        this.z = item3;
//    }
//    public override bool Equals(object obj)
//    {
//        if (obj is Vector3Int other)
//        {
//            return other.x == x && other.y == y && other.z == z;
//        }

//        return false;
//    }
//    public override int GetHashCode()
//    {
//        return x.GetHashCode() ^ y.GetHashCode() ^ z.GetHashCode();
//    }
//}