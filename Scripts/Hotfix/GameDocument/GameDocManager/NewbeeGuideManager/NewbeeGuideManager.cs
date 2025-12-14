using ETHotfix.Proto;
using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class NewbeeGuideManager : GameDocManagerBase, IUpdatableManager
    {
        private static readonly Type MonoBehaviourType = typeof(MonoBehaviour);
        Dictionary<int, NewbeeGuide> m_currentNewbee = new Dictionary<int, NewbeeGuide>();
        private List<NewbeeGuide> updateHandProcess = new List<NewbeeGuide>();

        public List<NewbeeGuide> CurrentNewbeeInstance => m_currentNewbee.Values.ToList();
        public event Action OnNewbeeGuideChanged;

        /// <summary> 禁用同步新手引导步骤数据到服务器 </summary>
        public bool DisableServerStep { get; private set; }
        /// <summary> 指示新手引导步骤是否有变动 </summary>
        public bool NewbeeDirty { get; private set; }
        /// <summary> 新手引导对话框是否显示 </summary>
        public bool NewbeeDialogShow { get; private set; }
        private bool _isDebugConsoleSetup;

        protected override void OnInit()
        {
            GameDoc.UIManager.ResourcesComponent.LoadBundle(ProjectStringConfig.BUNDLE_NAME_NEWBEE_PREFAB);
            _isDebugConsoleSetup = DebugConsole.HasSetup;
        }

        public override void Reset()
        {
            foreach (var newbeeInstance in m_currentNewbee.Values)
            {
                newbeeInstance.Dispose();
            }

            m_currentNewbee.Clear();
            updateHandProcess.Clear();
            DisableServerStep = false;
            NewbeeDirty = default;
            NewbeeDialogShow = false;
            NewbeeEventDispatcher.Enable = false;

            Inited = false;
        }

        public void OnUpdate()
        {
            if (_isDebugConsoleSetup)
            {
                if (Input.GetKeyDown(KeyCode.T) && Input.GetKey(KeyCode.LeftControl))
                {
                    SwitchConsole();
                }
            }

            if (m_currentNewbee.Count > 0)
            {
                updateHandProcess.Clear();
                updateHandProcess.AddRange(m_currentNewbee.Values);
                for (int i = 0; i < updateHandProcess.Count; i++)
                {
                    var newbeeGuide = updateHandProcess[i];
                    newbeeGuide.Update();
                    if (newbeeGuide.IsComplete)
                    {
                        m_currentNewbee.Remove(newbeeGuide.NbGuideStepId);
                        newbeeGuide.Dispose();
                        SetNextNewbee(newbeeGuide.NbGuideStepId);

                        NewbeeDirty = true;
                    }
                }
            }

            if (NewbeeDirty)
            {
                UpdateNewbeeStepToServer();
                NewbeeDirty = false;
            }
        }


        void SetNextNewbee(int newbeeId)
        {
            int nextNewbeeId = GetNextNewbeeId(newbeeId);
            CreateCurrentNewbee(nextNewbeeId);
        }

        public void SetDialogShowStats(bool isShow)
        {
            NewbeeDialogShow = isShow;
        }

        public static void SwitchConsole()
        {
            var consoleUI = GameDocument.Instance.UIManager.GetUIViewModel<NewbeeConsole>();
            if (consoleUI == null || consoleUI.UIState != UIObject.EnumViewState.Shown)
            {
                GameDocument.Instance.UIManager.ShowUI<NewbeeConsole>();
            }
            else
            {
                consoleUI.Hide();
            }
        }

        public void CompleteThisInServer(NewbeeGuide newbeeGuide)
        {
            if (DisableServerStep) return;

            var newbeeIdList = new Google.Protobuf.Collections.RepeatedField<int>();
            newbeeGuide.HasBeenCompleteInServer = true;
            foreach (var newbeeId in m_currentNewbee.Keys)
            {
                if (newbeeId == newbeeGuide.NbGuideStepId)
                {
                    var nextId = GetNextNewbeeId(newbeeId);
                    if (nextId > 0)
                        newbeeIdList.Add(nextId);
                }
                else
                    newbeeIdList.Add(newbeeId);
            }

            if (newbeeIdList.Count == 0) //新手引导已完成,发送-1
            {
                SetNewbeeStep(new CS_SetNewbeeStep { NewbeeStep = new Google.Protobuf.Collections.RepeatedField<int>() { -1 } });
            }
            else
            {
                SetNewbeeStep(new CS_SetNewbeeStep { NewbeeStep = newbeeIdList });
            }
        }

        private int GetNextNewbeeId(int newbeeId)
        {
            var conf = GameDoc.ExcelLoader.GetExcelData<Excel.NewbeeConfig>()["step"][newbeeId];
            return conf.nextstep;
        }

        void UpdateNewbeeStepToServer()
        {
            OnNewbeeGuideChanged?.Invoke();

            if (DisableServerStep) return;

            var step = new Google.Protobuf.Collections.RepeatedField<int>();
            foreach (var newbeeCollection in m_currentNewbee)
            {
                if (!newbeeCollection.Value.HasBeenCompleteInServer)
                    step.Add(newbeeCollection.Key);
                else
                {
                    var nextId = GetNextNewbeeId(newbeeCollection.Key);
                    if (nextId > 0)
                    {
                        step.Add(nextId);
                    }
                }
            }

            if (step.count == 0)
            {
                SetNewbeeStep(new CS_SetNewbeeStep { NewbeeStep = new Google.Protobuf.Collections.RepeatedField<int> { -1 } });
            }
            else
            {
                SetNewbeeStep(new CS_SetNewbeeStep { NewbeeStep = step });
            }
        }

        void SetNewbeeStep(CS_SetNewbeeStep msg)
        {
            MessageSendHelper.Send(msg);
        }

        bool Inited;
        public async ETTask GetNewbeeStepFromServer()
        {
            if (Inited) return;

            if (Defines.NEWBEE_DISABLE)
                return;
            else
            {
                var response = await MessageSendHelper.CsGetnewbeestep(new CS_GetNewbeeStep());
                List<int> currentNewbeeSteps = new List<int>();
                if (response.NewbeeStep.Count == 0)
                {
                    currentNewbeeSteps = GetStartNewbeeStep();
                }
                else if (response.NewbeeStep.Count == 1 && response.NewbeeStep[0] == -1)
                {
                    return;
                }
                else
                {
                    currentNewbeeSteps.AddRange(response.NewbeeStep);
                }

                foreach (var newbeeId in currentNewbeeSteps)
                    CreateCurrentNewbee(newbeeId);

                Inited = true;
            }
        }

        private void CheckNewbeeStepAlive()
        {
            NewbeeEventDispatcher.Enable = m_currentNewbee.Count > 0;
        }

        private List<int> GetStartNewbeeStep()
        {
            List<int> res = new List<int>();
            foreach (Excel.NewbeeConfig conf in GameDoc.ExcelLoader.GetExcelData<Excel.NewbeeConfig>())
            {
                if (conf.isheadstep) res.Add(conf.step);
            }

            return res;
        }

        void CreateCurrentNewbee(int newNewbeeId)
        {
            if (newNewbeeId == -1) return;

            var newbeePrefabName = GetNewbeeName(newNewbeeId);

            if (string.IsNullOrWhiteSpace(newbeePrefabName)) return;

            var go =
                GameDoc.UIManager.ResourcesComponent.GetAsset(
                    ProjectStringConfig.BUNDLE_NAME_NEWBEE_PREFAB,
                    newbeePrefabName) as GameObject;

            if (go == null) return;
            CreateNewbeeGuide(newNewbeeId, go);
            CheckNewbeeStepAlive();
        }

        private void CreateNewbeeGuide(int newNewbeeId, GameObject go)
        {
            if (m_currentNewbee.ContainsKey(newNewbeeId)) return;

            var newbeeGuideInstance = new NewbeeGuide(go, newNewbeeId);
            m_currentNewbee.Add(newNewbeeId, newbeeGuideInstance);
            newbeeGuideInstance.Start();
            NewbeeDirty = true;
        }

        string GetNewbeeName(int newbeeStepId)
        {
            var conf = GameDoc.ExcelLoader.GetExcelData<Excel.NewbeeConfig>()["step"][newbeeStepId];
            return conf != null ? conf.prefabname : null;
        }


        private List<string> uiPathTempCache = new List<string>();
        public GameObject GetUIObjectByPath(string uiName, List<string> uiPath)
        {
            try
            {
                uiPathTempCache.Clear();
                uiPathTempCache.AddRange(uiPath);
                object ViewObject = GameDoc.UIManager.GetUIViewModel(uiName);
                if (ViewObject == null)
                    return null;


                while (uiPathTempCache.Count > 0)
                {
                    if (ViewObject is UIObject)
                    {
                        ViewObject = ViewObject.GetType().GetField(uiPathTempCache[0], BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(ViewObject);
                        uiPathTempCache.RemoveAt(0);
                    }
                    else
                    {
                        break;
                    }
                }

                if (ViewObject is UIObject)
                {
                    var prop = UIObject.UIObjectType.GetProperty("gameObject");
                    return prop.GetValue(ViewObject) as GameObject;
                }
                else if (ViewObject is MonoBehaviour)
                {
                    var prop = MonoBehaviourType.GetProperty("gameObject", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    return prop.GetValue(ViewObject) as GameObject;
                }
                else if (ViewObject is GameObject)
                {
                    return ViewObject as GameObject;
                }
                else
                {
                    throw new Exception($"未实现类型{ViewObject.ToString()}");
                }
            }
            catch (Exception ex)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append($"{uiName}.");
                foreach (var pathName in uiPathTempCache)
                    sb.Append($"{pathName}.");
                Debug.LogError($"获取{sb}时发生了错误");
                throw ex;
            }
        }

        /// <summary>
        /// 强制创建一个新手引导（调用后不再向服务器同步新手引导步骤数据）
        /// </summary>
        /// <param name="newbeeId"></param>
        public void CreateNewbeeInstance(int newbeeId, bool disableServerStep = true)
        {
            if (disableServerStep)
                DisableServerStep = true;
            CreateCurrentNewbee(newbeeId);
        }

        /// <summary>
        /// 从开始状态初始化新手引导
        /// </summary>
        public void StartNewbeeInstance(bool disableServerStep = true)
        {
            if (disableServerStep)
                DisableServerStep = true;
            foreach (var newbeeId in GetStartNewbeeStep())
            {
                CreateNewbeeInstance(newbeeId);
            }
        }

        /// <summary>
        /// 移除新手引导
        /// </summary>
        /// <param name="forceCreateNewbeeId"></param>
        public void RemoveNewbeeInstance(int forceCreateNewbeeId, bool disableServerStep = true)
        {
            if (m_currentNewbee.TryGetValue(forceCreateNewbeeId, out NewbeeGuide value))
            {
                value.ForceComplete();
            }
        }

        public bool HasNewbeeInstance(int newbeeId)
        {
            return m_currentNewbee.ContainsKey(newbeeId);
        }
    }
}
