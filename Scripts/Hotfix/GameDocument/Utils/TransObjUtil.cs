using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using equals = UnityEngine.Object;
namespace ETHotfix
{

    /// <summary>
    /// 主要为了简化书写不加多余代码,以及null的判断
    /// </summary>
    public static class TransObjUtil
    {


        public static void SetItemSprite(this Image tran, int itemId)
        {
            tran.SetSprite((GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Item>()["ID"])[itemId].icon);
        }
        public static void SetSprite(this Transform tran, string spriteName, bool setPerfect = false)
        {
            Image imge = tran.GetComponent<Image>();
            if (imge != null)
                imge.SetSprite(spriteName, setPerfect);
        }
        public static void SetSprite(this GameObject obj, string spriteName, bool setPerfect = false)
        {
            Image imge = obj.GetComponent<Image>();
            if (imge != null)
                imge.SetSprite(spriteName, setPerfect);
        }
        public static void SetText(this Transform tran, string str)
        {
            Text text = tran.GetComponent<Text>();
            if (text != null)
                text.text = str;
        }
        public static void SetText(this GameObject obj, string str)
        {
            Text text = obj.GetComponent<Text>();
            if (text != null)
                text.text = str;
        }
        public static Transform Find(this GameObject go, string child)
        {
            if (go != null)
            {
                return go.transform.Find(child);
            }
            return null;
        }
        public static Image GetImage(this GameObject go)
        {
            if (go != null)
            {
                return go.GetComponent<Image>();
            }
            return null;
        }
        public static Image GetImage(this Transform go)
        {
            if (go != null)
            {
                return go.GetComponent<Image>();
            }
            return null;
        }
        public static Text GetText(this GameObject go)
        {
            if (go != null)
            {
                return go.GetComponent<Text>();
            }
            return null;
        }
        public static Text GetText(this Transform go)
        {
            if (go != null)
            {
                return go.GetComponent<Text>();
            }
            return null;
        }
        public static void SetParent(this GameObject go, Transform tran)
        {
            if (go != null)
            {
                go.transform.SetParent(tran);
            }
        }
        public static void SetParent(this GameObject go, GameObject parent)
        {
            if (parent != null)
                go.SetParent(parent.transform);
        }
        public static GameObject AddInsChild(this GameObject parent, GameObject child)
        {
            Transform parentTrans = null;

            if (parent != null)
            {
                parentTrans = parent.transform;
            }
            return parentTrans.AddInsChild(child);
        }
        public static GameObject AddInsChild(this Transform parent, GameObject child)
        {
            if (child != null)
            {
                GameObject newChild = GameObject.Instantiate(child, parent);
                newChild.SetActive(true);
                return newChild;
            }
            return null;
        }
        public static void DestroyAllChild(this Transform parent)
        {
            foreach (Transform it in parent)
            {
                GameObject.Destroy(it.gameObject);
            }
            parent.DetachChildren();
        }
        public static void Rest(this Transform tran)
        {
            tran.SetRotatoin(0, 0, 0);
            tran.SetLocalPos(0, 0, 0);
            tran.SetScale(1, 1, 1);
        }
        ///// <summary>
        ///// 保留原尺寸放入到父物体下面
        ///// </summary>
        ///// <param name="child"></param>
        ///// <param name="parent"></param>
        //public static void SetParentWithRetain(this Transform child, Transform parent)
        //{

        //    child.SetParent(parent, false);
        //    return;


        //    RectTransform target = child as RectTransform;

        //    var offsetMax = target.offsetMax;
        //    var offsetMin = target.offsetMin;
        //    var anchorMax = target.anchorMax;
        //    var anchorMin = target.anchorMin;
        //    var rotation = target.localRotation;
        //    var pivot = target.pivot;

        //    child.SetParent(parent,false);
        //    target.localScale = Vector2.one;

        //    target.localPosition = Vector2.zero;

        //    target.offsetMax = offsetMax;
        //    target.offsetMin = offsetMin;
        //    target.anchorMax = anchorMax;
        //    target.anchorMin = anchorMin;
        //    target.pivot = pivot;
        //    target.rotation = rotation;
        //}
        public static void SetRotatoin(this Transform transform, float x, float y, float z)
        {
            Vector3 vector = transform.localEulerAngles;
            vector.Set(x, y, z);
            transform.localEulerAngles = vector;
        }
        public static void SetScale(this Transform transform, float x, float y, float z)
        {
            Vector3 vector = transform.localScale;
            vector.Set(x, y, z);
            transform.localScale = vector;
        }
        public static void SetLocalPos(this Transform transform, float x, float y, float z)
        {
            Vector3 vector = transform.localPosition;
            vector.Set(x, y, z);
            transform.localPosition = vector;
        }
        public static void SetLocalPosX(this Transform transform, float number)
        {
            transform.localPosition = transform.localPosition.SetX(number);
        }
        public static void SetLocalPosY(this Transform transform, float number)
        {
            transform.localPosition = transform.localPosition.SetY(number);
        }
        public static void SetLocalPosZ(this Transform transform, float number)
        {
            transform.localPosition = transform.localPosition.SetZ(number);
        }
        public static void SetWorldPos(this Transform transform, float x, float y, float z)
        {
            Vector3 pos = transform.position;
            pos.Set(x, y, z);
            transform.position = pos;
        }
        public static void SetPosX(this Transform transform, float number)
        {
            transform.position = transform.position.SetX(number);
        }
        public static void SetPosY(this Transform transform, float number)
        {
            transform.position = transform.position.SetY(number);
        }
        public static void SetPosZ(this Transform transform, float number)
        {
            transform.position = transform.position.SetZ(number);
        }
        public static Vector3 SetX(this Vector3 vector, float number)
        {
            vector.Set(number, vector.y, vector.z);
            return vector;
        }
        public static Vector3 SetY(this Vector3 vector, float number)
        {
            vector.Set(vector.x, number, vector.z);
            return vector;
        }
        public static Vector3 SetZ(this Vector3 vector, float number)
        {
            vector.Set(vector.x, vector.y, number);
            return vector;
        }

        /// <summary>
        ///  移动父节点使参考点移动到某个位置
        /// </summary>
        /// <param name="parentChangePoint">参考点的父节点也是实际改变的点</param>
        /// <param name="referencePoint">参考点</param>
        /// <param name="worldPos">参考点移动到的世界坐标</param>
        /// <returns></returns>
        public static Vector3 ParentMoveByChildWorldPos(this Transform parentChangePoint, Transform referencePoint, Vector3 worldPos)
        {
            return parentChangePoint.transform.localPosition + referencePoint.InverseTransformPoint(worldPos);
        }

        public static Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        /// <summary>
        /// 移动父物体使参考点到屏幕中心
        /// </summary>
        /// <param name="parentChangePoint"></param>
        /// <param name="referencePoint"></param>
        /// <returns></returns>
        public static Vector3 ParentMoveByChildScreenCenter(this Transform parentChangePoint, Transform referencePoint)
        {
            return ParentMoveByChildWorldPos(parentChangePoint, referencePoint, GameDocument.Instance.UIManager.ScreenToWorldPos(screenCenter));
        }


        public static string ToString(this double number, int length)
        {
            return number.ToString($"F{length}");
        }
        /// <summary>
        /// 取小数后几位的字符串
        /// </summary>
        /// <param name="number"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string ToString(this float number, int length)
        {
            return number.ToString($"F{length}");
        }

        public static string ToFloat2Str(this float number)
        {
            return ((int)(number * PropertyUtil.Hundred) / PropertyUtil.Hundred).ToString("f2");
        }
        public static string ToFloat2Str(this double number)
        {
            return ((int)(number * PropertyUtil.Hundred) / PropertyUtil.Hundred).ToString("f2");
        }
        public static string ToFloat2Str(this int number)
        {
            return ((int)(number * PropertyUtil.Hundred) / PropertyUtil.Hundred).ToString("f2");
        }
        /// <summary>
        /// 最大到小点两位
        /// </summary>
        /// <param name="number"></param>
        /// <returns></returns>
        public static string ToAutoFloat2Str(this float number)
        {
            return ((int)(number * PropertyUtil.Hundred) / PropertyUtil.Hundred).ToString();
        }
        public static string ToAutoFloat2Str(this double number)
        {
            return ((int)(number * PropertyUtil.Hundred) / PropertyUtil.Hundred).ToString();
        }
        public static string ToAutoFloat2Str(this int number)
        {
            return ((int)(number * PropertyUtil.Hundred) / PropertyUtil.Hundred).ToString();
        }
        /// <summary>
        /// 取小数后1位的字符串
        /// </summary>
        /// <param name="number"></param>
        /// <param name="length"></param>
        /// <returns></returns>
        public static string ToAutoFloat1Str(this float number)
        {
            return ((int)(number * PropertyUtil.Ten) / PropertyUtil.Ten).ToString();
        }
        public static string ToAutoDouble1Str(this double number)
        {
            return ((int)(number * PropertyUtil.Ten) / PropertyUtil.Ten).ToString();
        }

        public static string ToIntStr(this float number)
        {
            return ((int)number).ToString();
        }
        public static string ToIntStr(this double number)
        {
            return ((int)number).ToString();
        }
        public static void RelevanceView(this HoldTouchButton button, Func<object, UIViewModelBase> func)
        {
            button.CleanListener();
            button.TouchAction += (isTouch) =>
            {
                if (isTouch)
                {
                    button.parameter1 = func?.Invoke(button.parameter);
                }
                else
                {
                    if (button.parameter1 != null)
                    {
                        UIViewModelBase view = (UIViewModelBase)button.parameter1;
                        view.Hide();
                        button.parameter1 = null;
                    }
                }
            };
        }
        public static void SetRectTransHeightSize(this RectTransform rectTransform, float height)
        {
            Vector2 size = rectTransform.sizeDelta;
            size.Set(rectTransform.sizeDelta.x, height);
            rectTransform.sizeDelta = size;
        }
        public static void SetRectTransWidthSize(this RectTransform rectTransform, float width)
        {
            Vector2 size = rectTransform.sizeDelta;
            size.Set(width, rectTransform.sizeDelta.y);
            rectTransform.sizeDelta = size;
        }

        static List<string> nodePath = new List<string>();
        /// <summary>
        /// 根据层级获得node的路径名
        /// </summary>
        /// <param name="go"></param>
        /// <returns></returns>
        public static string GetGameOjectNodeName(this GameObject go, GameObject rootObj = null)
        {
            nodePath.Clear();
            GetTransformName(go.transform, rootObj);
            string path = string.Empty;
            for (int i = 0; i < nodePath.Count; i++)
            {
                if (i == nodePath.Count - 1)
                {
                    path += nodePath[i];
                }
                else
                    path += nodePath[i] + "/";
            }
            if (string.IsNullOrEmpty(path))
            {
                path = "self";
            }
            return path;
        }
        static void GetTransformName(Transform go, GameObject rootObj)
        {
            if (go == null || go.gameObject == rootObj)
            {
                if (go != null && go.gameObject == rootObj)
                {
                    nodePath.Add(go.name);
                }
                return;
            }
            GetTransformName(go.parent, rootObj);
            nodePath.Add(go.name);
        }
        public static bool IsGameObjectNullOrDisable(GameObject go)
        {
            return IsGameObjectNull(go) ? true : !go.activeInHierarchy;
        }
        public static bool IsGameObjectNull(GameObject go)
        {
            return go == null || go.Equals(null);
        }

        public static bool IsComponentNull(UnityEngine.Component component)
        {
            return component == null || component.Equals(null) || IsGameObjectNull(component.gameObject);
        }

        public static bool IsUIObjectDispose(UIObject uiObject)
        {
            return uiObject == null || uiObject.UIState == UIObject.EnumViewState.Disposed || IsGameObjectNull(uiObject.gameObject);
        }


        /// <summary>
        /// 保持rectTrans在viewTrans里面
        /// </summary>
        /// <param name="viewTrans"></param>
        /// <param name="rectTrans"></param>
        public static void FixPositionInView(RectTransform viewTrans, RectTransform rectTrans)
        {
            Rect viewRect = viewTrans.rect;
            Vector2 minRect = viewRect.min;
            Vector2 maxRect = viewRect.max;

            Rect rectRect = rectTrans.rect;
            Vector2 rectPivot = rectTrans.pivot;
            minRect.x += rectRect.width * rectPivot.x;
            maxRect.x += rectRect.width * (rectPivot.x - 1);
            minRect.y += rectRect.height * rectPivot.y;
            maxRect.y += rectRect.height * (rectPivot.y - 1);

            var temp = rectTrans.anchoredPosition;
            temp.x = Mathf.Clamp(temp.x, minRect.x, maxRect.x);
            temp.y = Mathf.Clamp(temp.y, minRect.y, maxRect.y);
            rectTrans.anchoredPosition = temp;
        }
    }
}
