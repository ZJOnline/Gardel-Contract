using ETModel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;


namespace GameClass.UI
{
    /// <summary>
    /// 轴点必须居中
    /// </summary>
    public class LinkImageText : Text, IPointerClickHandler
    {
        public float MaxWidth = -1;

        public float ImageFactor = 1;

        /// <summary>
        /// 解析完最终的文本
        /// </summary>
        private string m_OutputText;

        /// <summary>
        /// 图片池
        /// </summary>
        protected readonly List<Image> m_ImagesPool = new List<Image>();

        /// <summary>
        /// 图片的最后一个顶点的索引
        /// </summary>
        private readonly List<int> m_ImagesVertexIndex = new List<int>();


        /// <summary>
        /// 超链接信息列表
        /// </summary>
        private readonly List<HrefInfo> m_HrefInfos = new List<HrefInfo>();

        /// <summary>
        /// 文本构造器
        /// </summary>
        protected static readonly StringBuilder s_TextBuilder = new StringBuilder();

        public Action<HrefInfo> OnClickHref;

        public static readonly Regex CommonImageRegex =
            new Regex(@"::(.+?)::", RegexOptions.Singleline);

        /// <summary>
        /// 正则取出所需要的属性
        /// </summary>
        private static readonly Regex s_ImageRegex =
            new Regex(@"<quad name=(.+?) size=(\d*\.?\d+%?)/>", RegexOptions.Singleline);

        /// <summary>
        /// 超链接正则
        /// </summary>
        private static readonly Regex s_HrefRegex =
            new Regex(@"<<([\d]+),([^>]+?),([^>]*?),#([\d\w]+?)>>", RegexOptions.Singleline);

        static Action<Image, string, bool> s_funloadsprite;
        /// <summary>
        /// 加载精灵图片方法
        /// </summary>
        public static Action<Image, string, bool> funLoadSprite
        {
            get
            {
                return s_funloadsprite;
            }
            set
            {
                s_funloadsprite = value;
            }
        }

        /// <summary>
        /// SetVerticesDirty的回调，可用于调整图片锚点
        /// </summary>
        public Action OnUpdateQuadImageCallback;

        /// <summary>
        /// 可用于调整图片位置
        /// </summary>
        public Action OnPopulateMeshCallback;

        private string replace(Match match)
        {
            string emojiCode = match.Groups[1].Value;
            return $"<quad name={emojiCode} size={fontSize * ImageFactor}/>";
        }

        public override void SetVerticesDirty()
        {
            base.SetVerticesDirty();
            UpdateQuadImage();
        }

        protected void UpdateQuadImage()
        {
            m_OutputText = CommonImageRegex.Replace(text, new MatchEvaluator(replace));
            m_OutputText = GetOutputText(m_OutputText);
            m_ImagesVertexIndex.Clear();
            foreach (Match match in s_ImageRegex.Matches(m_OutputText))
            {
                var picIndex = match.Index;
                var endIndex = picIndex * 4 + 3;
                m_ImagesVertexIndex.Add(endIndex);

                m_ImagesPool.RemoveAll(image => image == null);
                if (m_ImagesPool.Count == 0)
                {
                    GetComponentsInChildren<Image>(m_ImagesPool);
                }
                if (m_ImagesVertexIndex.Count > m_ImagesPool.Count)
                {
                    var resources = new DefaultControls.Resources();
                    var go = DefaultControls.CreateImage(resources);
                    go.layer = gameObject.layer;
                    var rt = go.transform as RectTransform;
                    if (rt)
                    {
                        rt.SetParent(rectTransform);
                        rt.localPosition = Vector3.zero;
                        rt.localRotation = Quaternion.identity;
                        rt.localScale = Vector3.one;
                    }
                    m_ImagesPool.Add(go.GetComponent<Image>());
                }

                var spriteName = match.Groups[1].Value;
                var size = float.Parse(match.Groups[2].Value);
                var img = m_ImagesPool[m_ImagesVertexIndex.Count - 1];
                if (img.sprite == null || img.sprite.name != spriteName)
                {
#if UNITY_EDITOR
                    if (Application.isPlaying)
                    {
                        funLoadSprite(img, spriteName, false);
                    }
                    else
                    {
                        img.sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Res/UISprite/Emoji/{spriteName}.png");
                    }
#else
                    funLoadSprite(img,spriteName,false);
#endif
                }
                img.rectTransform.sizeDelta = new Vector2(size, size);
                img.enabled = true;
                //var temp = img.rectTransform.anchoredPosition;
                //temp.y = 0;
                //img.rectTransform.anchoredPosition = temp;
                OnUpdateQuadImageCallback?.Invoke();
            }

            for (var i = m_ImagesVertexIndex.Count; i < m_ImagesPool.Count; i++)
            {
                if (m_ImagesPool[i])
                {
                    m_ImagesPool[i].enabled = false;
                }
            }

        }

        public override float preferredWidth
        {
            get
            {
                var tg = cachedTextGeneratorForLayout;
                var setting = GetGenerationSettings(Vector2.zero);
                var width = tg.GetPreferredWidth(m_OutputText, setting);
                width /= pixelsPerUnit;
                if (MaxWidth < 0) return width;
                else return Mathf.Clamp(width, 0, MaxWidth);
            }
        }

        public override float preferredHeight
        {
            get
            {
                var tg = cachedTextGeneratorForLayout;
                var setting = GetGenerationSettings(new Vector2(GetPixelAdjustedRect().size.x, 0.0f));
                var height = tg.GetPreferredHeight(m_OutputText, setting);
                return height / pixelsPerUnit;
            }
        }

        protected override void OnPopulateMesh(VertexHelper toFill)
        {
            var orignText = m_Text;
            m_Text = m_OutputText;

            base.OnPopulateMesh(toFill);
            m_Text = orignText;

            UIVertex vert = new UIVertex();
            for (var i = 0; i < m_ImagesVertexIndex.Count; i++)
            {
                var endIndex = m_ImagesVertexIndex[i];
                var rt = m_ImagesPool[i].rectTransform;
                var size = rt.sizeDelta;
                if (endIndex < toFill.currentVertCount)
                {
                    toFill.PopulateUIVertex(ref vert, endIndex);
                    rt.anchoredPosition = new Vector2(vert.position.x + size.x / 2, vert.position.y + size.y / 3);

                    // 抹掉左下角的小黑点
                    toFill.PopulateUIVertex(ref vert, endIndex - 3);
                    var pos = vert.position;
                    for (int j = endIndex, m = endIndex - 3; j > m; j--)
                    {
                        toFill.PopulateUIVertex(ref vert, endIndex);
                        vert.position = pos;
                        toFill.SetUIVertex(vert, j);
                    }
                }
            }

            // 处理超链接包围框
            foreach (var hrefInfo in m_HrefInfos)
            {
                hrefInfo.boxes.Clear();
                if (hrefInfo.startIndex >= toFill.currentVertCount)
                {
                    continue;
                }

                // 将超链接里面的文本顶点索引坐标加入到包围框
                toFill.PopulateUIVertex(ref vert, hrefInfo.startIndex);
                var pos = vert.position;
                var bounds = new Bounds(pos, Vector3.zero);
                for (int i = hrefInfo.startIndex, m = hrefInfo.endIndex; i < m; i++)
                {
                    if (i >= toFill.currentVertCount)
                    {
                        break;
                    }

                    toFill.PopulateUIVertex(ref vert, i);
                    pos = vert.position;
                    if (pos.x < bounds.min.x) // 换行重新添加包围框
                    {
                        hrefInfo.boxes.Add(new Rect(bounds.min, bounds.size));
                        bounds = new Bounds(pos, Vector3.zero);
                    }
                    else
                    {
                        bounds.Encapsulate(pos); // 扩展包围框
                    }
                }
                hrefInfo.boxes.Add(new Rect(bounds.min, bounds.size));
            }            

            if(m_ImagesVertexIndex.Count > 0)
            {
                OnPopulateMeshCallback?.Invoke();
            }
        }

        /// <summary>
        /// 获取超链接解析后的最后输出文本
        /// </summary>
        /// <returns></returns>
        protected virtual string GetOutputText(string outputText)
        {
            s_TextBuilder.Length = 0;
            m_HrefInfos.Clear();
            var indexText = 0;
            foreach (Match match in s_HrefRegex.Matches(outputText))
            {
                s_TextBuilder.Append(outputText.Substring(indexText, match.Index - indexText));
                s_TextBuilder.Append($"<color=#{match.Groups[4].Value}>");  // 超链接颜色

                var group = match.Groups[1];
                var hrefInfo = new HrefInfo
                {
                    startIndex = s_TextBuilder.Length * 4, // 超链接里的文本起始顶点索引
                    endIndex = (s_TextBuilder.Length + match.Groups[2].Length - 1) * 4 + 3,
                    id = group.Value,
                    boxes = new List<Rect>(),
                    tip = match.Groups[2].Value,
                    extra = match.Groups[3].Value
                };
                m_HrefInfos.Add(hrefInfo);

                s_TextBuilder.Append(match.Groups[2].Value);
                s_TextBuilder.Append("</color>");
                indexText = match.Index + match.Length;
            }
            s_TextBuilder.Append(outputText.Substring(indexText, outputText.Length - indexText));
            return s_TextBuilder.ToString();
        }

        /// <summary>
        /// 点击事件检测是否点击到超链接文本
        /// </summary>
        /// <param name="eventData"></param>
        public void OnPointerClick(PointerEventData eventData)
        {
            Vector2 lp;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rectTransform, eventData.position, eventData.pressEventCamera, out lp);

            foreach (var hrefInfo in m_HrefInfos)
            {
                var boxes = hrefInfo.boxes;
                for (var i = 0; i < boxes.Count; ++i)
                {
                    if (boxes[i].Contains(lp))
                    {
                        Debug.Log($"href clicked! id={hrefInfo.id} tip={hrefInfo.tip} extra={hrefInfo.extra}");
                        OnClickHref?.Invoke(hrefInfo);
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// 超链接信息类
        /// </summary>
        public struct HrefInfo
        {
            public int startIndex;

            public int endIndex;

            /// <summary> 超链接ID </summary>
            public string id;
            /// <summary> 超链接显示文本 </summary>
            public string tip;
            /// <summary> 超链接额外信息 </summary>
            public string extra;

            public List<Rect> boxes;
        }
    }
}
