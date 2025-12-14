using UnityEngine;

public enum CameraFollowTargetType
{
    None,
    Pos,
    Transform,
}

[RequireComponent(typeof(CameraSmoothMove))]
public class CameraFollow : Camera2DControlBase
{
    public float followBoundX = 1;

    private CameraSmoothMove _smooth;

    private CameraFollowTargetType _curType;
    private float _curFollowPosX;

    private Vector2 _curTargetPos = Vector2.zero;
    private Transform _curTargetTrans;
    // Start is called before the first frame update
    void Start()
    {
        _smooth = GetComponent<CameraSmoothMove>();
    }

    void OnDisable()
    {
        _curType = CameraFollowTargetType.None;
        _curTargetTrans = null;
    }

    // Update is called once per frame
    void Update()
    {
        if (_curType == CameraFollowTargetType.None)
            return;

        switch (_curType)
        {
            case CameraFollowTargetType.Transform:
                _curFollowPosX = _camera.ClampCameraPosX(_curTargetTrans.position.x); ;
                break;
        }

        if (Mathf.Abs(_curFollowPosX - localPosition2D.x) > followBoundX)
        {
            _smooth.SmoothMove(_curFollowPosX, null);
        }
    }


    public void Follow(Transform target)
    {
        _curType = CameraFollowTargetType.Transform;
        _curTargetTrans = target;
    }

    public void Follow(float xPos)
    {
        _curType = CameraFollowTargetType.Pos;
        _curTargetTrans = null;
        _curFollowPosX = _camera.ClampCameraPosX(xPos);
    }
}
