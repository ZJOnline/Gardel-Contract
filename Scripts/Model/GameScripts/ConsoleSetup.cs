using ConsoleCom;
using ETModel;
using ETModel.Proto;
using GameClass;
using GPCommon;
using IngameDebugConsole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public static class ConsoleSetup
{
    public static void Init()
    {
        DebugConsole.Init((debugConsole) =>
        {
            debugConsole.RegisterCommands(typeof(ConsoleSetup));
#if UNITY_EDITOR
            debugConsole.AddConsoleComponent(new AssetSourceIndicator());
#endif
            debugConsole.AddConsoleComponent(new GameInfoComponent());
            debugConsole.AddConsoleComponent(new ConsoleRemoteDeviceInfo());
            debugConsole.AddComponentToMainMenu(new FightTestComponent());
            debugConsole.AddComponentToMainMenu(new LogSwitchComponent());

            Debug.Log(BuildConfig.LoadCurrentBuildConfig().ToString());
        }, (debugConsole) => { DebugConsoleRemote.Uninstall(); });

#if DEBUG_CONSOLE
        DebugConsole.GetInstance().SetupConsole();
#endif

        DebugConsoleRemote.Connect("192.168.0.230", "pet", DebugConsoleRemoteCB);
    }

    private static void DebugConsoleRemoteCB(bool isSucc, string msg)
    {
        Debug.Log(msg);
        DebugLogConsole.LogSystemInfo();
        if (isSucc)
        {
            DebugConsole.GetInstance().SetupConsole();
        }
        else
        {
            if (!DebugConsole.HasSetup)
            {
                DebugConsole.OpenLog(false);
            }
        }
    }
    public static Func<DateTime> GetServerTime;

    public static Func<List<string>> GetPageQueue;
    [DebugConsoleItem("打印UI Page导航队列", true)]
    public static void LogUIPageQueue()
    {
        var list = GetPageQueue.Invoke();
        StringBuilder sb = new StringBuilder();
        sb.Append($"{list[0]}");
        for (int i = 1; i < list.Count; i++)
            sb.Append($"->{list[i]}");

        Debug.Log(sb.ToString());
    }

    [DebugConsoleItem("灰度开关", true)]
    public static void PendingSwitch()
    {
        VersionManager.IsPendingRelease = !VersionManager.IsPendingRelease;
    }

    [DebugConsoleItem("切换服务器", true)]
    public static void SwitchLaunchConfig()
    {
        var configNames = GameLaunchConfig.PresistConfig.Keys.ToList();
        int index = configNames.IndexOf(Game.Config.ConfigName);
        index = (int)Mathf.Repeat(index + 1, configNames.Count);
        Game.Config = GameLaunchConfig.PresistConfig[configNames[index]];
    }

    [DebugConsoleItem("打印迷雾森林单位属性 Print \"id\"", false)]
    public static void Print(string unitId)
    {
        if (MistBattleEnvironment.Instance != null)
        {
            if (unitId.ToLower() == "self")
            {
                MistBattleEnvironment.Instance.UnitSystem.PrintUnitProperties(MistBattleEnvironment.Instance.LocalPlayer.UnitId);
            }
            else
            {
                MistBattleEnvironment.Instance.UnitSystem.PrintUnitProperties(long.Parse(unitId));
            }
        }
    }

    public static Action<string> OnShowUICommandExecute;
    public static Action OnDisposeAllUI;

    [DebugConsoleItem("显示UI")]
    public static void ShowUI(string ViewAssetName)
    {
        OnShowUICommandExecute?.Invoke(ViewAssetName);
    }

    public static Action NewbeeConsoleInvoke;
    [DebugConsoleItem("显示新手引导控制台", true)]
    public static void SwitchNewbeeConsole()
    {
        NewbeeConsoleInvoke?.Invoke();
    }

    [DebugConsoleItem("强制版本号")]
    public static void ForceVer(string verStr)
    {
        if (verStr == "!")
            VersionManager.OverrideFinalVersion = null;
        else
            VersionManager.OverrideFinalVersion = verStr;
    }

    [DebugConsoleItem("GM")]
    public static void gm(string cmd)
    {
        string[] arr = cmd.Split('@');
        foreach (var str in arr)
        {
            MessageSendHelper.Send(new CS_GM() { Str = str });
        }
    }
    public static Action<int,bool> UpdateRedPoint;
    [DebugConsoleItem("ShowServerRedPoint")]
    public static void ShowServerRedPoint(string str)
    {
        var id = 0;
        if (int.TryParse(str, out id))
        {
            UpdateRedPoint?.Invoke(id,true);
        }
    }
    [DebugConsoleItem("HideServerRedPoint")]
    public static void HideServerRedPoint(string str)
    {
        var id = 0;
        if (int.TryParse(str, out id))
        {
            UpdateRedPoint?.Invoke(id, false);
        }
    }
    public static Action<int> ShowComicsAction;
    [DebugConsoleItem("打开四格漫画")]
    public static void ShowComics(string id)
    {
        var Configid = 0;
        int.TryParse(id, out Configid);
        ShowComicsAction?.Invoke(Configid);
    }

    [DebugConsoleItem("销毁所有UI")]
    public static void DisposeAllUI()
    {
        OnDisposeAllUI?.Invoke();
    }

    public static Action<string> OnClaimWishReward;
    [DebugConsoleItem("领取许愿池奖励")]
    public static void WishReward(string paramStr)
    {
        OnClaimWishReward?.Invoke(paramStr);
    }

    public static Action<string> OnClaimZeroReward;
    [DebugConsoleItem("领取零元购奖励")]
    public static void ZeroReward(string paramStr)
    {
        OnClaimZeroReward?.Invoke(paramStr);
    }

    [DebugConsoleItem("关闭console", true)]
    public static void UninstallConsole()
    {
        DebugConsole.GetInstance().UninstallConsole();
    }

    [DebugConsoleItem("隐藏/显示 Console")]
    public static void ScreenText()
    {
        DebugConsole.GetInstance().enabled = !DebugConsole.GetInstance().enabled;
    }

    [DebugConsoleItem("打印AB信息", true)]
    public static void ABInfo()
    {
        //var abInfos = Game.Scene.GetComponent<ResourcesComponent>().GetBundlesInfo();
        //Debug.Log($"当前加载的AB包个数:{abInfos.Count}");
        //foreach (var abInfo in abInfos)
        //{
        //    Debug.Log($"    AB:[{abInfo.Name}],RefCount:[{abInfo.RefCount}]");
        //}
        Log.Debug(Game.Scene.GetComponent<ResourcesComponent>().DebugString());
    }

    [DebugConsoleItem("聊天日志开关", true)]
    public static void ChatSDKOpen()
    {
        Log.Debug($"改变前状态：{IMModel.IMLog.isOpenLog}");
        IMModel.IMLog.isOpenLog = !IMModel.IMLog.isOpenLog;
        Log.Debug($"改变后状态：{IMModel.IMLog.isOpenLog }");
    }


    public static Action OnHighService;
    [DebugConsoleItem("使用高端客户系统", true)]
    public static void HighService()
    {
        OnHighService?.Invoke();
    }


    public static Action OnRechargeClose;
    [DebugConsoleItem("支付是否查询逻辑服", true)]
    public static void RechargeClose()
    {
        OnRechargeClose?.Invoke();
    }

    public static Action OnFightNumberLogAction;
    [DebugConsoleItem("开/关战力日志", true)]
    public static void FightNumberLogOpen()
    {
        OnFightNumberLogAction?.Invoke();
    }

    public static Action OnShowForeignInvasionEffect;
    [DebugConsoleItem("外敌入侵特效", true)]
    public static void dd()
    {
        OnShowForeignInvasionEffect?.Invoke();
    }

    public static Action<int> OnTestOfflineMist;
    [DebugConsoleItem("测试单机迷雾森林", true)]
    public static void TestOfflineMist()
    {
        OnTestOfflineMist?.Invoke(1000);
    }

    public static Action<int> OnTestReconnect;
    public static Action<int> OnAbortSession;
    public static Action<int> OnResumeSession;
    [DebugConsoleItem("闪断重连")]
    public static void TestReconnect(string sessionType)
    {
        OnTestReconnect?.Invoke(int.Parse(sessionType));
    }

    [DebugConsoleItem("闪断重连测试", true)]
    public static void TestReconnectAll()
    {
        OnTestReconnect?.Invoke(0);
    }

    [DebugConsoleItem("Socket断开测试", true)]
    public static void AbortAllSessions()
    {
        OnAbortSession?.Invoke(0);
    }

    [DebugConsoleItem("Socket恢复测试", true)]
    public static void ResumeAllSessions()
    {
        OnResumeSession?.Invoke(0);
    }
    public static Action<int> OnTestEnterFight;
    public static Action OnTestEnterEditVirtualFight;
    public static Action OnTestEnterVirtualFight;
    public static Action<bool> OnOpenImmediatelyFightCheck;
    public static Action<float> OnFightCameraSpeed;
    [DebugConsoleItem("战斗摄像机速度")]
    public static void FCSpeed(string speedStr)
    {
        if (float.TryParse(speedStr, out float speed))
        {
            OnFightCameraSpeed(speed);
        }
    }
    public static Action LookCurrecyBarReference;
    [DebugConsoleItem("查看currenbar的事件引用", true)]
    public static void LookCurrecyBar()
    {
        LookCurrecyBarReference?.Invoke();
    }

    public static Action PrepareAccountAction;
    [DebugConsoleItem("领取邮件,远征报名", true)]
    public static void PrepareAccount()
    {
        PrepareAccountAction?.Invoke();
    }


    static string TestLoadFile = "code.unity3d";
    [DebugConsoleItem("同步文件加载", true)]
    public static void TestLoadFromFile()
    {
        var resourcesComponent = Game.Scene.GetComponent<ResourcesComponent>();
        resourcesComponent.AssetBundleLoadType = ResourcesComponent.AssetBundleLoadEnum.FromFile;
        resourcesComponent.LoadBundle(TestLoadFile);
    }

    [DebugConsoleItem("异步文件加载", true)]
    public static void TestLoadFromFileAsync()
    {
        var resourcesComponent = Game.Scene.GetComponent<ResourcesComponent>();
        resourcesComponent.AssetBundleLoadType = ResourcesComponent.AssetBundleLoadEnum.FromFile;
        resourcesComponent.LoadBundleAsync(TestLoadFile);
    }

    [DebugConsoleItem("同步Stream加载", true)]
    public static void TestLoadFromMemory()
    {
        var resourcesComponent = Game.Scene.GetComponent<ResourcesComponent>();
        resourcesComponent.AssetBundleLoadType = ResourcesComponent.AssetBundleLoadEnum.FromStream;
        resourcesComponent.LoadBundle(TestLoadFile);
    }

    [DebugConsoleItem("异步Stream加载", true)]
    public static void TestLoadFromMemoryAsync()
    {
        var resourcesComponent = Game.Scene.GetComponent<ResourcesComponent>();
        resourcesComponent.AssetBundleLoadType = ResourcesComponent.AssetBundleLoadEnum.FromStream;
        resourcesComponent.LoadBundleAsync(TestLoadFile);
    }

    [DebugConsoleItem("卸载", true)]
    public static void TestUnload()
    {
        var resourcesComponent = Game.Scene.GetComponent<ResourcesComponent>();
        resourcesComponent.UnloadBundle(TestLoadFile);
    }

    [DebugConsoleItem("迷雾森林摇杆", true)]
    public static void MistMoveControl_MovePad()
    {
        MistBattleEnvironment.MoveControlType = MistMoveControlEnum.MovePad;
    }

    [DebugConsoleItem("迷雾森林直线", true)]
    public static void MistMoveControl_MouseLine()
    {
        MistBattleEnvironment.MoveControlType = MistMoveControlEnum.MouseLine;
    }

    [DebugConsoleItem("迷雾森林寻路", true)]
    public static void MistMoveControl_MouseAStar()
    {
        MistBattleEnvironment.MoveControlType = MistMoveControlEnum.MouseAStar;
    }
}
