using GameCore.Layer;
using UnityEngine;

namespace GameCore.Utils
{
    public static class GameObjectUtil
    {
        public static GameObject AddChild(GameObject parent)
        {
            GameObject go = new GameObject();

            if (parent != null)
            {
                Transform t = go.transform;
                t.SetParent(parent.transform);
                t.localPosition = Vector3.zero;
                t.localRotation = Quaternion.identity;
                t.localScale = Vector3.one;
                go.layer = parent.layer;
            }
            return go;
        }
        /// <summary>
        /// 更换父级
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="child"></param>
        public static void AttachChild(GameObject parent, GameObject child)
        {
            if (parent != null && child != null)
            {
                Transform t = child.transform;
                t.SetParent(parent.transform);
                t.localPosition = Vector3.zero;
                t.localRotation = Quaternion.identity;
                t.localScale = Vector3.one;
                if (!GameLayer.CompareLayer(parent, child))
                {
                    GameLayer.SetLayer(child, parent.layer, true);
                }
            }
        }

        public static T TryAddComponent<T>(this GameObject go) where T : Component
        {
            T component = go.GetComponent<T>();
            if (component == null)
            {
                component = go.AddComponent<T>();
            }
            return component;
        }
    }
}

