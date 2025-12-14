using ETModel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using System;
using UnityEngine;


public class FightCamera
{
    public static float DEFAULT_ZOOM = 3.6f;
    private BattleLogic _battleLogic;
    private FightMapMono _fightMapMono;

    private Transform _root;
    private ShakeBehaviour _shake;
    private FightCameraBehaviour _behaviour;
    private FightCameraSM _sm;
    private GameObject _mask;
    private bool _hasFightView;

    public FightCamera(Transform root)
    {
        EventManager.Regist(EventId.PetFightViewShow, OnFightViewShow);
        EventManager.Regist(EventId.PetFightViewHide, OnFightViewHide);

        ConsoleSetup.OnFightCameraSpeed = SetCameraSpeed;
        _hasFightView = FightViewer.HasFightUI();

        _root = root;
        _shake = root.GetComponent<ShakeBehaviour>();
        _behaviour = root.GetComponent<FightCameraBehaviour>();
        _sm = root.gameObject.AddComponent<FightCameraSM>();
        _mask = root.Find("Mask").gameObject;
        _behaviour.Init(ScreenToWorldPoint);
    }

    private void OnFightViewShow()
    {
        _hasFightView = true;
    }

    private void OnFightViewHide()
    {
        _hasFightView = false;
    }

    public void EnterBattle(BattleLogic battleLogic, FightMapMono fightMapMono)
    {
        _battleLogic = battleLogic;
        _fightMapMono = fightMapMono;
        _root.gameObject.SetActive(true);
        _behaviour.SetBound(fightMapMono.bound);
        _behaviour.SetDragParams(_battleLogic.SelfCamp == CampEnum.Blue ? 1 : -1, 1);
        _behaviour.Reset();
        IsEnableAutoControl = true;
        IsEnableDrag = true;
        _sm.EnterBattle(battleLogic, this);
    }

    public void ExitBattle()
    {
        _battleLogic = null;
        _fightMapMono = null;
        _sm.ExitBattle();
        _root.gameObject.SetActive(false);
    }

    private void SetCameraSpeed(float speed)
    {
        //SPEED_ADJUST = speed;
    }

    public void SetPos(float targetPosX)
    {
        _behaviour.SetPos(targetPosX);
    }

    public void SmoothSetPos(float targetPosX, Action callBack)
    {
        _behaviour.SmoothSetPos(targetPosX, callBack);
    }

    public void Follow(float targetPosX)
    {
        _behaviour.Follow(targetPosX);
    }

    public void Drag()
    {
        _behaviour.CurMode = CameraMode.Drag;
    }

    public void SmoothFocus(Vector2 targetPos, float targetZoom, float interpolates)
    {
        _behaviour.SmoothFocus(targetPos, targetZoom, interpolates);
    }

    public void SmoothUnfocus(float targetZoom, float interpolates)
    {
        _behaviour.SmoothUnfocus(targetZoom, interpolates);
    }

    public Vector3 ScreenToWorldPoint(Vector3 position)
    {
        if (!_hasFightView)
        {
            return RawCamera.ScreenToWorldPoint(position);
        }
        else
        {
            Vector3 cameraPos = CameraTrans.position;
            float xyRatio = Screen.width / (float)Screen.height;
            float cameraSizeY = RawCamera.orthographicSize;
            float cameraSizeX = cameraSizeY * xyRatio;


            float xRatio = position.x / Screen.width;
            float yRatio = position.y / Screen.height;

            float bottomY = cameraPos.y - cameraSizeY;
            float worldY = bottomY + yRatio * cameraSizeY * 2;
            float worldX;
            if (_battleLogic == null || _battleLogic.SelfCamp == CampEnum.Red)
            {
                float rightBottomX = cameraPos.x + cameraSizeX;
                worldX = rightBottomX - xRatio * cameraSizeX * 2;
            }
            else
            {
                float leftBottomX = cameraPos.x - cameraSizeX;
                worldX = leftBottomX + xRatio * cameraSizeX * 2;
            }

            return new Vector3(worldX, worldY, 0);
        }
    }

    public Vector3 WorldToScreenPoint(Vector3 position)
    {
        if (!_hasFightView)
        {
            return RawCamera.WorldToScreenPoint(position);
        }
        else
        {
            Vector3 cameraPos = CameraTrans.position;
            float xyRatio = Screen.width / (float)Screen.height;
            float cameraSizeY = RawCamera.orthographicSize;
            float cameraSizeX = cameraSizeY * xyRatio;

            float bottomY = cameraPos.y - cameraSizeY;
            float screenY = (position.y - bottomY) / (cameraSizeY * 2) * Screen.height;

            float screenX;
            if (_battleLogic == null || _battleLogic.SelfCamp == CampEnum.Red)
            {
                float rightBottomX = cameraPos.x + cameraSizeX;
                screenX = (rightBottomX - position.x) / (cameraSizeX * 2) * Screen.width;
            }
            else
            {
                float leftBottomX = cameraPos.x - cameraSizeX;
                screenX = (position.x - leftBottomX) / (cameraSizeX * 2) * Screen.width;
            }

            return new Vector3(screenX, screenY, 0);
        }
    }

    public void Shake(float duration, float interval, float strengthX, float strengthY, float rotateStrenth, float startDumpTime)
    {
        _shake.Shake(duration, interval, strengthX, strengthY, rotateStrenth, startDumpTime);
    }

    public void ShowMask(bool isShow)
    {
        _mask.SetActive(isShow);
    }

    public bool IsDragging => _behaviour.IsDragging;
    public bool IsEnableAutoControl { get; set; }

    private bool _isEnableDrag;
    public bool IsEnableDrag
    {
        get { return _isEnableDrag; }
        set
        {
            _isEnableDrag = value;
            _behaviour.EnableDrag(value);
        }
    }

    public Camera RawCamera => _behaviour.RawCamera;
    public Transform CameraTrans => _behaviour.CameraTransform;

    public float ReadySrcX => _battleLogic.SelfCamp == CampEnum.Blue ? _fightMapMono.bamementX2 : _fightMapMono.basementX1;
    public float ReadyTarX => _battleLogic.SelfCamp == CampEnum.Blue ? _fightMapMono.basementX1 : _fightMapMono.bamementX2;
}
