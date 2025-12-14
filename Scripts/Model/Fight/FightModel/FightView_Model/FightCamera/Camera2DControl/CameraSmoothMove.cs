using System;
using UnityEngine;


public class CameraSmoothMove : Camera2DControlBase
{
    public float focusFactor = 0.1f;

    private Vector2 _targetPos;
    private bool _isMoving;
    private Action _callBack;
    private const float MinDiff = 0.02f;

    // Start is called before the first frame update
    void Awake()
    {
        _targetPos = Vector2.zero;
    }

    void OnDisable()
    {
        _isMoving = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (_isMoving)
        {
            if (Mathf.Abs(localPosition2D.x - _targetPos.x) < MinDiff && Mathf.Abs(localPosition2D.y - _targetPos.y) < MinDiff)
            {
                _isMoving = false;
                localPosition2D = _targetPos;
                _callBack?.Invoke();
            }
            else
            {
                localPosition2D = Vector2.Lerp(localPosition2D, _targetPos, focusFactor);
            }
        }
    }

    public void SmoothMove(Vector2 targetPos, Action callBack)
    {
        _callBack = callBack;
        _targetPos = _camera.ClampCameraPos(targetPos);
        _isMoving = true;
    }

    public void SmoothMove(float targetPosX, Action callBack)
    {
        SmoothMove(new Vector2(targetPosX, 0), callBack);
    }
}
