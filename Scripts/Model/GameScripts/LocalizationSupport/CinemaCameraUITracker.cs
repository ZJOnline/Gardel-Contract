using UnityEngine;

public class CinemaCameraUITracker : MonoBehaviour
{
    public Transform trackTarget;
    public Camera worldCamera;
    public Camera UICamera;
    public Vector3 Offset;

    private RectTransform _parent;
    private void Awake()
    {
        _parent = transform.parent as RectTransform;
    }

    private void LateUpdate()
    {
        if (trackTarget == null) return;
        if (worldCamera == null) return;
        if (UICamera == null) return;

        Vector2 world2ScreenPos = worldCamera.WorldToScreenPoint(trackTarget.position + Offset);
        Vector2 uiPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_parent, world2ScreenPos, UICamera, out uiPos);
        transform.localPosition = uiPos;
    }
}
