using ETHotfix.UI;
using ETModel;
using GameClass;
using GameClass.UI;
using GPCommon;
using GPPlatform;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.U2D;

namespace ETHotfix
{
    public class UIManager
    {
        public class UIInstanceInfo
        {
            public UIViewModelBase ViewModelInstance;
            public string ViewModelName;
        }

        private bool m_isInited;
        private UIInfoList m_uiList;
        private Dictionary<Type, UIInstanceInfo> m_uiInstances = new Dictionary<Type, UIInstanceInfo>();
        private List<UIInstanceInfo> m_uiInstanceLoadOrderList = new List<UIInstanceInfo>();
        private Transform m_uiRoot;
        private RectTransform m_uiWindowRoot;
        private RectTransform m_uiTopWindowRoot;

        private UIViewModelBase CurrentSequenceUI;
        private bool ExecutingSequenceFunc;
        private Queue<SeqenceShowUIData> ShowUIQueue = new Queue<SeqenceShowUIData>();
        /// <summary> 页面跳转顺序记录 </summary>
        private List<Type> m_navigateQueue = new List<Type>();
        public ResourcesComponent ResourcesComponent { get; private set; }

        private int m_uiInstanceCacheLimitCount = int.MaxValue;
        /// <summary> UI实例缓存最大数量限制 </summary>
        public int UIInstanceCacheLimitCount
        {
            get { return m_uiInstanceCacheLimitCount; }
            private set
            {
                m_uiInstanceCacheLimitCount = value;
                UpdateUIInstanceLimit();
            }
        }

        /// <summary> 当ShowUI接口被调用,并且是一次有效调用时触发 </summary>
        public event Action<UIViewModelBase> OnViewModelShow;

        /// <summary>
        /// 全局启用或禁用UI点击
        /// </summary>
        public bool EnableUI
        {
            get { return m_canvasGroup.blocksRaycasts; }
            set { m_canvasGroup.blocksRaycasts = value; }
        }

        public string GetTopUIViewModelNameInWindowRoot()
        {
            for (int i = m_uiWindowRoot.childCount - 1; i >= 0; i--)
            {
                var go = m_uiWindowRoot.GetChild(i).gameObject;
                if (go.activeSelf)
                {
                    foreach (var uiCollection in m_uiInstances)
                    {
                        var vm = uiCollection.Value;
                        if (vm.ViewModelInstance.gameObject == go)
                        {
                            return uiCollection.Key.Name;
                        }
                    }
                }
            }

            return default;
        }

        /// <summary> Heedcall机制管理类 </summary>
        public HeedcallModule Heedcall { get; private set; }

        private SimpleRaycast m_LoadingMask;

        /// <summary> 刘海白名单 </summary>
        private HashSet<string> m_bangsDeviceModels = new HashSet<string>();

        /// <summary> 管理UI特效创建和销毁 </summary>
        public UIEffectloader UIEffect { get; private set; }
        public Canvas UIRootCanvas { get; private set; }
        public Camera UICamera => UIRootCanvas.worldCamera;
        public ShakeBehaviour WindowShaker { get; private set; }

        private CanvasGroup m_canvasGroup;
        float m_cutoffRange;

        /// <summary> 设置刘海屏左右剪切距离 </summary>
        public float CutoffRange
        {
            get => m_cutoffRange;
            set
            {
                m_cutoffRange = value;
                //set left
                var temp = m_uiWindowRoot.offsetMin;
                temp.x = value;
                m_uiWindowRoot.offsetMin = temp;
                //set right
                temp = m_uiWindowRoot.offsetMax;
                temp.x = -value;
                m_uiWindowRoot.offsetMax = temp;

                temp = m_uiTopWindowRoot.offsetMin;
                temp.x = value;
                m_uiTopWindowRoot.offsetMin = temp;
                //set right
                temp = m_uiTopWindowRoot.offsetMax;
                temp.x = -value;
                m_uiTopWindowRoot.offsetMax = temp;
                ForceStretch.CutOffRange = m_cutoffRange;
            }
        }

        /// <summary>
        /// 设置战斗场景专用UI缓存限制
        /// </summary>
        public void SetUIIsntanceCacheLimitForFight()
        {
            UIInstanceCacheLimitCount = GameDocument.Instance.GameConfig.uiinstancecachelimitfight;
        }

        /// <summary>
        /// 设置默认UI缓存限制
        /// </summary>
        public void SetUiInstanceCacheLimitDefault()
        {
            UIInstanceCacheLimitCount = GameDocument.Instance.GameConfig.uiinstancecachelimitdefault;
        }

        public void CleanUIQueue()
        {
            ShowUIQueue.Clear();
            CurrentSequenceUI = null;
        }

        public void HideAllUI()
        {
            ExecutingSequenceFunc = false;
            InternalHanding = true;
            //ToList，因为Hide方法会触发缓存清理机制，导致m_uiInstances发生变化
            var list = m_uiInstances.Values.ToList();
            for (int i = 0, count = list.Count; i < count; i++)
            {
                var ui = list[i];
                if (!ui.ViewModelInstance.ExpemtHideAll)
                    ui.ViewModelInstance.Hide();
            }
            InternalHanding = false;
        }

        public void PageBack()
        {
            int count = m_navigateQueue.Count;
            if (count > 1)
            {
                var currentPage = m_navigateQueue[count - 1];

                if (m_uiInstances.ContainsKey(currentPage) && m_uiInstances[currentPage].ViewModelInstance.UIState != UIObject.EnumViewState.Hidden)
                {
                    m_uiInstances[currentPage].ViewModelInstance.Hide();
                }
                else
                {
                    _showUI(m_navigateQueue[count - 2]);
                }
            }
        }

        /// <summary> 获取Page导航队列中最后一个Page对象实例 </summary>
        /// <returns></returns>
        public UIViewModelBase GetCurrentPage()
        {
            if (m_navigateQueue.Count == 0) return null;

            var type = m_navigateQueue[m_navigateQueue.Count - 1];
            m_uiInstances.TryGetValue(type, out UIInstanceInfo value);
            return value != null ? value.ViewModelInstance : null;
        }

        public string GetCurrentPageName()
        {
            if (m_navigateQueue.Count == 0) return null;

            var type = m_navigateQueue[m_navigateQueue.Count - 1];
            return type.Name;
        }

        public List<Type> GetPageNavigateQueue()
        {
            return m_navigateQueue;
        }

        public Vector3 ScreenToWorldPos(Vector3 screenPos)
        {
            var canvas = UIRootCanvas;
            var uiCamera = canvas.worldCamera;

            screenPos.x = Mathf.Clamp(screenPos.x, 0, uiCamera.pixelRect.width);
            screenPos.y = Mathf.Clamp(screenPos.y, 0, uiCamera.pixelRect.height);

            RectTransformUtility.ScreenPointToWorldPointInRectangle(
                canvas.transform as RectTransform,
                screenPos,
                uiCamera,
                out Vector3 worldPos
                );

            return worldPos;
        }
        public Vector2 WorldPosToScreen(Vector3 worldPos)
        {
            var canvas = UIRootCanvas;
            var uiCamera = canvas.worldCamera;
            return RectTransformUtility.WorldToScreenPoint(uiCamera, worldPos);
        }

        public bool Init(GameObject uiRoot)
        {
            if (m_isInited) return true;

            SDKManager.WaitAction = (flag) =>
            {
                var view = GetUIViewModel<NetWaitingMask>();
                if (flag)
                {
                    if (view == null || view != null && view.UIState == UIObject.EnumViewState.Hidden)
                    {
                        ShowUI<NetWaitingMask>().ShowMaskTips();
                    }
                    else if (view != null && view.UIState == UIObject.EnumViewState.Shown)
                    {
                        view.ShowMaskTips();
                    }
                }
                else
                {
                    view?.Hide();
                }
            };

            SDKManager.MessageAction = () =>
            {
                GetUIViewModel<NetWaitingMask>()?.Hide();
                SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[3992], SystemMessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                { SDKManager.isWait = false; });
            };


            PlatformInterface.OnApiRequesting = (platformAPI, flag) =>
            {

                if (platformAPI is IShowMask)
                {
                    if (flag)
                    {
                        Debug.Log($"{platformAPI.ToString()}");
                        ShowUI<NetWaitingMask>().ShowMask();
                    }
                    else
                    {
                        GetUIViewModel<NetWaitingMask>()?.Hide();
                    }
                }
            };

            Heedcall = new HeedcallModule();

            //缓存ResourcesComponent
            ResourcesComponent = ETModel.Game.Scene.GetComponent<ResourcesComponent>();
            if (ResourcesComponent == null) return false;


            //加载UI清单
            ResourcesComponent.LoadBundle(ProjectStringConfig.BUNDLE_NAME_UILIST);
            m_uiList = (UIInfoList)ResourcesComponent.GetAsset(
                ProjectStringConfig.BUNDLE_NAME_UILIST,
                Path.GetFileNameWithoutExtension(ProjectStringConfig.UILIST_NAME)
                );

            if (m_uiList == null) return false;

            //初始化UI节点
            m_uiRoot = uiRoot.transform;
            UIRootCanvas = m_uiRoot.GetComponent<Canvas>();
            m_canvasGroup = m_uiRoot.GetComponent<CanvasGroup>();
            m_canvasGroup.blocksRaycasts = true;
            m_uiWindowRoot = new GameObject("[WINDOW]").AddComponent<RectTransform>();
            SetRectTransParentWithStretchRootCanvas(m_uiWindowRoot, m_uiRoot);
            m_uiTopWindowRoot = new GameObject("[TOPWINDOWROOT]").AddComponent<RectTransform>();
            SetRectTransParentWithStretchRootCanvas(m_uiTopWindowRoot, m_uiRoot);
            m_LoadingMask = new GameObject("[LoadingMask]").AddComponent<RectTransform>().gameObject.AddComponent<SimpleRaycast>();
            SetRectTransParentWithStretchRootCanvas(m_LoadingMask.rectTransform, m_uiRoot);
            WindowShaker = m_uiWindowRoot.gameObject.AddComponent<ShakeBehaviour>();

            UIEffect = new UIEffectloader(ResourcesComponent, m_uiRoot);

            GameObject.DontDestroyOnLoad(m_uiRoot.gameObject);

            //SpriteAtlasManager.atlasRequested += SpriteAtlasManager_atlasRequested;

            m_isInited = true;

            //本地化UI组件委托设置
            LocalizationImage.LocaliziedSprite = UISpriteLoader.LocalziedSprite;
            LocalizationText.GetLocalizedString = (strKey) => GameDocument.Instance.StrLib[strKey];
            LocalizationText.GetLocalizedStringRandom = (groupId) =>
            {
                var stringId = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.StringResRandom>()["groupid"][groupId].randomstring.RandomItem();
                return GameDocument.Instance.StrLib[stringId];
            };

            //设置UI实例缓存限制
            UIInstanceCacheLimitCount = GameDocument.Instance.GameConfig.uiinstancecachelimitdefault;

            //初始化刘海设备白名单
            var bangsDevicesConfigs = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.BangsDevicesConfig>();
            foreach (Excel.BangsDevicesConfig item in bangsDevicesConfigs)
                m_bangsDeviceModels.Add(item.devicemodel);

            return true;
        }

        /// <summary> 查询本机设备是否是刘海屏设备 </summary>
        /// <returns></returns>
        public bool IsBangsDevice()
        {
            return m_bangsDeviceModels.Contains(SystemInfo.deviceModel);
        }

        public void RevertUI()
        {
            for (int i = 0, count = m_uiInstanceLoadOrderList.Count; i < count; i++)
            {
                var uiVm = m_uiInstanceLoadOrderList[i];
                if (uiVm.ViewModelInstance is IRevertableUI revertUI)
                    revertUI.RevertUI();
            }
        }

        public void HideNetWaitingMask()
        {
            GetUIViewModel<NetWaitingMask>()?.Hide();
        }

        public void ShowNetWaitingMask()
        {
            ShowUI<NetWaitingMask>().ShowMask();
        }

        public void ShowUI(string viewAssetName)
        {
            var list = m_uiList.UIList;
            for (int i = 0, count = list.Count; i < count; i++)
            {
                var uiInfo = list[i];
                if (uiInfo.ViewAssetName == viewAssetName)
                {
                    var type = Type.GetType(uiInfo.ViewModelClassName);
                    _showUI(type);
                    return;
                }
            }
        }

        private void SpriteAtlasManager_atlasRequested(string atlasName, Action<SpriteAtlas> sprites)
        {
            Debug.Log($"加载{atlasName}所需图集资源....start");
            var atlasBundleName = atlasName + ProjectStringConfig.SUFFIX_UISPRITEATLAS_BUNDLE;
            ResourcesComponent.LoadBundle(atlasBundleName);
            var atlasObj = ResourcesComponent.GetAsset(atlasBundleName, atlasName) as SpriteAtlas;
            Debug.Log($"加载{atlasName}所需图集资源{atlasObj.name}....end");
            sprites(atlasObj);
        }

        public ViewModel ShowUI<ViewModel>() where ViewModel : UIViewModelBase, new()
        {
            if (!m_isInited) return null;

            Type viewModelType = typeof(ViewModel);

            return _showUI(viewModelType) as ViewModel;
        }

        /// <summary> 指定类型UI放入队列中,当上一个UI不处于显示状态时,显示下一个UI </summary>
        /// <typeparam name="ViewModel"></typeparam>
        public void ShowWindowWithSequence<ViewModel>(Action<UIViewModelBase> callback = null) where ViewModel : UIViewModelBase
        {
            var type = typeof(ViewModel);
            //if (GetUIViewInfo(type).ViewType == EnumUIType.Window)
            {
                ShowUIQueue.Enqueue(new SeqenceShowUIData { uiType = type, action = callback });
            }
        }
        /// <summary> 在Window Show队列中加入一个可执行的Func </summary>
        public void AddFunctionToShowUISequence(Func<ETTask> func)
        {
            ShowUIQueue.Enqueue(new SeqenceShowUIData { specialFunc = func });
        }

        private HashSet<Type> m_preloadedBundleDict = new HashSet<Type>();
        /// <summary>
        /// 预加载UIViewModel的AB资源
        /// </summary>
        public async ETTask PreloadUIAssetBundle(string viewModelName)
        {
            var list = m_uiList.UIList;
            for (int i = 0, count = list.Count; i < count; i++)
            {
                var uiInfo = list[i];
                if (uiInfo.ViewAssetName == viewModelName)
                {
                    var type = Type.GetType(uiInfo.ViewModelClassName);
                    await PreloadUIAssetBundle(type);
                    return;
                }
            }
        }
        /// <summary>
        /// 预加载UIViewModel的AB资源
        /// </summary>
        /// <param name="viewModelType"></param>
        public async ETTask PreloadUIAssetBundle(Type viewModelType)
        {
            if (m_preloadedBundleDict.Contains(viewModelType)) return;

            UIViewModelInfo targetUIInfo = GetUIViewInfo(viewModelType);
            if (targetUIInfo != null)
            {
                if (targetUIInfo.ViewAssetBundleName != null && targetUIInfo.ViewAssetName != null)
                {
                    await ResourcesComponent.LoadBundleAsync(targetUIInfo.ViewAssetBundleName);
                    m_preloadedBundleDict.Add(viewModelType);
                }
            }
        }
        /// <summary>
        /// 预初始化VM
        /// </summary>
        /// <param name="vmName"></param>
        public void PreInitVM(string vmName)
        {
            var list = m_uiList.UIList;
            for (int i = 0, count = list.Count; i < count; i++)
            {
                var uiInfo = list[i];
                if (uiInfo.ViewAssetName == vmName)
                {
                    var type = Type.GetType(uiInfo.ViewModelClassName);
                    if (!m_uiInstances.ContainsKey(type))
                    {
                        InitVM(uiInfo.ViewAssetBundleName, uiInfo.ViewAssetName, type, uiInfo.ViewType);
                    }
                    return;
                }
            }
        }
        /// <summary> 当页面显示后触发事件 </summary>
        public event Action<UIViewModelBase> OnPageShow;

        private UIViewModelBase _showUI(Type viewModelType)
        {
            UIViewModelBase viewModel = null;

            if (m_uiInstances.TryGetValue(viewModelType, out UIInstanceInfo uiInfo))
            {
                //当一个界面Show的时候,将该界面在队列中的顺序提高到最后
                viewModel = uiInfo.ViewModelInstance;
                m_uiInstanceLoadOrderList.Remove(uiInfo);
                m_uiInstanceLoadOrderList.Add(uiInfo);
            }
            else
            {
                UIViewModelInfo targetUIInfo = GetUIViewInfo(viewModelType);

                if (targetUIInfo != null)
                {
                    if (targetUIInfo.ViewAssetBundleName != null && targetUIInfo.ViewAssetName != null)
                    {
                        viewModel = InitVM(targetUIInfo.ViewAssetBundleName, targetUIInfo.ViewAssetName, viewModelType, targetUIInfo.ViewType);
                    }
                }
            }
            if (viewModel.UIType == EnumUIType.Window && m_navigateQueue.Count > 0)
            {
                viewModel.BasedPage = m_navigateQueue[m_navigateQueue.Count - 1].Name;
            }
            m_uiInstances[viewModelType].ViewModelInstance.gameObject.transform.SetAsLastSibling();
            viewModel.Show();
            OnViewModelShow?.Invoke(viewModel);

            return viewModel;
        }

        private UIViewModelBase InitVM(string vmBundleName, string vmPrefabName, Type vmType, EnumUIType uiType)
        {
            //ViewModel实例化时判断是否已经预加载过AssetBundle
            if (m_preloadedBundleDict.Contains(vmType))
            {
                //进入实例化流程，从预加载缓存列表中移除
                m_preloadedBundleDict.Remove(vmType);
            }
            else
            {
                if (Defines.DEBUG_UI)
                {
                    ResourcesComponent.LoadUIName = vmPrefabName;
                    Debug.Log($"[UI调试]Start Awake UI <color=#00ff00>{vmPrefabName}</color>");
                }
                ResourcesComponent.LoadBundle(vmBundleName);
            }

            var bundleGO = (GameObject)ResourcesComponent.GetAsset(vmBundleName, vmPrefabName);
            GameObject gameObject = UnityEngine.Object.Instantiate(bundleGO);
            var viewModel = Activator.CreateInstance(vmType) as UIViewModelBase;
            viewModel.UIType = uiType;
            SetRectTransParentWithStretchRootCanvas(gameObject.transform as RectTransform, viewModel.Topmonst ? m_uiTopWindowRoot : m_uiWindowRoot);
            var uiInstanceInfo = new UIInstanceInfo { ViewModelInstance = viewModel, ViewModelName = vmType.Name };
            m_uiInstances.Add(vmType, uiInstanceInfo);
            m_uiInstanceLoadOrderList.Add(uiInstanceInfo);
            _setviewModelUtilFunc(viewModel);

            gameObject.SetActive(false);
            viewModel.Awake(gameObject);

            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.UISetting>()["uiname"][vmType.Name];
            if (config != null)
            {
                viewModel.PermanentUI = config.permanentui;
                viewModel.ExpemtHideAll = config.exempthidewhenloading;
            }

            if (Defines.DEBUG_UI)
            {
                Debug.Log($"[UI调试]End Awake UI <color=#00ff00>{vmPrefabName}</color>");
                ResourcesComponent.LoadUIName = string.Empty;
            }

            return viewModel;
        }

        public void ClearNavagateQueue()
        {
            m_navigateQueue.Clear();
        }

        public void AddNavagateQueue(Type type)
        {
            if (!m_navigateQueue.Contains(type))
            {
                m_navigateQueue.Add(type);
            }
        }

        public void UpdateUIInstanceLimit()
        {
            if (InternalHanding) return;

            try
            {
                var cacheList = m_uiInstanceLoadOrderList.Where(info => !info.ViewModelInstance.PermanentUI && info.ViewModelInstance.UIState == UIObject.EnumViewState.Hidden).ToList();
                var needRemoveCount = cacheList.Count - UIInstanceCacheLimitCount;
                var index = 0;
                InternalHanding = true;
                while (needRemoveCount > 0)
                {
                    var uiInfoNeedRemove = cacheList[index];
                    Debug.Log($"<color=#00ff00>超出UI缓存最大限制:{UIInstanceCacheLimitCount},移除UI实例:[{uiInfoNeedRemove.ViewModelName}]</color>");
                    uiInfoNeedRemove.ViewModelInstance.Dispose();
                    needRemoveCount--;
                    index++;
                }
            }
            finally
            {
                InternalHanding = false;
            }
        }

        /// <summary> 指示Page导航队列是否已经无法后退(队列中只包含一个或以下Page) </summary>
        /// <returns></returns>
        public bool IsLastPage(UIViewModelBase page)
        {
            var index = m_navigateQueue.IndexOf(page.ClassType);
            return index == 0;
        }

        public UIViewModelInfo GetUIViewInfo(Type uiObjectType)
        {
            var targetTypeName = uiObjectType.FullName;

            UIViewModelInfo targetUIInfo = m_uiList.GetUIViewModelInfoByTypeName(targetTypeName);

            return targetUIInfo;
        }

        public void Update()
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            {
                ShowUI<TapEffect>().SetEffect();
            }

            m_LoadingMask.raycastTarget = SceneSwitcher.IsLoading;
            DequeueNextUIToShow();
            _checkWindowShow();
        }

        private void DequeueNextUIToShow()
        {
            if (ExecutingSequenceFunc) return;
            var page = GetCurrentPage();         
            if (page != null)
            {
                if (page is PetFightView) return;
                if (page is MainLineView mainLineView)
                {
                    if (mainLineView.Raycastmask_SimpleRaycast.enabled ||
                 GameDocument.Instance.MainLineManager.MainLineProgressesList.Count > 0 ||
                 GameDocument.Instance.MainLineManager.AllEvents.Count > 0)
                        return;
                }
            }


            if (CurrentSequenceUI == null || CurrentSequenceUI.UIState == UIObject.EnumViewState.Hidden || CurrentSequenceUI.UIState == UIObject.EnumViewState.Disposed)
            {
                if (ShowUIQueue.Count > 0)
                {
                    DoDequeueNextUIToShow();
                }
            }
        }

        //单独提出此异步方法，减少每帧GC
        private async void DoDequeueNextUIToShow()
        {
            if (IsUIViewShowing<LoadingView>())
            {
                return;
            }
            var seqenceInfo = ShowUIQueue.Dequeue();
            if (seqenceInfo.uiType != null)
            {
                CurrentSequenceUI = _showUI(seqenceInfo.uiType);
                seqenceInfo.action?.Invoke(CurrentSequenceUI);
            }
            if (seqenceInfo.specialFunc != null)
            {
                ExecutingSequenceFunc = true;
                await seqenceInfo.specialFunc.Invoke();
                ExecutingSequenceFunc = false;
            }
        }

        public UIControllerInfo GetUIControllerInfo(Type uiObjectType)
        {
            var targetTypeName = uiObjectType.FullName;

            UIControllerInfo targetUIInfo = m_uiList.GetUIControllerInfoByTypeName(targetTypeName);

            return targetUIInfo;
        }

        public UIControllerInfo GetUIControllerInfo(string controllerAsset)
        {
            return m_uiList.GetUIControllerInfoByAssetNameKey(controllerAsset);
        }

        public void DisposeUIBundle(UIObject uiObj)
        {
            var uiType = uiObj.GetType();

            string bundleName = null;
            if (uiObj is UIViewModelBase)
            {
                bundleName = GetUIViewInfo(uiType)?.ViewAssetBundleName;
                if (m_uiInstances.TryGetValue(uiType, out UIInstanceInfo uiInfo))
                {
                    m_uiInstances.Remove(uiType);
                    m_uiInstanceLoadOrderList.Remove(uiInfo);
                }
            }
            else if (uiObj is UIControllerBase uiControll)
                bundleName = uiControll.BundleName;

            if (bundleName != null)
                ResourcesComponent.UnloadBundle(bundleName);
        }

        public bool InternalHanding
        {
            get;
            private set;
        }
        public void DisposeAllUI()
        {
            CurrentSequenceUI = null;
            ExecutingSequenceFunc = false;
            ShowUIQueue.Clear();
            GameDocument.Instance.AudioManager.DisposeSFXGroup();
            InternalHanding = true;
            var list = m_uiInstances.Values.ToList();
            for (int i = 0, count = list.Count; i < count; i++)
            {
                var ui = list[i];
                ui.ViewModelInstance.Dispose();
            }
            InternalHanding = false;

            UICamera.RemoveAllCommandBuffers();
        }
        /// <summary>
        /// ui是否已经在显示中
        /// </summary>
        /// <returns></returns>
        public bool IsUIViewShowing<ViewModel>() where ViewModel : UIViewModelBase, new()
        {
            var uiView = GetUIViewModel<ViewModel>();
            if (uiView != null && uiView.UIState == UIObject.EnumViewState.Shown)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取显示的UI界面
        /// </summary>
        /// <typeparam name="ViewModel"></typeparam>
        /// <returns>不为空:返回显示UI界面实例</returns>
        public ViewModel GetUIViewShowing<ViewModel>() where ViewModel : UIViewModelBase, new()
        {
            var uiView = GetUIViewModel<ViewModel>();
            if (uiView != null && uiView.UIState == UIObject.EnumViewState.Shown)
            {
                return uiView;
            }
            return null;
        }

        public ViewModel GetUIViewModel<ViewModel>() where ViewModel : UIViewModelBase, new()
        {
            Type viewModelType = typeof(ViewModel);
            if (m_uiInstances.TryGetValue(viewModelType, out UIInstanceInfo uiInfo))
                return uiInfo.ViewModelInstance as ViewModel;
            else
                return null;
        }

        public UIViewModelBase GetUIViewModel(string viewModelName)
        {
            for (int i = 0, count = m_uiInstanceLoadOrderList.Count; i < count; i++)
            {
                var uiInfo = m_uiInstanceLoadOrderList[i];
                if (uiInfo.ViewModelName == viewModelName)
                    return uiInfo.ViewModelInstance;
            }

            return null;
        }

        private void _setviewModelUtilFunc(UIViewModelBase viewModel)
        {
            viewModel.SetPageEnable = _setPageEnable;
            viewModel.SetPageShow = _setPageShow;
            viewModel.SetPageHide = _setPageHide;
            viewModel.SetUIActive = _setUIActive;
            viewModel.SetUIDisactive = _setUIDisactive;
            viewModel.RemoveUI = _removeUI;
        }

        UIViewModelInfo _getUIViewInfo<ViewModel>() where ViewModel : UIViewModelBase, new()
        {
            return GetUIViewInfo(typeof(ViewModel));
        }

        /// <summary>
        /// 以填充的方式将一个rect设置到一个父节点中
        /// </summary>
        /// <param name="rect"></param>
        /// <param name="parent"></param>
        public static void SetRectTransParentWithStretchRootCanvas(RectTransform rect, Transform parent)
        {
            rect.SetParent(parent);
            //set Stretch
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition3D = Vector3.zero;
            rect.offsetMax = Vector2.zero;
            rect.offsetMin = Vector2.zero;
            //set localSacle to one
            rect.localScale = Vector3.one;
        }

        public void Reset()
        {
            DisposeAllUI();
        }

        #region UIViewBaseModelUtilFunc
        void _setPageEnable(Type viewModelType)
        {
            _hideDepedencyWindows(viewModelType);
        }

        void _hideDepedencyWindows(Type viewModelType)
        {
            var page = m_uiInstances[viewModelType];
            List<UIInstanceInfo> hideList = new List<UIInstanceInfo>();
            for (int i = 0, count = m_uiInstanceLoadOrderList.Count; i < count; i++)
            {
                var uiInfo = m_uiInstanceLoadOrderList[i];
                if (uiInfo.ViewModelInstance.BasedPage == page.ViewModelName)
                {
                    hideList.Add(uiInfo);
                }
            }
            for (int i = 0, count = hideList.Count; i < count; i++)
            {
                hideList[i].ViewModelInstance.Hide();
            }
        }

        /// <summary> 设置VM对应的Page类型View显示,上一个Page隐藏 </summary>
        void _setPageShow(Type viewModelType)
        {
            var viewModelInstance = m_uiInstances[viewModelType].ViewModelInstance;
            if (InternalHanding)
            {
                viewModelInstance.gameObject.SetActive(true);
                return;
            }

            for (int i = 0, count = m_navigateQueue.Count; i < count; i++)
            {
                var type = m_navigateQueue[i];
                if (type == viewModelType) continue;

                if (m_uiInstances.TryGetValue(type, out UIInstanceInfo uiInstanceInfo))
                {
                    uiInstanceInfo.ViewModelInstance.gameObject.SetActive(false);
                    uiInstanceInfo.ViewModelInstance.SetStateHide();
                }
            }

            if (!m_navigateQueue.Contains(viewModelType))
            {
                //如果前一个Page是IDisnavigatePage,则把该Page移除导航队列
                if (m_navigateQueue.Count > 0)
                {
                    var prePageType = m_navigateQueue[m_navigateQueue.Count - 1];
                    if (GetUIViewInfo(prePageType).IsDisNavigatePage)
                    {
                        m_navigateQueue.Remove(prePageType);
                    }
                }
                m_navigateQueue.Add(viewModelType);
            }
            else
            {
                var targetIndex = m_navigateQueue.IndexOf(viewModelType);
                if (m_navigateQueue.Count > targetIndex + 1)
                    m_navigateQueue.RemoveRange(targetIndex + 1, m_navigateQueue.Count - (targetIndex + 1));
            }

            viewModelInstance.gameObject.SetActive(true);
            OnPageShow?.Invoke(viewModelInstance);

            m_navigateDirty = true;
        }

        bool m_navigateDirty = false;
        private void _checkWindowShow()
        {
            if (!m_navigateDirty) return;

            for (int i = 0, count = m_uiInstanceLoadOrderList.Count; i < count; i++)
            {
                var uiInfo = m_uiInstanceLoadOrderList[i];
                var vm = uiInfo.ViewModelInstance;
                if (vm.UIType == EnumUIType.Window && !vm.Topmonst)
                {
                    vm.CalcWindowShow();
                }
            }

            m_navigateDirty = false;
        }

        /// <summary> 设置VM对应的Page类型View隐藏,上一个Page则自动显示 </summary>
        bool _setPageHide(Type viewModelType)
        {
            if (InternalHanding)
            {
                var willHidePage = m_uiInstances[viewModelType];
                willHidePage.ViewModelInstance.gameObject.SetActive(false);

                return true;
            }

            if (m_navigateQueue.Count >= 2)
            {
                var willHidePage = m_uiInstances[viewModelType];
                willHidePage.ViewModelInstance.gameObject.SetActive(false);
                willHidePage.ViewModelInstance.SetStateHide();

                m_navigateQueue.RemoveAt(m_navigateQueue.Count - 1);

                var preType = m_navigateQueue[m_navigateQueue.Count - 1];
                if (!m_uiInstances.ContainsKey(preType))
                {
                    _showUI(preType);
                }
                else
                {
                    var preUiInstance = m_uiInstances[m_navigateQueue[m_navigateQueue.Count - 1]];
                    preUiInstance.ViewModelInstance.gameObject.SetActive(true);
                    preUiInstance.ViewModelInstance.SetStateShow();

                    OnPageShow?.Invoke(preUiInstance.ViewModelInstance);
                    OnViewModelShow?.Invoke(preUiInstance.ViewModelInstance);
                }

                m_navigateDirty = true;

                return true;
            }

            return false;
        }

        /// <summary> 设置VM对应的View Active True </summary>
        void _setUIActive(Type viewModelType)
        {
            if (m_uiInstances.TryGetValue(viewModelType, out UIInstanceInfo uiInfo))
            {
                uiInfo.ViewModelInstance.gameObject.SetActive(true);
            }
        }

        /// <summary> 设置VM对应的View Active False </summary>
        void _setUIDisactive(Type viewModelType)
        {
            if (m_uiInstances.TryGetValue(viewModelType, out UIInstanceInfo uiInfo))
                uiInfo.ViewModelInstance.gameObject.SetActive(false);
        }

        /// <summary> 释放UI资源,并销毁相关GameObject </summary>
        void _removeUI(Type viewModelType)
        {
            if (m_uiInstances.TryGetValue(viewModelType, out UIInstanceInfo uiInfo))
            {
                m_uiInstances.Remove(viewModelType);
                m_uiInstanceLoadOrderList.Remove(uiInfo);
            }
        }
        #endregion


        private class SeqenceShowUIData
        {
            public Type uiType;
            public Action<UIViewModelBase> action;

            public Func<ETTask> specialFunc;
            public string uniqueId = "shangyetanchuang_";//0
        }
    }
}

