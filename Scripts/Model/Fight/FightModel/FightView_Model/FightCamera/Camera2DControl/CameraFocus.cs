using UnityEngine;

public class CameraFocus : Camera2DControlBase
{
    public enum FocusState
    {
        Null,
        Focus,
        UnFocus,
    }

    private const float MinDiff = 0.01f;
    private const float DefaultFocusFactor = 0.1f;
    private FocusState _state;
    private Vector3 _targetPos;
    private float _targetZoom;
    private float _focusFactor;

    private void OnDisable()
    {
        _state = FocusState.Null;
    }

    private void Update()
    {
        if (_state == FocusState.Null)
            return;
        if (_state == FocusState.Focus)
        {
            UpdateFocus();
        }
        else
        {
            UpdateUnFocus();
        }
    }

    private void UpdateFocus()
    {
        if (Mathf.Abs(localPosition2D.x - _targetPos.x) < MinDiff && Mathf.Abs(localPosition2D.y - _targetPos.y) < MinDiff && Mathf.Abs(_camera.zoom - _targetZoom) < MinDiff)
        {
            _state = FocusState.Null;
            localPosition2D = _targetPos;
            _camera.zoom = _targetZoom;
        }
        else
        {
            localPosition2D = Vector2.Lerp(localPosition2D, _targetPos, _focusFactor);
            _camera.zoom = Mathf.Lerp(_camera.zoom, _targetZoom, _focusFactor);
        }
    }

    private void UpdateUnFocus()
    {
        if (Mathf.Abs(localPosition2D.y - 0) < MinDiff && Mathf.Abs(_camera.zoom - _targetZoom) < MinDiff)
        {
            _state = FocusState.Null;
            localPosition2D = new Vector2(localPosition2D.x, 0);
            _camera.zoom = _targetZoom;
        }
        else
        {
            localPosition2D = Vector2.Lerp(localPosition2D, new Vector2(localPosition2D.x, 0), _focusFactor);
            _camera.zoom = Mathf.Lerp(_camera.zoom, _targetZoom, _focusFactor);
        }
    }

    public void SmoothFocus(Vector2 targetPos, float targetZoom, float interpolates)
    {
        _state = FocusState.Focus;
        _targetPos = _camera.ClampCameraPos(targetPos);
        _targetZoom = _camera.ClampCameraZoom(targetZoom);
        _focusFactor = interpolates <= 0 ? DefaultFocusFactor : interpolates;
    }

    public void SmoothUnfocus(float targetZoom, float interpolates)
    {
        _state = FocusState.UnFocus;
        _targetZoom = targetZoom;
        _focusFactor = interpolates <= 0 ? DefaultFocusFactor : interpolates;
    }

    public void Focus(Vector2 targetPos, float targetZoom)
    {
        _state = FocusState.Null;
        localPosition2D = targetPos;
        _camera.zoom = targetZoom;
    }

    public void Unfocus(float targetZoom)
    {
        _state = FocusState.Null;
        localPosition2D = new Vector2(localPosition2D.x, 0);
        _camera.zoom = targetZoom;
    }
}
