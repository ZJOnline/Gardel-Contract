using System;
using UnityEngine;

public class CameraDrag : Camera2DControlBase
{
    public float speed = 1;
    public float elasticFactor = 0.1f;
    private float _elasticSpeed;

    private Func<Vector3, Vector3> _screenToWorldPoint;
    private int _dragRelativeDir = 1;
    private float _scale;

    private bool _isClickDown;
    private Vector2 _prePosition;
    private Vector2 _cachVector = Vector2.zero;

    // Update is called once per frame
    void Update()
    {
        UpdateDrag();
        UpdateElastic();
    }

    void OnDisable()
    {
        _isClickDown = false;
        IsWorking = false;
    }

    public void SetScreenToWorldPointFunc(Func<Vector3, Vector3> func)
    {
        _screenToWorldPoint = func;
        var screenPointA = Vector3.zero;
        var screenPointB = 100 * Vector3.one;
        var worldPointA = _screenToWorldPoint(screenPointA);
        var worldPointB = _screenToWorldPoint(screenPointB);
        var screenX = screenPointB.x - screenPointA.x;
        var worldX = worldPointB.x - worldPointA.x;
        _scale = worldX / screenX;
    }

    public void SetDragRelativeDir(int dir)
    {
        _dragRelativeDir = dir;
    }

    private void UpdateDrag()
    {
        if (!_isClickDown && IsClickDown() && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
        {
            DoPressDown();
        }

        if (_isClickDown && IsClickUp())
        {
            DoPressUp();
        }

        if (_isClickDown)
        {
            DoDrag();
        }
    }

    private void UpdateElastic()
    {
        if (!IsWorking)
            return;
        if (!_isClickDown)
        {
            if (Mathf.Abs(_elasticSpeed) <= 0.01f)
            {
                _elasticSpeed = 0;
            }
            else
            {
                _elasticSpeed = Mathf.Lerp(_elasticSpeed, 0, elasticFactor);
                _cachVector.x = _elasticSpeed;
                localPosition2D = localPosition2D - _cachVector;
            }
        }
    }


    private void DoPressDown()
    {
        _elasticSpeed = 0;
        _prePosition = _scale * GetTouchPos();
        _isClickDown = true;
    }

    private void DoPressUp()
    {
        _isClickDown = false;
        SetElasticSpeed(_cachVector.x);
    }

    private void DoDrag()
    {
        if (!IsWorking)
            return;
        var curPosition = _scale * GetTouchPos();
        var offset = curPosition - _prePosition;
        _cachVector.x = offset.x * speed * _dragRelativeDir;
        _prePosition = curPosition;
        localPosition2D = localPosition2D - _cachVector;
        SetElasticSpeed(_cachVector.x);
    }

    private void SetElasticSpeed(float value)
    {
        if (value != 0)
        {
            _elasticSpeed = value;
        }
    }


    private bool IsClickDown()
    {
#if UNITY_EDITOR
        return Input.GetMouseButtonDown(0);
#else
        {
            if (Input.touchCount > 0 
                && Input.GetTouch(0).phase == TouchPhase.Began 
                && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(Input.touches[0].fingerId))
            {
                return true;
            }
            return false;
        }
#endif
    }

    private bool IsClickUp()
    {
#if UNITY_EDITOR
        return Input.GetMouseButtonUp(0);
#else
            return Input.touchCount == 0;
#endif
    }

    private Vector2 GetTouchPos()
    {
#if UNITY_EDITOR
        return Input.mousePosition;
#else
            return Input.touches[0].position;
#endif
    }

    private float GetDeltaX()
    {
#if UNITY_EDITOR
        return Input.GetAxis("Mouse X");
#else
            return Input.touches[0].deltaPosition.x;
#endif
    }

    public bool IsDragging => _isClickDown;
    public bool IsWorking { get; set; }
}
