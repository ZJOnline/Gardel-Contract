using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETModel;
using GameClass;
using GameClass.UI;
using GPCommon;
using System;
using System.Collections.Generic;
using UnityEngine;
using static CommonTools;

namespace ETHotfix
{
    /// <summary>
    /// UIViewModel基类
    /// <para>
    /// 注意:子类继承时,必须使用Partial关键字,以配合UI工具添加额外的代码
    /// </para>
    /// </summary>
    public abstract class UIViewModelBase : UIObject
    {
        public EnumUIType UIType { get; set; }

        public delegate bool PageHandleDelBool(Type type);
        public delegate void PageHandleDelVoid(Type type);

        public PageHandleDelVoid SetPageEnable;
        public PageHandleDelVoid SetPageShow;
        public PageHandleDelVoid SetUIActive;
        public PageHandleDelBool SetPageHide;
        public PageHandleDelVoid RemoveUI;
        public PageHandleDelVoid SetUIDisactive;

        private TweenerCore<Vector3, Vector3, VectorOptions> tweenAni;

        /// <summary> 指示该UI是否是常驻UI </summary>
        public bool PermanentUI { get; set; }
        /// <summary> 指示该UI是否在隐藏所有UI的逻辑中被忽略 </summary>
        public bool ExpemtHideAll { get; set; }

        protected ViewMask Mask { get; private set; }
        /// <summary> 标识是否是顶级windows </summary>
        public virtual bool Topmonst => false;

        public virtual BroadcastType broadcastType => BroadcastType.EMS_AllScene;
        public bool IsDisposed { get; private set; }

        Vector3 startScale = new Vector3(0.2f, 0.2f, 0.2f);
        private RectTransform m_visualRoot;
        protected CanvasGroup m_rootCanvas;

        private string m_basedPage;
        /// <summary> 依附Page名称 </summary>
        public virtual string BasedPage
        {
            get => m_basedPage;
            set
            {
                if (m_basedPage == value) return;
                m_basedPage = value;

                CalcWindowShow();
            }
        }

        protected override RectTransform VisualRoot => m_visualRoot;

        public void CalcWindowShow()
        {
            if (UIType == EnumUIType.Page) return;

            if (BasedPage.IsNullOrEmpty()) return;

            if (BasedPage != GameDocument.Instance.UIManager.GetCurrentPageName())
                m_rootCanvas.alpha = 0;
            else
                m_rootCanvas.alpha = 1;
        }

        public sealed override void Awake(GameObject gameObjectHost)
        {
            _createVisualRoot(gameObjectHost);
            _createMask(gameObjectHost);
            base.Awake(gameObjectHost);
            m_rootCanvas = gameObject.AddComponent<CanvasGroup>();
        }

        private void _createVisualRoot(GameObject gameObjectHost)
        {
            List<Transform> allChildrens = new List<Transform>();
            for (int i = 0; i < gameObjectHost.transform.childCount; i++)
                allChildrens.Add(gameObjectHost.transform.GetChild(i));

            GameObject visualRoot = new GameObject("[VisualRoot]");
            m_visualRoot = visualRoot.AddComponent<RectTransform>();
            m_visualRoot.SetParent(gameObjectHost.transform);
            m_visualRoot.localPosition = Vector3.zero;
            m_visualRoot.localScale = Vector3.one;
            m_visualRoot.anchorMin = Vector2.zero;
            m_visualRoot.anchorMax = Vector2.one;
            m_visualRoot.offsetMin = Vector2.zero;
            m_visualRoot.offsetMax = Vector2.zero;

            for (int i = 0, count = allChildrens.Count; i < count; i++)
            {
                var child = allChildrens[i];
                child.SetParent(VisualRoot);
            }
        }

        void _createMask(GameObject gameObjectHost)
        {
            Mask = CreateChildController<ViewMask>(UIControllerBase.AssetList.ViewMask, gameObjectHost.transform);
            var maskRect = Mask.gameObject.transform as RectTransform;
            //set Stretch
            maskRect.anchorMin = Vector2.zero;
            maskRect.anchorMax = Vector2.one;
            maskRect.anchoredPosition3D = Vector3.zero;
            maskRect.offsetMax = Vector2.zero;
            maskRect.offsetMin = Vector2.zero;
            //set localSacle to one
            maskRect.localScale = Vector3.one;
            Mask.gameObject.transform.SetAsFirstSibling();
            Mask.OnMaskClicked += Mask_OnMaskClicked;
        }

        private void Mask_OnMaskClicked()
        {
            OnClickMask();
        }

        /// <summary> 显示UI </summary>
        public sealed override void Show()
        {
            if (UIType == EnumUIType.Page)
                SetPageEnable(ClassType);

            if (UIState == EnumViewState.Shown) return;
            if (UIState == EnumViewState.Hidding)
                OnDisable();

            Mask.gameObject.SetActive(true);
            Mask.EnableRaycast = false;
            UIState = EnumViewState.Shown;
            if (UIType == EnumUIType.Page)
                SetPageShow(ClassType);
            else
            {
                SetUIActive(ClassType);
            }
            OnWillShow();
            Mask.EnableRaycast = true;
            OnShow();
        }

        /// <summary> 隐藏UI </summary>
        public sealed override async void Hide()
        {
            if (UIState == EnumViewState.Disposed)
            {
                Debug.LogWarning($"{this} Hide请求失败,物体已被销毁");
                return;
            }
            if (UIState == EnumViewState.Hidden) return;

            if (Mask.gameObject != null)
                Mask.gameObject.SetActive(false);

            if (UIType == EnumUIType.Page)
            {
                if (!GameDocument.Instance.UIManager.IsLastPage(this))
                {
                    UIState = EnumViewState.Hidding;

                    if (!GameDocument.Instance.UIManager.InternalHanding)
                        await OnWillHide();

                    //关闭流程被取消
                    if (UIState != EnumViewState.Hidding) return;

                    SetPageHide(ClassType);
                }
                else
                {
                    Debug.LogWarning($"{this} Dispose请求失败,限制唯一的Page Hide");
                }
            }
            else
            {
                UIState = EnumViewState.Hidding;
                if (!GameDocument.Instance.UIManager.InternalHanding)
                    await OnWillHide();

                if (UIState != EnumViewState.Hidding) return;

                SetUIDisactive(ClassType);
                UIState = EnumViewState.Hidden;
                OnDisable();
            }

            GameDocument.Instance.UIManager.UpdateUIInstanceLimit();
        }

        protected virtual void OnWillShow()
        {
            if (UIType == EnumUIType.Window)
            {
                tweenAni?.Kill(); tweenAni = null;

                VisualRoot.localScale = startScale;

                tweenAni = ILDotween.To(
                () => VisualRoot.localScale,
                (value) => VisualRoot.localScale = value,
                Vector3.one, ETModel.Game.UIConfig.UIShowTime)
                .SetEase(ETModel.Game.UIConfig.UIShowCurve);
            }
        }

        protected virtual async ETTask OnWillHide()
        {
            if (UIType == EnumUIType.Window)
            {
                tweenAni?.Kill(); tweenAni = null;

                tweenAni = ILDotween.To(
                () => VisualRoot.localScale,
                (value) => VisualRoot.localScale = value,
                new Vector3(0.001f, 0.001f, 0.001f), ETModel.Game.UIConfig.UICloseTime)
                .SetEase(ETModel.Game.UIConfig.UICloseCurve);
                await ETModel.Game.UIConfig.UICloseTime;
                if (VisualRoot != null)
                    VisualRoot.localScale = Vector3.one;
            }
        }

        protected virtual void OnClickMask()
        {
            if (UIType == EnumUIType.Window)
                Hide();
        }

        public sealed override void Dispose()
        {
            try
            {
                tweenAni?.Kill();
                tweenAni = null;

                if (UIType == EnumUIType.Page && UIState == EnumViewState.Shown)
                {
                    SetPageHide(ClassType);
                }

                RemoveUI(ClassType);

                if (UIState != EnumViewState.Hidden)
                    OnDisable();

                base.Dispose();
                IsDisposed = true;
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }


        internal void SetStateShow()
        {
            if (UIState != EnumViewState.Shown)
                UIState = EnumViewState.Shown;

            OnShow();
        }

        internal async void SetStateHide()
        {
            if (UIState == EnumViewState.Hidden) return;

            UIState = EnumViewState.Hidding;
            await OnWillHide();

            if (UIState != EnumViewState.Hidding) return;
            UIState = EnumViewState.Hidden;
            OnDisable();
        }
        /// <summary> 调用Hide后触发（底层使用，不暴露给用户） </summary>
        protected sealed override void OnDisable()
        {
            base.OnDisable();
        }
    }

    /// <summary>
    /// 在热更新dll中声明,热更新dll中的对象才可以正常使用,并且不要在Attribute构造时执行typeof()来获得Type
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class UIFieldInitAttribute : Attribute
    {
        public UIFieldInitAttribute(string rcKey)
        {
            RCKey = rcKey;
        }

        public string RCKey { get; private set; }
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class UISerializableAttribute : Attribute
    {

    }
}

