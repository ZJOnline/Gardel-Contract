using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class StretchSpriteRender : MonoBehaviour
{
    [SerializeField]
    private Camera m_camera;
    [SerializeField]
    private SpriteRenderer m_sr;

    public bool AutoStretch;

    private void Start()
    {
        Update();
    }

    private void Update()
    {
        if (AutoStretch) CalcStretch();
    }

    [ContextMenu("Stretch")]
    void CalcStretch()
    {
        var zDist = transform.position.z - m_camera.transform.position.z;
        var camCorners = GetCameraCorners(zDist);
        var srCorners = GetSpRenderConers();

        Vector2 camRect = camCorners[1] - camCorners[2];
        Vector2 srRect = srCorners[1] - srCorners[2];

        Vector2 scale = camRect / srRect;

        transform.localScale = scale;
    }

    Vector2[] GetSpRenderConers()
    {
        Vector2[] corners = new Vector2[4];

        var pixelPerUnit = m_sr.sprite.pixelsPerUnit;
        var xOffset = m_sr.sprite.rect.width / pixelPerUnit / 2;
        var yOffset = m_sr.sprite.rect.height / pixelPerUnit / 2;

        var centerPos = (Vector2)transform.position;

        //UpperLeft
        corners[0] = centerPos + new Vector2(-xOffset, yOffset);
        //UpperRight
        corners[1] = centerPos + new Vector2(xOffset, yOffset);
        //LowLeft
        corners[2] = centerPos + new Vector2(-xOffset, -yOffset);
        //LowRight
        corners[3] = centerPos + new Vector2(xOffset, -yOffset);

        return corners;
    }

    Vector3[] GetCameraCorners(float distance)
    {
        var tx = m_camera.transform;

        Vector3[] corners = new Vector3[4];

        float halfFOV = (m_camera.fieldOfView * 0.5f) * Mathf.Deg2Rad;
        float aspect = m_camera.aspect;

        float height = distance * Mathf.Tan(halfFOV);
        float width = height * aspect;

        // UpperLeft
        corners[0] = tx.position - (tx.right * width);
        corners[0] += tx.up * height;
        corners[0] += tx.forward * distance;

        // UpperRight
        corners[1] = tx.position + (tx.right * width);
        corners[1] += tx.up * height;
        corners[1] += tx.forward * distance;

        // LowerLeft
        corners[2] = tx.position - (tx.right * width);
        corners[2] -= tx.up * height;
        corners[2] += tx.forward * distance;

        // LowerRight
        corners[3] = tx.position + (tx.right * width);
        corners[3] -= tx.up * height;
        corners[3] += tx.forward * distance;

        return corners;
    }
}
