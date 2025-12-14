using System;
using UnityEngine;
public enum CameraMode
{
    Null,
    Drag,
    Follow,
    SmoothMove,
    Move,
    Focus,
}


public class FightCameraBehaviour : MonoBehaviour
{
    private Transform _root;
    private Transform _cameraTrans;
    private GameObject _cameraGo;
    private Camera _camera;

    private Camera2D _camera2D;
    private CameraDrag _cameraDrag;
    private CameraSmoothMove _cameraSmoothMove;
    private CameraFollow _cameraFollow;
    private CameraFocus _cameraFocus;

    private void Awake()
    {
        _root = transform;
        _cameraTrans = _root.Find("Camera");
        _camera = _cameraTrans.GetComponent<Camera>();
        _cameraGo = _cameraTrans.gameObject;

        _camera2D = _cameraGo.AddComponent<Camera2D>();
        _cameraDrag = AddCameraControl<CameraDrag>();
        _cameraSmoothMove = AddCameraControl<CameraSmoothMove>();
        _cameraFollow = AddCameraControl<CameraFollow>();
        _cameraFocus = AddCameraControl<CameraFocus>();
    }

    private T AddCameraControl<T>() where T : Camera2DControlBase
    {
        T control = _cameraGo.AddComponent<T>();
        control.SetCamera(_camera2D);
        return control;
    }

    private CameraMode _curMode;
    public CameraMode CurMode
    {
        get { return _curMode; }
        set
        {
            if (_curMode != value)
            {
                _curMode = value;
                switch (_curMode)
                {
                    case CameraMode.Null:
                    case CameraMode.Move:
                    case CameraMode.Focus:
                        _cameraDrag.IsWorking = false;
                        _cameraSmoothMove.enabled = false;
                        _cameraFollow.enabled = false;
                        break;
                    case CameraMode.Drag:
                        _cameraDrag.IsWorking = true;
                        _cameraSmoothMove.enabled = false;
                        _cameraFollow.enabled = false;
                        break;
                    case CameraMode.Follow:
                        _cameraDrag.IsWorking = false;
                        _cameraSmoothMove.enabled = true;
                        _cameraFollow.enabled = true;
                        break;
                    case CameraMode.SmoothMove:
                        _cameraDrag.IsWorking = false;
                        _cameraSmoothMove.enabled = true;
                        _cameraFollow.enabled = false;
                        break;
                }
            }
        }
    }


    #region Public Functions
    public void Init(Func<Vector3, Vector3> screenToWorldPointFunc)
    {
        _cameraDrag.SetScreenToWorldPointFunc(screenToWorldPointFunc);
    }

    public void Reset()
    {
        _curMode = CameraMode.Null;
        _camera2D.localPosition2D = Vector2.zero;
        _camera2D.zoom = FightCamera.DEFAULT_ZOOM;
    }

    public void SetDragParams(int dragRelativeDir, int dragSpeed)
    {
        _cameraDrag.SetDragRelativeDir(dragRelativeDir);
        _cameraDrag.speed = dragSpeed;
    }

    public void SetBound(BoxCollider2D collider)
    {
        Bounds bounds = collider.bounds;
        _camera2D.cameraLimits = new Rect(bounds.min, bounds.size);
    }

    public void EnableDrag(bool isEnable)
    {
        _cameraDrag.enabled = isEnable;
    }

    public void SetPos(float targetPosX)
    {
        CurMode = CameraMode.Move;
        _camera2D.localPosition2D = new Vector2(targetPosX, 0);
    }

    public void SmoothSetPos(float targetPosX, Action callBack)
    {
        CurMode = CameraMode.SmoothMove;
        _cameraSmoothMove.SmoothMove(targetPosX, callBack);
    }

    public void Follow(float targetPosX)
    {
        CurMode = CameraMode.Follow;
        _cameraFollow.Follow(targetPosX);
    }

    public void SmoothFocus(Vector2 targetPos, float targetZoom, float interpolates)
    {
        CurMode = CameraMode.Focus;
        _cameraFocus.SmoothFocus(targetPos, targetZoom, interpolates);
    }

    public void SmoothUnfocus(float targetZoom, float interpolates)
    {
        CurMode = CameraMode.Null;
        _cameraFocus.SmoothUnfocus(targetZoom, interpolates);
    }

    public void Focus(Vector2 targetPos, float targetZoom)
    {
        CurMode = CameraMode.Null;
        _cameraFocus.Focus(targetPos, targetZoom);
    }

    public void Unfocus(float targetZoom)
    {
        CurMode = CameraMode.Null;
        _cameraFocus.Unfocus(targetZoom);
    }
    #endregion

    public Camera RawCamera => _camera;
    public Transform CameraTransform => _cameraTrans;
    public bool IsDragging => _cameraDrag.IsDragging;
}
