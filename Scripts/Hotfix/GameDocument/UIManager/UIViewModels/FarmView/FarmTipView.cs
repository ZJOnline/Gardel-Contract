using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("FarmTipView", EnumUIType.Window)]
    public partial class FarmTipView : UIViewModelBase, IUIUpdator
    {
        public enum FramTipType
        {
            TEXTONLY,
            AWARDS,
            TEXTWITHTITLE,
        }
        RectTransform mRect;
        RectTransform rect_TextOnly;
        RectTransform rect_Awards;
        RectTransform rect_TextWithTitle;

        public override bool Topmonst => true;

        /// <summary>
        /// 类型TEXTONLY 对应传参:(Vector3 screenPos, string tip)
        /// 类型AWARDS 对应传参:(Vector3 screenPos, string title, List<FarmMineAwardInfo> datalist)
        /// 类型TEXTWITHTITLE 对应传参:(Vector3 screenPos, string title, string tip)
        /// </summary>
        public static void Invoke(FramTipType type, params object[] datas)
        {
            Vector3 pos = (Vector3)datas[0];
            switch (type)
            {
                case FramTipType.TEXTONLY:
                    {
                        GameDocument.Instance.UIManager.ShowUI<FarmTipView>().ShowTips_TextOnly(pos, (string)datas[1]);
                    }
                    break;
                case FramTipType.AWARDS:
                    {
                        GameDocument.Instance.UIManager.ShowUI<FarmTipView>().ShowTips_Awards(pos, (string)datas[1], (List<FarmMineAwardInfo>)datas[2]);
                    }
                    break;
                case FramTipType.TEXTWITHTITLE:
                    {
                        GameDocument.Instance.UIManager.ShowUI<FarmTipView>().ShowTips_TextWithTitle(pos, (string)datas[1], (string)datas[1]);
                    }
                    break;
            }
        }
        protected override void OnAwake()
        {
            Mask.EnableRaycast = false;
            Mask.Visible = false;
            mRect = gameObject.transform as RectTransform;
            rect_TextOnly = Element_TextOnly.transform as RectTransform;
            rect_Awards = Element_Awards.transform as RectTransform;
            rect_TextWithTitle = Element_TextWithTitle.transform as RectTransform;
            ETWTBtnOK_ButtonEx.onClick.Add(Hide);
            EABtnOK_ButtonEx.onClick.Add(Hide);
        }

        public async void ShowTips_TextOnly(Vector3 pos, string tip)
        {
            popupFrame = Time.frameCount;
            Element_TextOnly.gameObject.SetActive(true);
            ETOText_LocalizationTextEx.text = tip;
            await Awaiters.NextFrame;
            ETOText_ContentSizeFitter.SetLayoutHorizontal();
            Debug.Log(ETOText_LocalizationTextEx.rectTransform.rect);
            rect_TextOnly.sizeDelta = new Vector2(ETOText_LocalizationTextEx.rectTransform.rect.width + 30, ETOText_LocalizationTextEx.rectTransform.rect.height + 30);
            SetPosAndAutoAnchor(pos, rect_TextOnly);
            Element_Awards.gameObject.SetActive(false);
            Element_TextWithTitle.gameObject.SetActive(false);
        }

        public void ShowTips_Awards(Vector3 pos, string title, List<FarmMineAwardInfo> datalist)
        {
            popupFrame = Time.frameCount;
            EATitle_LocalizationTextEx.text = title;
            EAHLaytou_UIControlPool.UpdateList<FarmMineAwardInfo, FarmAwardItem>(datalist);
            SetPosAndAutoAnchor(pos, rect_Awards);
            Element_TextOnly.gameObject.SetActive(false);
            Element_Awards.gameObject.SetActive(true);
            Element_TextWithTitle.gameObject.SetActive(false);
        }

        public void ShowTips_TextWithTitle(Vector3 pos, string title, string tip)
        {
            popupFrame = Time.frameCount;
            ETWTTitle_LocalizationTextEx.text = title;
            ETWTTip_Text.text = tip;
            SetPosAndAutoAnchor(pos, rect_TextWithTitle);
            Element_TextOnly.gameObject.SetActive(false);
            Element_Awards.gameObject.SetActive(false);
            Element_TextWithTitle.gameObject.SetActive(true);
        }

        private void SetPosAndAutoAnchor(Vector3 pos, RectTransform rect)
        {
            Vector3 screenPos = GameDocument.Instance.UIManager.WorldPosToScreen(pos);
            if (screenPos.x >= 0 && screenPos.x + rect.rect.width <= mRect.rect.width 
                && screenPos.y >= rect.rect.height && screenPos.y <= mRect.rect.height)
            {
                //左上通过
                SetAnchor(TextAnchor.UpperLeft, rect);
                rect.position = pos;
            }
            else if (screenPos.x - rect.rect.width >= 0 && screenPos.x < mRect.rect.width
                && screenPos.y >= rect.rect.height && screenPos.y <= mRect.rect.height)
            {
                //右上通过
                SetAnchor(TextAnchor.UpperRight, rect);
                rect.position = pos;
            }
            else if (screenPos.x >= 0 && screenPos.x + rect.rect.width <= mRect.rect.width
                && screenPos.y >= 0 && screenPos.y + rect.rect.height <= mRect.rect.height)
            {
                //左下通过
                SetAnchor(TextAnchor.LowerLeft, rect);
                rect.position = pos;
            }
            else if (screenPos.x - rect.rect.width >= 0 && screenPos.x < mRect.rect.width
                && screenPos.y >= 0 && screenPos.y + rect.rect.height <= mRect.rect.height)
            {
                //右下通过
                SetAnchor(TextAnchor.LowerRight, rect);
                rect.position = pos;
            }
            else
            {
                Debug.Log("???????");
            }
        }

        private void SetAnchor(TextAnchor anchor, RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            switch (anchor)
            {
                case TextAnchor.UpperLeft:
                    rect.pivot = new Vector2(0, 1);
                    break;
                case TextAnchor.UpperRight:
                    rect.pivot = new Vector2(1, 1);
                    break;
                case TextAnchor.LowerLeft:
                    rect.pivot = new Vector2(0, 0);
                    break;
                case TextAnchor.LowerRight:
                    rect.pivot = new Vector2(1, 0);
                    break;
            }
        }

        private int popupFrame;
        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0))
                {
                    Hide();
                }
            }
        }
    }
}
