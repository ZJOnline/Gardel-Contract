using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using GameClass.UI;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    public enum HelpTipContentType
    {
        None = 0,
        Text = 1,//文本内容
        Image = 2,//图片
        HeaderOne = 3,//一级标题
        HeaderTwo = 4,//二级标题
    }
    public class HelpTipExContent : UIControllerBase,ILoopListItem<int>
    {
        [UIFieldInit("LoopListScrollView")]
        private RectTransform viewportRect;
        [UIFieldInit("LinkImageText")]
        private LinkImageText text;
        [UIFieldInit("TitleText")]
        private LinkImageText titleText;
        [UIFieldInit("LocalImage")]
        private LocalizationImage image;

        private static readonly string prefix = "::common_di_xiaobiaoti::";
        private static readonly string titleOne = "common_di_biaoti";
        private static readonly string titleTwo = "jiesuan_bg_title02";
        private HelpTipContentConfig config;
        public HelpTipContentType type;
        private LinkImageText currentText => this.type == HelpTipContentType.HeaderOne ? this.titleText : this.text;//二级标题没有底图
        private Vector2 iconAnchors = new Vector2(0, 1);
        private RectTransform selfRectTransform;
        private RectTransform SelfRectTranfrorm 
        { 
            get
            {
                if(this.selfRectTransform == null)
                    this.selfRectTransform = this.gameObject.GetComponent<RectTransform>();
                return this.selfRectTransform;
            } 
        }
        private float preferredWidth;

        protected override void OnAwake()
        {
            this.preferredWidth = this.gameObject.GetComponent<RectTransform>().rect.width;
        }

        protected override void OnShow()
        {
            this.text.OnPopulateMeshCallback += SetPrefixIconPositon;
            this.titleText.OnPopulateMeshCallback += SetPrefixIconPositon;
            this.text.OnUpdateQuadImageCallback += SetPrefixIconAnchors;
            this.titleText.OnUpdateQuadImageCallback += SetPrefixIconAnchors;
        }

        protected override void OnHide()
        {
            this.text.OnPopulateMeshCallback -= SetPrefixIconPositon;
            this.titleText.OnPopulateMeshCallback -= SetPrefixIconPositon;
            this.text.OnUpdateQuadImageCallback -= SetPrefixIconAnchors;
            this.titleText.OnUpdateQuadImageCallback -= SetPrefixIconAnchors;
        }

        private void ResetAllContent()
        {
            this.text.gameObject.SetActiveEx(false);
            this.titleText.gameObject.SetActiveEx(false);
            this.image.gameObject.SetActiveEx(false);
        }

        public void SetData(int dataID)
        {
            this.ResetAllContent();
            this.config = GameDocument.Instance.ExcelLoader.GetExcelData<HelpTipContentConfig>()["id"][dataID];
            if (this.config == null) Debug.LogError($"HelpTipContentConfig 表中不存在 id {dataID}");
            switch(this.config.level)
            {
                case 1:
                    this.type = HelpTipContentType.Text;
                    this.text.gameObject.SetActiveEx(true);
                    this.SetText();
                    break;
                case 2:
                    this.type = HelpTipContentType.Image;
                    this.image.gameObject.SetActiveEx(true);
                    this.SetImage(this.config.pictureid);
                    break;
                case 3:
                    this.type = HelpTipContentType.HeaderOne;
                    this.image.gameObject.SetActiveEx(true);
                    this.titleText.gameObject.SetActiveEx(true);
                    this.SetText();
                    this.AddHeaderBG(this.type);
                    break;
                case 4:
                    this.type = HelpTipContentType.HeaderTwo;
                    //二级标题没有底图
                    this.text.gameObject.SetActiveEx(true);
                    this.SetText();
                    //this.AddHeaderBG(this.type);
                    break;
                default:
                    Debug.LogError($"HelpTipContentConfig 表，id {dataID} 存在不支持类型 {this.config.level}");
                    break;
            }

            this.ResizeHeight();
        }

        private void SetText()
        {
            this.currentText.fontSize = this.config.fontsize;
            this.currentText.lineSpacing = this.config.fontinlinespacing;
            this.currentText.text = this.config.prefix == 1 ? prefix + GameDocument.Instance.StrLib[this.config.textcontent] : GameDocument.Instance.StrLib[this.config.textcontent];

            //if(this.config.prefix == 1)
            //{
            //    this.SetPrefixIconPositon();
            //}
            LayoutRebuilder.ForceRebuildLayoutImmediate(this.text.rectTransform);
        }

        private void SetImage(string pictureID)
        {
            this.image.SetSprite(pictureID);
            if(this.config.picturesize != null && this.config.picturesize.Count == 2)
            {
                int width = this.config.picturesize[0];
                int height = this.config.picturesize[1];
                this.image.rectTransform.sizeDelta = new Vector2(width, height);
            }
            else
            {
                this.image.SetNativeSize();

            }
        }

        private void AddHeaderBG(HelpTipContentType type)
        {
            switch(type)
            {
                case HelpTipContentType.HeaderOne:
                    this.SetImage(HelpTipExContent.titleOne);
                    break;
                case HelpTipContentType.HeaderTwo:
                    this.SetImage(HelpTipExContent.titleTwo);
                    break;
            }
            //防止标题底图宽度过长
            this.SetWidthToPreferred(this.image.rectTransform, true);
            this.SetWidthToPreferred(this.currentText.rectTransform, true);
        }


        /// <summary>
        /// 设置高度与子物体最高高度一致
        /// </summary>
        private void ResizeHeight()
        {
            float textHeight = this.currentText.isActiveAndEnabled ? this.currentText.rectTransform.rect.height : 0f;
            float imageHtight = this.image.isActiveAndEnabled ? this.image.rectTransform.rect.height : 0f;
            this.SelfRectTranfrorm.sizeDelta = new Vector2(this.SelfRectTranfrorm.sizeDelta.x, textHeight >= imageHtight ? textHeight + this.config.rowspacint : imageHtight + this.config.rowspacint);
        }
        /// <summary>
        /// 设置宽度，HelpTipExPage会用，适配多页版界面的宽度
        /// </summary>
        /// <param name="width"></param>
        public void ResizeWidth(float width)
        {
            if (width < 0f) return;
            this.preferredWidth = width;

            this.SetWidthToPreferred(this.text.rectTransform);
            this.SetWidthToPreferred(this.titleText.rectTransform);
            this.SetWidthToPreferred(this.image.rectTransform);
            this.SetWidthToPreferred(this.SelfRectTranfrorm);
        }
        /// <summary>
        /// 当宽度大于偏好宽度时，缩小宽度至偏好宽度
        /// </summary>
        /// <param name="rectTransform"></param>
        /// <param name="force">小于偏好宽度时是否强制匹配宽度</param>
        private void SetWidthToPreferred(RectTransform rectTransform, bool force = false)
        {
            if (rectTransform == null || (!force && rectTransform.rect.width <= this.preferredWidth)) return;
            
            rectTransform.sizeDelta = new Vector2(this.preferredWidth, rectTransform.sizeDelta.y);
        }

        /// <summary>
        /// 设置前缀icon锚点
        /// </summary>
        private void SetPrefixIconAnchors()
        {
            RectTransform iconRectTans = this.currentText.rectTransform.GetChild(0) as RectTransform;
            iconRectTans.anchorMin = this.iconAnchors;
            iconRectTans.anchorMax = this.iconAnchors;
            iconRectTans.anchoredPosition = new Vector2(iconRectTans.rect.width / 2, -iconRectTans.rect.height / 2);
        }

        /// <summary>
        /// 设置前缀icon位置
        /// </summary>
        private void SetPrefixIconPositon()
        {
            RectTransform iconRectTans = this.currentText.rectTransform.GetChild(0) as RectTransform;
            //iconRectTans.anchorMin = this.iconAnchors;
            //iconRectTans.anchorMax = this.iconAnchors;
            iconRectTans.anchoredPosition = new Vector2(iconRectTans.rect.width / 2, -iconRectTans.rect.height / 2);
        }

    }
}
