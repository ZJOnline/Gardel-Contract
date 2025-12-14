using ETModel;
using GameClass;
using GameClass.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using GPCommon;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    public abstract class UIObject
    {
        public static readonly Type UIObjectType = typeof(UIObject);
        public static readonly Type ListType = typeof(List<>);

        /// <summary> UI所属的UnityEngine.GameObject对象实例 </summary>
        public GameObject gameObject { get; private set; }
        public virtual EnumViewState UIState { get; protected set; }

        protected virtual RectTransform VisualRoot => gameObject.transform as RectTransform;

        public Type ClassType { get; private set; }

        private ReferenceCollector m_rc;
        private Dictionary<UIObject, GameObject> childrenUIList = new Dictionary<UIObject, GameObject>();
        private UIManager UIManager { get { return GameDocument.Instance.UIManager; } }

        public Dictionary<UIObject, GameObject> ChildrenUIList { get => childrenUIList; set => childrenUIList = value; }

        public virtual void Awake(GameObject gameObjectHost)
        {
            ClassType = GetType();
            gameObject = gameObjectHost;
            m_rc = gameObject.GetComponent<ReferenceCollector>();

            _initUpdateLogic();
            _initControllerSelector(gameObject.transform);
            _initCustomAttribute();

            OnAwake();
        }

        private void _initCustomAttribute()
        {
            var selector = gameObject.GetComponent<UIControllerSelector>();

            var fields = ClassType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            for (int i = 0, fieldsCount = fields.Length; i < fieldsCount; i++)
            {
                var field = fields[i];
                var atts = field.GetCustomAttributes(true);
                for (int j = 0, attCount = atts.Length; j < attCount; j++)
                {
                    var att = atts[j];
                    if (att is UIFieldInitAttribute ufiAtt)
                    {
                        _setUIInitField(ufiAtt, field);
                    }
                    else if (att is UISerializableAttribute usAtt)
                    {
                        _setUIserial(selector, field);
                    }
                }
            }
        }

        private void _initUpdateLogic()
        {
            if (this is IUIUpdator uiUpdator)
            {
                var updater = gameObject.GetComponent<UIUpdater>();
                if (updater == null) updater = gameObject.AddComponent<UIUpdater>();
                updater.UpdateAction += uiUpdator.OnUpdate;
            }
            if (this is IUILateUpdator uiLateUpdator)
            {
                var updater = gameObject.GetComponent<UIUpdater>();
                if (updater == null) updater = gameObject.AddComponent<UIUpdater>();
                updater.LateUpdateAction += uiLateUpdator.OnLateUpdate;
            }
        }



        private void _setUIInitField(UIFieldInitAttribute uiatt, FieldInfo field)
        {
            if (field.FieldType.Name == ListType.Name)
            {
                var type = field.FieldType.GetGenericArguments()[0];
                var values = _getUIElement(type, uiatt.RCKey, out List<GameObject> goList);
                if (values == null)
                {
                    Debug.LogWarning($"未找到名为{uiatt.RCKey}对应的List<Gameobject>");
                    return;
                }
                var listInstance = Activator.CreateInstance(field.FieldType);
                MethodInfo addMethod = field.FieldType.GetMethod("Add");
                for (int i = 0, count = values.Count; i < values.Count; i++)
                {
                    var value = values[i];
                    addMethod.Invoke(listInstance, new object[] { value });
                }
                field.SetValue(this, listInstance);
            }
            else
            {
                var value = _getUIElement(field.FieldType, uiatt.RCKey, out GameObject go);
                field.SetValue(this, value);
            }
        }

        private void _setUIserial(UIControllerSelector selector, FieldInfo field)
        {
            var paramList = selector.UIConfigParam;
            int count = paramList.Count;
            for (int i = 0; i < count; i++)
            {
                var param = paramList[i];
                if (param.Name == field.Name)
                {
                    if (field.FieldType == UIControllerSelector.INT_TYPE)
                        field.SetValue(this, param.IntValue);
                    else if (field.FieldType == UIControllerSelector.LONG_TYPE)
                        field.SetValue(this, param.LongValue);
                    else if (field.FieldType == UIControllerSelector.FLOAT_TYPE)
                        field.SetValue(this, param.FloatValue);
                    else if (field.FieldType == UIControllerSelector.DOUBLE_TYPE)
                        field.SetValue(this, param.DoubleValue);
                    else if (field.FieldType == UIControllerSelector.STR_TYPE)
                        field.SetValue(this, param.StrValue);
                    else if (field.FieldType == UIControllerSelector.BOOL_TYPE)
                        field.SetValue(this, param.BoolValue);
                    else if (field.FieldType.IsSubclassOf(UIControllerSelector.ENUM_TYPE))
                    {
                        field.SetValue(this, param.IntValue);
                    }
                }
            }
        }

        public Coroutine StartCoroutine(IEnumerator routin)
        {
            if (m_rc != null) return m_rc.StartCoroutine(routin);
            else return null;
        }

        public void StopCoroutine(Coroutine routin)
        {
            if (m_rc != null) m_rc.StopCoroutine(routin);
        }

        public void StopAllCoroutines()
        {
            if (m_rc != null) m_rc.StopAllCoroutines();
        }

        private void _initControllerSelector(Transform rootTrans)
        {
            for (int i = 0; i < rootTrans.childCount; i++)
            {
                var child = rootTrans.GetChild(i);
                var selector = child.GetComponent<UIControllerSelector>();
                //使用递归的方式,获取下一级所有挂载有Selector脚本的节点,创建UIObject对象
                //但不再深入挂有Selector脚本的节点的子节点
                if (selector != null)
                {
                    var type = Type.GetType(selector.SelectBehandClass);
                    AddMissingController(selector, type);
                }
                else
                {
                    _initControllerSelector(child.transform);
                }
            }
        }

        /// <summary>
        /// 获取Prefab上预设的UI元素(通过prefab上的脚本ReferenceCollector)
        /// </summary>
        /// <typeparam name="T">UI脚本类型</typeparam>
        /// <param name="key">ReferenceCollector脚本上定义的key</param>
        /// <returns></returns>
        public T GetUIElement<T>(string key) where T : UnityEngine.Object
        {
            if (m_rc == null) return null;

            var go = m_rc.Get<GameObject>(key);
            if (go != null)
            {
                if (go is T goT) return goT;
                else
                    return go.GetComponent<T>();
            }
            else
            {
                return null;
            }
        }

        /// <summary> 创建一个UI特效 </summary>
        /// <param name="effectName">可以从UIEffectloader类中的静态资源字段中获取资源清单</param>
        /// <returns></returns>
        protected UIEffectObject CreateUIEffect(string effectName, Transform parent)
        {
            var effectGo = UIManager.UIEffect.GetUIEffect(effectName, parent);
            if (effectGo == null)
                return null;

            var effectObj = AddMissingController<UIEffectObject>(effectGo);
            effectObj.Init();
            return effectObj;
        }

        /// <summary>
        /// 播放一个UI特效,并且在指定的时间后释放
        /// </summary>
        /// <param name="playTime">播放时长(秒)</param>
        protected async void PlayUIEffect(string effectName, Transform parent, float playTime)
        {
            var effect = CreateUIEffect(effectName, parent);
            await playTime;
            ReleaseUIEffect(effect);
        }

        /// <summary>
        /// 释放UI特效资源
        /// </summary>
        /// <param name="uiEffect"></param>
        protected void ReleaseUIEffect(UIEffectObject uiEffect)
        {
            if (uiEffect != null)
            {
                UIManager.UIEffect.ReleaseUIEffect(uiEffect.gameObject);
                childrenUIList.Remove(uiEffect);
            }
        }

        /// <summary>
        /// 创建一个UIControllerBase类型的对象,此对象创建成功后,
        /// 将作为当前对象的子节点,当前对象Dispose后,创建的对象也会被Dispose
        /// </summary>
        /// <typeparam name="Controller"></typeparam>
        /// <param name="controllerAssetName"></param>
        /// <param name="parent"></param>
        /// <returns></returns>
        protected Controller CreateChildController<Controller>(string controllerAssetName, Transform parent = null)
            where Controller : UIControllerBase, new()
        {
            var info = UIManager.GetUIControllerInfo(controllerAssetName);
            if (info != null)
            {
                if (parent == null)
                    parent = VisualRoot;

                var assetName = controllerAssetName;
                var assetBundleName = info.UIControllerAssetBundleName;
                var className = info.UIControllerClassName;
                UIManager.ResourcesComponent.LoadBundle(assetBundleName);
                var prefabObj = UIManager.ResourcesComponent.GetAsset(assetBundleName, assetName) as GameObject;
                prefabObj = UnityEngine.Object.Instantiate(prefabObj, parent);
                prefabObj.transform.localScale = Vector3.one;
                prefabObj.transform.localPosition = Vector3.zero;
                var classType = typeof(Controller);
                if (classType.FullName == className)
                {
                    //prefabObj.transform.SetParent(parent);
                    var selector = prefabObj.GetComponent<UIControllerSelector>();
                    if (selector == null)
                        selector = prefabObj.AddComponent<UIControllerSelector>();

                    selector.SelectBehandClass = className;

                    var controllerObj = Activator.CreateInstance<Controller>();
                    childrenUIList.Add(controllerObj, prefabObj);
                    controllerObj.Awake(prefabObj);
                    controllerObj.BundleName = assetBundleName;

                    return controllerObj;
                }
                else
                {
                    Debug.LogError($"控件[{controllerAssetName}]的关联类型为[{className}],与[{classType.FullName}不匹配]");
                }
            }

            return default;
        }

        protected UIControllerBase CreateChildController(string controllerAssetName, Transform parent = null)
        {
            var info = UIManager.GetUIControllerInfo(controllerAssetName);
            if (info != null)
            {
                if (parent == null)
                    parent = VisualRoot;

                var assetName = controllerAssetName;
                var assetBundleName = info.UIControllerAssetBundleName;
                var className = info.UIControllerClassName;
                UIManager.ResourcesComponent.LoadBundle(assetBundleName);
                var prefabObj = UIManager.ResourcesComponent.GetAsset(assetBundleName, assetName) as GameObject;
                prefabObj = UnityEngine.Object.Instantiate(prefabObj, parent);
                prefabObj.transform.localScale = Vector3.one;
                prefabObj.transform.localPosition = Vector3.zero;
                //prefabObj.transform.SetParent(parent);
                var selector = prefabObj.GetComponent<UIControllerSelector>();
                if (selector == null)
                    selector = prefabObj.AddComponent<UIControllerSelector>();

                selector.SelectBehandClass = className;
                var controllerType = Type.GetType(selector.SelectBehandClass);
                if (controllerType != null)
                {
                    var controllerObj = Activator.CreateInstance(controllerType) as UIControllerBase;
                    childrenUIList.Add(controllerObj, prefabObj);
                    controllerObj.Awake(prefabObj);
                    controllerObj.BundleName = assetBundleName;
                    return controllerObj;
                }

            }

            return default;
        }

        protected async ETTask<UIControllerBase> CreateChildControllerAsyn(string controllerAssetName, Transform parent = null)
        {

            var info = UIManager.GetUIControllerInfo(controllerAssetName);
            if (info != null)
            {

                if (parent == null)
                    parent = VisualRoot;
                var assetName = controllerAssetName;
                var assetBundleName = info.UIControllerAssetBundleName;
                var className = info.UIControllerClassName;

                await UIManager.ResourcesComponent.LoadBundleAsync(assetBundleName);

                if (gameObject == null)
                {
                    UIManager.ResourcesComponent.UnloadBundle(assetBundleName);

                    return default;
                }

                var prefabObj = UIManager.ResourcesComponent.GetAsset(assetBundleName, assetName) as GameObject;

                prefabObj = UnityEngine.Object.Instantiate(prefabObj, parent);
                prefabObj.transform.localScale = Vector3.one;
                prefabObj.transform.localPosition = Vector3.zero;
                //prefabObj.transform.SetParent(parent);
                var selector = prefabObj.GetComponent<UIControllerSelector>();
                if (selector == null)
                    selector = prefabObj.AddComponent<UIControllerSelector>();

                selector.SelectBehandClass = className;
                var controllerType = Type.GetType(selector.SelectBehandClass);
                if (controllerType != null)
                {
                    var controllerObj = Activator.CreateInstance(controllerType) as UIControllerBase;
                    childrenUIList.Add(controllerObj, prefabObj);
                    controllerObj.Awake(prefabObj);
                    controllerObj.BundleName = assetBundleName;
                    return controllerObj;
                }

            }

            return default;
        }

        protected void DisposeChildController<Controller>(Controller controller) where Controller : UIControllerBase, new()
        {
            RemoveChild(controller);
            controller.Dispose();
        }

        public Controller AddMissingController<Controller>(GameObject go) where Controller : UIControllerBase, new()
        {
            foreach (var pair in childrenUIList)
            {
                if (pair.Value == go)
                    return pair.Key as Controller;
            }

            var controllerObj = Activator.CreateInstance<Controller>();
            childrenUIList.Add(controllerObj, go);
            controllerObj.Awake(go);
            return controllerObj;
        }

        public bool RemoveChild(UIControllerBase controller)
        {
            return childrenUIList.Remove(controller);
        }

        public void AddChild(UIControllerBase controller)
        {
            if (childrenUIList.ContainsKey(controller)) return;

            childrenUIList.Add(controller, controller.gameObject);
        }

        UIControllerBase AddMissingController(UIControllerSelector selector, Type controllerType)
        {
            if (controllerType == null)
            {
                throw new Exception($"[{this.GetType().FullName}]下的[{selector.gameObject.name}]配置上有异常");
            }

            var go = selector.gameObject;
            foreach (var pair in childrenUIList)
            {
                if (pair.Value == go)
                    return pair.Key as UIControllerBase;
            }

            UIControllerBase controllerObj = null;
            if (selector.UIObject != null)
                controllerObj = selector.UIObject as UIControllerBase;
            else
            {
                controllerObj = Activator.CreateInstance(controllerType) as UIControllerBase;
                selector.UIObject = controllerObj;
                controllerObj.Awake(go);
            }

            childrenUIList.Add(controllerObj, go);

            return controllerObj;
        }

        private List<object> _getUIElement(Type type, string key, out List<GameObject> goList)
        {
            List<object> uiobjectList = new List<object>();
            goList = new List<GameObject>();
            if (m_rc == null)
            {
                Debug.LogError($"[{this}] 没有挂载ReferenceCollector脚本,无法找到引用");
                return null;
            }

            goList = m_rc.GetList<GameObject>(key);
            if (goList == null)
            {
                //Debug.LogWarning($"[{this}] InitField Attribute找不到名为\"{key}\"的key,注意区分大小写");

                return null;
            }

            if (goList.Count > 0)
            {
                if (type.IsSubclassOf(typeof(UIControllerBase)))//自定义控件类型
                {
                    for (int i = 0, count = goList.Count; i < count; i++)
                    {
                        var go = goList[i];
                        var selector = go.GetComponent<UIControllerSelector>();
                        if (selector == null || string.IsNullOrEmpty(selector.SelectBehandClass))
                            continue;
                        else
                        {
                            Type controllType = Type.GetType(selector.SelectBehandClass);
                            if (controllType != null)
                            {
                                var controllObj = AddMissingController(selector, controllType);
                                if (controllObj != null)
                                {
                                    uiobjectList.Add(controllObj);
                                }
                            }
                            else
                            {
                                Debug.LogWarning($"[{this}] 在初始化InitField标签字段时,没有在程序集中找到字段类型\"{selector.SelectBehandClass}\"");
                            }


                            continue;
                        }
                    }
                }
                else
                {
                    if (type == typeof(GameObject))
                        return new List<object>(goList);
                    else
                    {
                        for (int i = 0, count = goList.Count; i < count; i++)
                        {
                            var go = goList[i];
                            if (go == null)
                            {
                                continue;
                            }
                            var target = go.GetComponent(type);
                            uiobjectList.Add(target);
                        }

                    }
                }
            }
            else
            {
                return null;
            }

            return uiobjectList;
        }

        private object _getUIElement(Type type, string key, out GameObject go)
        {
            go = null;
            if (m_rc == null)
            {
                Debug.LogError($"[{this}] 没有挂载ReferenceCollector脚本,无法找到引用");
                return null;
            }

            go = m_rc.Get<GameObject>(key);
            if (go != null)
            {
                if (type.IsSubclassOf(typeof(UIControllerBase)))//自定义控件类型
                {
                    var selector = go.GetComponent<UIControllerSelector>();
                    if (selector == null || string.IsNullOrEmpty(selector.SelectBehandClass))
                        return null;
                    else
                    {
                        Type controllType = Type.GetType(selector.SelectBehandClass);
                        if (controllType != null)
                        {
                            var controllObj = AddMissingController(selector, controllType);
                            if (controllObj != null)
                            {
                                return controllObj;
                            }
                        }
                        else
                        {
                            Debug.LogWarning($"[{this}] 在初始化InitField标签字段时,没有在程序集中找到字段类型\"{selector.SelectBehandClass}\"");
                        }


                        return null;
                    }
                }
                else
                {
                    if (type == typeof(GameObject))
                        return go;
                    else
                    {
                        var target = go.GetComponent(type);
                        //if (target == null)
                        //{
                        //Debug.LogWarning($"[{this}] InitField Attribute指定的\"{key}\"没有找到对应类型\"{type.FullName}\"的脚本");
                        //}

                        return target;
                    }
                }
            }
            else
            {
                //Debug.LogWarning($"[{this}] InitField Attribute找不到名为\"{key}\"的key,注意区分大小写");

                return null;
            }
        }

        public virtual void Dispose()
        {
            if (UIState == EnumViewState.Disposed) return;

            UIState = EnumViewState.Disposed;

            if (gameObject != null && !gameObject.Equals(null))
                GameObject.Destroy(gameObject);

            UIManager.DisposeUIBundle(this);

            foreach (var uiObj in childrenUIList.Keys)
            {
                if (uiObj == this) continue;
                uiObj.Dispose();
            }

            OnDispose();
        }

        public virtual void Show() { }
        public virtual void Hide() { }

        /// <summary> 首次创建时触发 </summary>
        protected virtual void OnAwake() { }

        /// <summary> 调用Show后触发 </summary>
        protected virtual void OnShow() { }
        /// <summary> 调用Hide后触发（用户使用） </summary>
        protected virtual void OnHide() { }
        /// <summary> 调用Dispose后触发 </summary>
        protected virtual void OnDispose() { }
        /// <summary> 调用Hide后触发（底层使用，不暴露给用户） </summary>
        protected virtual void OnDisable()
        {
            OnHide();
            RemoveAllTimers();
        }
        public enum EnumViewState
        {
            NULL,
            Shown,
            Hidden,
            Disposed,
            Hidding
        }

        private class SupportAttUnion
        {
            public UISerializableAttribute UISAtt;
            public UIFieldInitAttribute UIFIAtt;
        }


        #region timer 以下接口会在uiobject关闭时，自动销毁
        List<Timer> m_timers;
        private void RemoveAllTimers()
        {
            if (m_timers == null)
                return;
            for (int i = 0, count = m_timers.Count; i < count; i++)
            {
                var item = m_timers[i];
                item.TryKill();
            }
            m_timers.Clear();
        }
        protected void AddTimer(Timer timer)
        {
            if (UIState == EnumViewState.Disposed || UIState == EnumViewState.Hidden)
            {
                Debug.LogError($"uiobject {gameObject.name}已经关闭,但是仍然在使用定时器");
            }
            if (m_timers == null)
            {
                m_timers = new List<Timer>();
            }
            m_timers.Add(timer);
        }
        protected void RemoveAndKillTimer(Timer timer)
        {
            if (timer == null)
                return;
            if (m_timers.Contains(timer))
            {
                m_timers.Remove(timer);
            }
            timer.TryKill();
        }


        protected Timer Timer_DelayAction(float timeSpan, Action action = null, string layer = null,
          bool autoStart = true)
        {
            Timer timer = Timer.DelayAction(timeSpan, action, layer, autoStart);
            AddTimer(timer);
            return timer;
        }

        protected Timer Timer_Tween(float timeSpan, Action<float> progress = null, AnimationCurve curve = null,
            string layer = null)
        {
            Timer timer = Timer.Tween(timeSpan, progress, curve, layer);
            AddTimer(timer);
            return timer;
        }

        protected Timer Timer_DelayActionNextFrame(Action action = null, string layer = null, bool autoStart = true)
        {
            Timer timer = Timer.DelayActionNextFrame(action, layer, autoStart);
            AddTimer(timer);
            return timer;
        }

        protected Timer Timer_Endless(string layer = null, bool autoStart = true)
        {
            Timer timer = Timer.Endless(layer, autoStart);
            AddTimer(timer);
            return timer;
        }

        protected Timer Timer_EndlessRepeat(float timeRepeat, Action action = null, string layer = null,
            bool autoStart = true)
        {
            Timer timer = Timer.EndlessRepeat(timeRepeat, action, layer, autoStart);
            AddTimer(timer);
            return timer;
        }

        protected Timer Timer_Repeat(float timeSpan, float timeRepeat,
            Action repeatAction = null, Action onComplete = null,
            string layer = null, bool autoStart = true)
        {
            Timer timer = Timer.Repeat(timeSpan, timeRepeat,
            repeatAction, onComplete,
            layer, autoStart);
            AddTimer(timer);
            return timer;
        }

        protected Timer Timer_UpdateInEveryFrame(Action<Timer> action, string layer = null, bool autoStart = true)
        {
            Timer timer = Timer.UpdateInEveryFrame(action, layer, autoStart);
            AddTimer(timer);
            return timer;
        }

        protected Timer Timer_UpdateUntilReturnTrue(Func<bool> predication, string layer = null, bool autoStart = true)
        {
            Timer timer = Timer.UpdateUntilReturnTrue(predication, layer, autoStart);
            AddTimer(timer);
            return timer;
        }
        #endregion
    }
}
