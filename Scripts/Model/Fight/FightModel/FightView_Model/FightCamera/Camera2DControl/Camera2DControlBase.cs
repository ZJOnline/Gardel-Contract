using UnityEngine;

public class Camera2DControlBase : MonoBehaviour
{
    protected Camera2D _camera;
    public void SetCamera(Camera2D camera)
    {
        _camera = camera;
    }

    protected Vector2 localPosition2D
    {
        get
        {
            return _camera.localPosition2D;
        }
        set
        {
            _camera.localPosition2D = value;
        }
    }
}
