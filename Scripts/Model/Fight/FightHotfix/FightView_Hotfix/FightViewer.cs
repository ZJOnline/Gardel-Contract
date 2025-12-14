using ETModel;
using FightLogic_Hotfix.Scripts.Battle;
using GameClass;
using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 战斗表现层（对应World）
/// </summary>
public class FightViewer
{
    private static BattleViewer _battleViewer;
    private static Camera _uiCamera;
    private static FightCamera _fightCamera;
    private static GameObject _uiRoot;

    private static Func<bool> _hasFightUIFuc;
    private static Action<Image, string, bool> _setSpriteAction;
    public static bool IsInFightScene { get; private set; }

    public static void SetUICamera(Camera uiCamera)
    {
        _uiCamera = uiCamera;
    }

    public static void SetUIRoot(GameObject uiRoot)
    {
        _uiRoot = uiRoot;
    }

    public static void SetHasFightUIFuc(Func<bool> func)
    {
        _hasFightUIFuc = func;
    }

    public static bool HasFightUI()
    {
        return _hasFightUIFuc.Invoke();
    }

    public static void SetLoadSpriteAction(Action<Image, string, bool> action)
    {
        _setSpriteAction = action;
    }

    public static void SetSprite(Image img, string spriteName, bool setPerfect = false)
    {
        _setSpriteAction(img, spriteName, setPerfect);
    }

    public static void FightBegin(BattleLogic battleLogic, ITimeSpace timeSpace, bool isTest = false)
    {
        //结束上一场
        FightEnd();
        IsInFightScene = true;
        //开始这一场
        _battleViewer = new BattleViewer();
        _battleViewer.Init(battleLogic, timeSpace, isTest);
    }

    public static void FightEnd()
    {
        if (_battleViewer != null)
        {
            IsInFightScene = false;
            _fightCamera?.ShowMask(false);
            _battleViewer.Dispose();
            _battleViewer = null;
        }
    }

    public static void FightSkip()
    {
        if(_battleViewer != null)
        {
            _battleViewer.Skip();
        }
    }

    #region 战斗摄像机

    private static void InitFightCamera()
    {
        if (_fightCamera == null)
        {
            ResourcesManager.LoadBundle(ProjectStringConfig.BUNDLE_NAME_FIGHT_CAMERA);
            GameObject prefab = ResourcesManager.GetAsset(ProjectStringConfig.BUNDLE_NAME_FIGHT_CAMERA, "FightCamera") as GameObject;
            GameObject fightCameraGo = UnityEngine.Object.Instantiate(prefab);
            GameObject.DontDestroyOnLoad(fightCameraGo);
            fightCameraGo.transform.position = new Vector3(0, 0, -5);
            _fightCamera = new FightCamera(fightCameraGo.transform);
        }
    }

    public static Camera FightCameraRaw
    {
        get
        {
            InitFightCamera();
            return _fightCamera.RawCamera;
        }
    }

    public static FightCamera FightCamera
    {
        get
        {
            InitFightCamera();
            return _fightCamera;
        }
    }

    public static void ShowFightCamara(bool isShow)
    {
        if (isShow)
        {
            FightCameraRaw.gameObject.SetActive(true);
        }
        else
        {
            if (_fightCamera != null)
            {
                FightCameraRaw.gameObject.SetActive(false);
            }
        }
    }
    #endregion

    public static BattleViewer BattleView => _battleViewer;
    public static Camera UICamera => _uiCamera;
    public static GameObject UIRoot => _uiRoot;
    public static ResourcesComponent ResourcesManager { get => ETModel.Game.Scene.GetComponent<ResourcesComponent>(); }

}
