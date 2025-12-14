using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public struct LineData
    {
        public Vector3 StartPos;
        public Vector3 EndPos;
        public int Index;
        public int LineIndex;
    }
    public class DrawLineUtils
    {
        ///// <summary>
        ///// 绘制折线
        ///// </summary>
        ///// <param name="posList"></param>
        ///// <param name="parent"></param>
        ///// <param name="spriteName"></param>
        ///// <param name="lineWidth"></param>
        ///// <param name="type"></param>
        ///// <param name="colorFormat"></param>
        ///// <returns></returns>
        //public static RectTransform DrawBrokenLine(List<Vector2> posList, Transform parent, string colorFormat = null, string spriteName = null, float lineWidth = 4f, Image.Type type = Image.Type.Simple)
        //{
        //    if (posList.Count <= 1)
        //    {
        //        Debug.LogError("绘制点少于两个");
        //        return null;
        //    }
        //    if (posList.Count == 2)
        //    {
        //        Vector2 startPos = posList[0];
        //        Vector2 endPos = posList[1];
        //        var target = DrawLine(startPos, endPos, parent, colorFormat, spriteName, lineWidth, type);
        //        return target;
        //    }
        //    var line = new GameObject("BrokenLine");
        //    line.AddComponent<RectTransform>();
        //    RectTransform go = line.GetComponent<RectTransform>();
        //    go.transform.parent = parent;
        //    go.transform.Rest();
        //    go.sizeDelta = Vector2.zero;
        //    Vector3 pos = parent.InverseTransformPoint(posList[0]);
        //    go.transform.localPosition = new Vector3(pos.x, pos.y, 0);
        //    float halfSize = lineWidth / GameDocument.Instance.UIManager.UIRootCanvas.referencePixelsPerUnit / 2f;
        //    for (int i = 0; i < posList.Count; i++)
        //    {
        //        if (i < posList.Count - 1)
        //        {
        //            Vector2 startPos = posList[i];
        //            Vector2 endPos = posList[i + 1];
        //            if (i + 1 < posList.Count - 1)
        //            {
        //                if (startPos.x == endPos.x)//抵满
        //                {
        //                    if (startPos.y - endPos.y < 0)
        //                    {

        //                        endPos.y += halfSize;
        //                    }
        //                    else
        //                    {
        //                        endPos.y -= halfSize;
        //                    }
        //                }
        //                if (startPos.y == endPos.y)//抵满
        //                {
        //                    if (startPos.x - endPos.x < 0)
        //                    {
        //                        endPos.x += halfSize;
        //                    }
        //                    else
        //                    {
        //                        endPos.x -= halfSize;
        //                    }
        //                }
        //            }
        //            DrawLine(startPos, endPos, go, colorFormat, spriteName, lineWidth, type);
        //        }
        //    }
        //    return go;
        //}
        /// <summary>
        /// 绘制直线
        /// </summary>
        /// <param name="startWorldPos"></param>
        /// <param name="endWorldPos"></param>
        /// <param name="parent"></param>
        /// <param name="spriteName"></param>
        /// <param name="lineWidth"></param>
        /// <param name="type"></param>
        /// <param name="colorFormat"></param>
        /// <returns></returns>
        public static RectTransform DrawLine(Vector2 startWorldPos, Vector2 endWorldPos, Transform parent, string colorFormat = null, string spriteName = null, float lineWidth = 4f, Image.Type type = Image.Type.Simple)
        {
            Vector3 startPos = parent.InverseTransformPoint(startWorldPos);
            Vector3 endPos = parent.InverseTransformPoint(endWorldPos);

            var go = new GameObject();
            Image image = go.AddComponent<Image>();
            image.type = type;
            go.name = "line";
            go.transform.parent = parent;
            go.transform.Rest();
            RectTransform rectTransform = image.GetComponent<RectTransform>();
            rectTransform.pivot = new Vector2(0.5f, 1);
            rectTransform.sizeDelta = new Vector2(lineWidth, Vector2.Distance(startPos, endPos));
            rectTransform.localPosition = startPos.SetZ(0);
            float angle = Vector2.SignedAngle(Vector2.down, endPos - startPos);
            go.transform.localRotation = Quaternion.Euler(0, 0, angle);
            image.SetSprite(string.IsNullOrEmpty(spriteName) ? UISpriteLoader.Common._blank : spriteName);
            if (!string.IsNullOrEmpty(colorFormat))
            {
                image.color = colorFormat.ToColor();
            }
            return rectTransform;
        }
        const string line = "line";
        public static RectTransform DrawLineByPrefab(Vector2 startWorldPos, Vector2 endWorldPos, Transform parent, GameObject go)
        {
            Vector3 startPos = parent.InverseTransformPoint(startWorldPos);
            Vector3 endPos = parent.InverseTransformPoint(endWorldPos);

            go.name = line;
            go.transform.SetParent(parent, false);
            RectTransform rectTransform = go.GetComponent<RectTransform>();
            rectTransform.pivot = new Vector2(0, 0.5f);
            rectTransform.sizeDelta = new Vector2(Vector2.Distance(startPos, endPos), rectTransform.sizeDelta.y);

            rectTransform.localPosition = startPos.SetZ(0);
            float angle = Vector2.SignedAngle(Vector2.right, endPos - startPos);
            go.transform.localRotation = Quaternion.Euler(0, 0, angle);
            return rectTransform;
        }

    }
}