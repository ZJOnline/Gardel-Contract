using ETHotfix;
using ETModel;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameClass
{
    /// <summary> 管理场景切换 </summary>
    public static class SceneSwitcher
    {
        public const string FightScene = "FightScene";
        public const string MistForestScene = "MistForest";
        private const string LogColor = "#00FF00";
        /// <summary> 当前Loading进度 </summary>
        public static int LoadProgressValue
        {
            get
            {
                float sceneProgress = s_currentLoadingOP != null ? s_currentLoadingOP.progress : 0;
                return (int)(sceneProgress * 20f + s_loadingTaskStep * 80f + 0.5f);
            }
        }

        public static bool IsLoading { get; internal set; }
        static AsyncOperation s_currentLoadingOP;
        static float s_loadingTaskStep;

        public static async ETTask BeginSwitchUIOnly<Page>(LoadingView.ViewStyle style, LoadingView.ViewSubStyle subStyle, params Func<Action<float>, ETTask>[] loadingTaskFuncList)
            where Page : UIViewModelBase, new()
        {
            try
            {
                while (IsLoading) await Awaiters.NextFrame;

                IsLoading = true;

                var loadingView = await GameDocument.Instance.UIManager.ShowUI<LoadingView>().SetStyle(style, subStyle);

                GameDocument.Instance.UIManager.HideAllUI();
                GameDocument.Instance.AudioManager.DisposeSFXGroup();
                GC.Collect();

                await Awaiters.NextFrame;

                GameDocument.Instance.UIManager.ShowUI<Page>();

                await WaitingLoadingTask(loadingTaskFuncList);

                loadingView.Hide();

                IsLoading = false;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        public static async ETTask BeginSwitch(string SceneName, LoadingView.ViewStyle loadingStyle = LoadingView.ViewStyle.Normal,
            LoadingView.ViewSubStyle loadingSubStyle = LoadingView.ViewSubStyle.None, params Func<Action<float>, ETTask>[] loadingTaskFuncList)
        {
            try
            {
                while (IsLoading) await Awaiters.NextFrame;

                IsLoading = true;

                await Switch(SceneName, null, loadingStyle, loadingSubStyle, loadingTaskFuncList);

                IsLoading = false;
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        public static async ETTask BeginSwitch<Page>(string SceneName, LoadingView.ViewStyle loadingStyle = LoadingView.ViewStyle.Normal,
            LoadingView.ViewSubStyle loadingSubStyle = LoadingView.ViewSubStyle.None, params Func<Action<float>, ETTask>[] loadingTaskFuncList)
            where Page : UIViewModelBase, new()
        {
            try
            {
                while (IsLoading) await Awaiters.NextFrame;

                IsLoading = true;

                await Switch(SceneName, () => GameDocument.Instance.UIManager.ShowUI<Page>(), loadingStyle, loadingSubStyle, loadingTaskFuncList);

                IsLoading = false;
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        public static async ETTask BeginSwitchPageback(string SceneName, LoadingView.ViewStyle loadingStyle = LoadingView.ViewStyle.Normal,
            LoadingView.ViewSubStyle loadingSubStyle = LoadingView.ViewSubStyle.None, params Func<Action<float>, ETTask>[] loadingTaskFuncList)
        {
            try
            {
                while (IsLoading) await Awaiters.NextFrame;

                IsLoading = true;
                await Switch(SceneName, GameDocument.Instance.UIManager.PageBack, loadingStyle, loadingSubStyle, loadingTaskFuncList);

                IsLoading = false;
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        public static async ETTask BeginSwitchPagebackUIOnly(LoadingView.ViewStyle style, LoadingView.ViewSubStyle subStyle, params Func<Action<float>, ETTask>[] loadingTaskFuncList)
        {
            while (IsLoading) await Awaiters.NextFrame;

            IsLoading = true;

            var loadingView = await GameDocument.Instance.UIManager.ShowUI<LoadingView>().SetStyle(style, subStyle);

            GameDocument.Instance.UIManager.HideAllUI();
            GameDocument.Instance.AudioManager.DisposeSFXGroup();
            GC.Collect();

            await Awaiters.NextFrame;

            GameDocument.Instance.UIManager.PageBack();

            await WaitingLoadingTask(loadingTaskFuncList);

            loadingView.Hide();

            IsLoading = false;
        }

        public static void LoadSceneBundle()
        {
            if (Define.IsAsync)
                ETModel.Game.Scene.GetComponent<ResourcesComponent>().LoadBundle(ProjectStringConfig.BUNDLE_NAME_SCENES);
        }

        async static ETTask Switch(string SceneName, Action callBack, LoadingView.ViewStyle loadingStyle, LoadingView.ViewSubStyle subStyle, params Func<Action<float>, ETTask>[] loadingTaskFuncList)
        {
            s_loadingTaskStep = 0;
            Debug.LogFormat("<color={0}>begin load scene \"{1}\"</color>", LogColor, SceneName);

            var loadingView = await GameDocument.Instance.UIManager.ShowUI<LoadingView>().SetStyle(loadingStyle, subStyle);
            if (loadingStyle == LoadingView.ViewStyle.Arena)
                await Awaiters.Seconds(0.5f);

            Debug.LogFormat("    <color={0}>Hide All UI</color>", LogColor);
            GameDocument.Instance.UIManager.HideAllUI();
            if (SceneManager.GetActiveScene().name != FightScene)
            {
                GameDocument.Instance.UIManager.CleanUIQueue();
            }
            GameDocument.Instance.AudioManager.DisposeSFXGroup();
            GameDocument.Instance.AudioManager.ClearAssets();
            await Resources.UnloadUnusedAssets();
            Debug.LogFormat("    <color={0}>GC.Collect</color>", LogColor);
            GC.Collect();

            await Awaiters.NextFrame;

            Debug.LogFormat("    <color={0}>LoadSceneAsync</color>", LogColor);
            s_currentLoadingOP = SceneManager.LoadSceneAsync(SceneName);
            await s_currentLoadingOP;
            await new WaitForEndOfFrame();

            Debug.LogFormat("    <color={0}>WaitingLoadingTask</color>", LogColor);
            CustomStopWatch.PairStart("WaitingLoadingTask");
            await WaitingLoadingTask(loadingTaskFuncList);
            CustomStopWatch.PairStop("WaitingLoadingTask");

            Debug.LogFormat("    <color={0}>callBack</color>", LogColor);
            callBack?.Invoke();

            Debug.LogFormat("    <color={0}>loadingView Hide</color>", LogColor);
            loadingView.Hide();
            Debug.LogFormat("<color={0}>end load scene \"{1}\"</color>", LogColor, SceneName);
        }

        async static ETTask WaitingLoadingTask(Func<Action<float>, ETTask>[] loadingTaskFuncList)
        {
            TaskTracker[] taskTrackers = new TaskTracker[loadingTaskFuncList.Length];

            for (int i = 0; i < loadingTaskFuncList.Length; i++)
            {
                var func = loadingTaskFuncList[i];
                int index = i;
                var task = func.Invoke(
                    (progress) =>
                    {
                        taskTrackers[index].Progress = progress;
                    });
                taskTrackers[index].TaskObj = task;
            }

            if (taskTrackers.Length > 0)
            {
                bool isComplete = false;
                while (!isComplete)
                {
                    float total = 0;
                    foreach (var tracker in taskTrackers)
                    {
                        total += tracker.Progress;
                    }
                    s_loadingTaskStep = total / taskTrackers.Length;
                    isComplete = s_loadingTaskStep >= 1;
                    await new WaitForEndOfFrame();
                }
            }
            else
            {
                s_loadingTaskStep = 1;
                await new WaitForEndOfFrame();
            }
        }

        struct TaskTracker
        {
            public ETTask TaskObj;
            public bool IsComplete { get { return TaskObj.IsCompleted; } }

            float _progress;
            public float Progress
            {
                get { return TaskObj.IsCompleted ? 1 : _progress; }
                set { _progress = value; }
            }
        }

        public enum EnumState
        {
            Idle, Loading
        }
    }
}
