using GameClass.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GameClass;
using ETHotfix.UI;

namespace ETHotfix
{
    /// <summary>
    /// UI控件类基类
    /// <para>由于控件类支持对应多个Prefab,不支持自动生成UIField代码,请自行添加UIFieldInit</para>
    /// </summary>
    public abstract partial class UIControllerBase : UIObject
    {
        private UIControllerSelector m_selector;

        public override EnumViewState UIState
        {
            get
            {
                if (gameObject == null || gameObject.Equals(null))
                    return EnumViewState.Disposed;
                else
                {
                    if (base.UIState == EnumViewState.Disposed)
                        return base.UIState;
                    else
                        return gameObject.activeInHierarchy ? EnumViewState.Shown : EnumViewState.Hidden;
                }
            }
            protected set => base.UIState = value;
        }

        public string BundleName { get; set; }

        public sealed override void Awake(GameObject gameObjectHost)
        {
            base.Awake(gameObjectHost);

            m_selector = gameObjectHost.GetComponent<UIControllerSelector>();
            if (m_selector == null)
            {
                m_selector = gameObjectHost.AddComponent<UIControllerSelector>();
                m_selector.SelectBehandClass = ClassType.FullName;
            }
            m_selector.OnGameObjectEnable = OnGameobjectEnable;
            m_selector.OnGameObjectDisable = OnGameobjectDisable;
            if (m_selector.gameObject.activeInHierarchy)
            {
                OnShow();
            }

            if (this is IHeedCallUI heedcallObject)
                GameDocument.Instance.UIManager.Heedcall.RegistHeedCall(heedcallObject);
        }

        public sealed override void Dispose()
        {
            try
            {
                if (UIState == EnumViewState.Shown)
                    OnDisable();

                base.Dispose();
                if (this is IHeedCallUI heedcallObject)
                    GameDocument.Instance.UIManager.Heedcall.UnReistHeedCall(heedcallObject);
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        public sealed override void Show()
        {
            if (gameObject == null) return;
            gameObject.SetActive(true);
        }

        public sealed override void Hide()
        {
            if (gameObject == null) return;
            gameObject.SetActive(false);
        }

        void OnGameobjectEnable()
        {
            OnShow();
        }

        void OnGameobjectDisable()
        {
            OnDisable();
        }
        /// <summary> 调用Hide后触发或者unity触发ondsiable时调用（底层使用，不暴露给用户） </summary>
        protected sealed override void OnDisable()
        {
            base.OnDisable();
        }
    }
}
