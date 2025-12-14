using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GPCommon
{
    public static class UnityUtils
    {
        private static GameObject _tempNode;

        public static GameObject TempNode
        {
            get
            {
                if (_tempNode == null)
                {
                    _tempNode = new GameObject("[TempNode]");
                    _tempNode.transform.position = Vector3.left * 1000;
                    Object.DontDestroyOnLoad(_tempNode);
                }

                return _tempNode;
            }
        }

        public static float FrameDeltaTime => 1f / Application.targetFrameRate;

        public static GameObject ShowIndex(this List<GameObject> list, int index)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var go = list[i];
                if (go != null)
                    go.SetActive(i == index);
            }

            return list[index];
        }

        public static bool IsDestroyed(this MonoBehaviour obj)
        {
            return obj == null || obj.gameObject == null;
        }

        /// <summary>
        /// Actually Destroy is delay to execute, but we can detach immediately.
        /// </summary>
        /// <param name="obj"></param>
        public static void DetachAndDestroy(this GameObject obj)
        {
            obj.transform.SetParent(TempNode.transform, true);
            Object.Destroy(obj);
        }

        /// <summary>
        /// Instantiate a hidden GameObject but make sure Awake() invoked.
        /// </summary>
        public static GameObject InstantiateEnsureAwake(GameObject prefab, Transform parent,
            Action<GameObject> callback = null)
        {
            var instance = Object.Instantiate(prefab, TempNode.transform);
            if (!instance.activeSelf)
            {
                instance.SetActive(true); // Awake() will call.
                callback?.Invoke(instance);
                instance.SetActive(false);
            }
            else
            {
                callback?.Invoke(instance);
            }

            instance.transform.SetParent(parent, false);

            return instance;
        }

        public static void EnableCameraCullMask(this Camera camera, int layer)
        {
            camera.cullingMask |= (1 << layer);
        }

        public static void DisableCameraCullMask(this Camera camera, int layer)
        {
            camera.cullingMask &= ~(1 << layer);
        }

        public static void SetSpriteAndColor(this Image img, Sprite sprite)
        {
            img.sprite = sprite;
            img.color = sprite == null ? Color.black : Color.white;
        }

        /// <summary>
        /// Activates or Deactivates the game object, only if the state is different than the given state.
        /// </summary>
        public static void SetActiveEx(this GameObject go, bool value)
        {
            if (go.activeSelf != value)
            {
                go.SetActive(value);
            }
        }

        public static void DestroyAll(this Transform transform, bool immediate = false)
        {
            foreach (Transform child in transform)
            {
                if (immediate)
                {
                    Object.DestroyImmediate(child.gameObject);
                }
                else
                {
                    Object.Destroy(child.gameObject);
                }
            }
        }

        public static void SetLayerRecursively(this Transform trans, int layer)
        {
            trans.gameObject.layer = layer;
            foreach (Transform child in trans)
            {
                child.SetLayerRecursively(layer);
            }
        }

        public static void SetLayerRecursively(this Transform trans, string layer)
        {
            SetLayerRecursively(trans, LayerMask.NameToLayer(layer));
        }

        public static void Reset(this Transform trans, float scale = 1f)
        {
            trans.localPosition = Vector3.zero;
            trans.localRotation = Quaternion.identity;
            trans.localScale = Vector3.one * scale;
        }
        public static Vector3 ToScreenRatio(this Vector3 v)
        {
            return new Vector3(v.x / Screen.width, v.y / Screen.height, 0);
        }

        /// <summary>
        /// For the sake of that the shader in bundle doesn't fit editor.
        /// (not recommend, select openGL ES on PC in asset bundle mode)
        /// </summary>
        public static void ResetShader(this Object obj)
        {
            var listMat = new List<Material>();

            if (obj is Material)
            {
                var m = obj as Material;

                listMat.Add(m);
            }
            else if (obj is GameObject)
            {
                var go = obj as GameObject;

                var rends = go.GetComponentsInChildren<Renderer>();

                if (null != rends)
                {
                    foreach (var item in rends)
                    {
                        var materialsArr = item.sharedMaterials;

                        foreach (var m in materialsArr)
                            listMat.Add(m);
                    }
                }
            }

            for (var i = 0; i < listMat.Count; i++)
            {
                var m = listMat[i];

                if (null == m)
                    continue;

                var shaderName = m.shader.name;
                var newShader = Shader.Find(shaderName);

                if (newShader != null)
                    m.shader = newShader;
            }
        }
    }
}