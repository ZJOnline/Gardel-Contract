using UnityEngine;

namespace GameCore.Layer
{
    public class GameLayer
    {
        #region 系统自带
        public const string Default = "Default";
        public const string TransparentFX = "TransparentFX";
        public const string IgnoreRaycast = "Ignore Raycast";
        public const string Water = "Water";
        public const string UI = "UI";
        #endregion 系统自带

        #region 战斗
        public const string FightMap = "FightMap";
        public const string FightEffect = "FightEffect";
        public const string FightSpineModel = "FightSpineModel";
        #endregion

        #region 其他
        public const string Hidden = "Hidden";
        #endregion

        public static int GetLayerMask(params string[] args)
        {
            int value = 0;
            for (int i = 0; i < args.Length; ++i)
            {
                value += (1 << GetLayer(args[i]));
            }
            return value;
        }

        public static int GetLayer(string layerName)
        {
            return LayerMask.NameToLayer(layerName);
        }

        public static string GetLayerName(int layer)
        {
            return LayerMask.LayerToName(layer);
        }

        public static void SetLayer(GameObject go, int layer, bool isRecursively = false)
        {
            go.layer = layer;
            if (isRecursively)
            {
                Transform trans = go.transform;
                for (int i = 0; i < trans.childCount; i++)
                {
                    SetLayer(trans.GetChild(i).gameObject, layer, true);
                }
            }
        }

        public static void SetLayer(GameObject go, string layerName, bool isRecursively = false)
        {
            go.layer = LayerMask.NameToLayer(layerName);
            if (isRecursively)
            {
                Transform trans = go.transform;
                for (int i = 0; i < trans.childCount; i++)
                {
                    SetLayer(trans.GetChild(i).gameObject, layerName, true);
                }
            }
        }

        public static bool CompareLayer(GameObject go, int layer)
        {
            return go.layer == layer;
        }

        public static bool CompareLayer(GameObject go, string layerName)
        {
            return go.layer == LayerMask.NameToLayer(layerName);
        }

        public static bool CompareLayer(GameObject goA, GameObject goB)
        {
            return goA.layer == goB.layer;
        }
    }
}
