using UnityEngine;

[RequireComponent(typeof(Camera))]
public class Camera2D : MonoBehaviour
{
    #region Variables
    private Camera m_Camera;
    [SerializeField] Rect m_CameraLimits = new Rect(-500, -500, 1000, 1000);
    private Transform _trans;
    #endregion

    private void Awake()
    {
        _trans = transform;
    }

    #region Properties
    public Camera gameCamera
    {
        get
        {
            if (m_Camera == null)
            {
                m_Camera = GetComponent<Camera>();
            }
            return m_Camera;
        }
    }

    //public Vector2 position2D
    //{
    //    get
    //    {
    //        return new Vector2(_trans.position.x, _trans.position.y);
    //    }
    //    set
    //    {
    //        Vector2 viewSize = new Vector2(zoom * gameCamera.aspect, zoom);
    //        _trans.position = new Vector3(Mathf.Clamp(value.x, cameraLimits.xMin + viewSize.x, cameraLimits.xMax - viewSize.x),
    //                                            Mathf.Clamp(value.y, cameraLimits.yMin + viewSize.y, cameraLimits.yMax - viewSize.y),
    //                                            _trans.position.z);
    //    }
    //}

    //public Vector2 localPosition2D
    //{
    //    get
    //    {
    //        return new Vector2(_trans.localPosition.x, _trans.localPosition.y);
    //    }
    //    set
    //    {
    //        if (_trans.parent == null)
    //        {
    //            position2D = value;
    //        }
    //        else
    //        {
    //            Vector3 parentPosition = _trans.parent.position;
    //            position2D = value + new Vector2(parentPosition.x, parentPosition.y);
    //        }
    //    }
    //}

    public Vector2 localPosition2D
    {
        get
        {
            return new Vector2(_trans.localPosition.x, _trans.localPosition.y);
        }
        set
        {
            _trans.localPosition = ClampCameraPos(value);
        }
    }

    public float zoom
    {
        get
        {
            return gameCamera.orthographicSize;
        }
        set
        {
            gameCamera.orthographicSize = Mathf.Min(value, MaximumZoom(cameraLimits.size));
            localPosition2D = localPosition2D;
        }
    }

    public Rect cameraLimits
    {
        get
        {
            return m_CameraLimits;
        }
        set
        {
            m_CameraLimits = value;
            zoom = zoom;
        }
    }
    #endregion


    #region Public Functions
    public float MaximumZoom(Vector2 size)
    {
        size /= 2f;
        return Mathf.Min(size.x / gameCamera.aspect, size.y);
    }

    public float WorldToZoom(Vector2 size)
    {
        size /= 2f;
        return Mathf.Max(size.x / gameCamera.aspect, size.y);
    }

    public float ClampCameraPosX(float x)
    {
        float viewWidth = zoom * gameCamera.aspect;
        float newX = Mathf.Clamp(x, cameraLimits.xMin + viewWidth, cameraLimits.xMax - viewWidth);
        return newX;
    }

    public float ClampCameraPosY(float y)
    {
        float viewHeight = zoom;
        float newY = Mathf.Clamp(y, cameraLimits.yMin + viewHeight, cameraLimits.yMax - viewHeight);
        return newY;
    }

    public Vector3 ClampCameraPos(Vector2 pos)
    {
        Vector2 viewSize = new Vector2(zoom * gameCamera.aspect, zoom);
        var clampPos = new Vector3(Mathf.Clamp(pos.x, cameraLimits.xMin + viewSize.x, cameraLimits.xMax - viewSize.x),
                                            Mathf.Clamp(pos.y, cameraLimits.yMin + viewSize.y, cameraLimits.yMax - viewSize.y),
                                            _trans.localPosition.z);
        return clampPos;
    }

    public float ClampCameraZoom(float zoom)
    {
        return Mathf.Min(zoom, MaximumZoom(cameraLimits.size));
    }
    #endregion

    #region Static Functions
    public static float MaximumZoom(Vector2 size, float aspectRatio)
    {
        size /= 2f;
        return Mathf.Min(size.x / aspectRatio, size.y);
    }
    #endregion

    #region Editor
#if UNITY_EDITOR
    Vector3 m_LastPos = Vector3.zero;
    float m_LastZoom = 5f;

    const float MINIMUM_CAMERA_LIMITS_SIZE = 1f;
    const string MESSAGE_REQUIRE_ORTHOGRAPHIC = "The camera used for Camera2D must be set to orthographic.";

    void Update()
    {
        if (!Application.isPlaying)
        {
            //If the camera moves or zooms in the unity editor, the camera checks if it has been set outside the camera limits
            if ((m_LastPos != _trans.localPosition || m_LastZoom != gameCamera.orthographicSize))
            {
                //Clamp the camera's view to be within the camera limits while in the editor
                zoom = gameCamera.orthographicSize;

                //Save the last position and zoom
                m_LastPos = _trans.localPosition;
                m_LastZoom = gameCamera.orthographicSize;
            }
        }
    }

    void Reset()
    {
        gameCamera.orthographic = true;
    }

    void OnValidate()
    {
        //Make sure the camera is set to orhographic in the editor
        if (gameCamera.orthographic == false)
        {
            gameCamera.orthographic = true;
            Debug.Log(MESSAGE_REQUIRE_ORTHOGRAPHIC);
        }

        //The camera limits cannot have the minimum greater than the maximum, or a minimum that would cause a camera error
        m_CameraLimits.width = Mathf.Max(MINIMUM_CAMERA_LIMITS_SIZE, m_CameraLimits.width);
        m_CameraLimits.height = Mathf.Max(MINIMUM_CAMERA_LIMITS_SIZE, m_CameraLimits.height);
    }

    [ContextMenu("Set Origin To (0, 0)")]
    void SetLocalPositionToZero()
    {
        if (_trans.parent != null)
        {
            localPosition2D = _trans.parent.localPosition;
        }
        else
        {
            localPosition2D = Vector2.zero;
        }
    }

    [ContextMenu("Log Maximum Zoom")]
    void LogMaximumZoom()
    {
        Debug.Log(MaximumZoom(cameraLimits.size, gameCamera.aspect));
    }
#endif
    #endregion
}
