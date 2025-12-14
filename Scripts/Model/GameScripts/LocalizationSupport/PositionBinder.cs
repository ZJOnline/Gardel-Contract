using GPCommon;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PositionBinder : MonoBehaviour
{
    public Transform Target;
    [SerializeField]
    private float angle;
    [SerializeField]
    private Transform angleReleativeGo;

    [SerializeField]
    public GameObject angleSelGo;
    [SerializeField]
    private float angleSel_min;
    [SerializeField]
    private float angleSel_max;

    public int HitAudioId = 30;

    private void Update()
    {
        if (Target == null) return;

        transform.position = Target.position;
        angle = Vector2.Angle(angleReleativeGo.position, Target.position);
        if (angle >= angleSel_min && angle <= angleSel_max)
        {
            if (HitAudioId!=0 && angleSelGo != null && !angleSelGo.activeSelf)
                AudioPlayer.PlaySFX(HitAudioId, false);

            angleSelGo?.SetActiveEx(true);
        }
        else
        {
            angleSelGo?.SetActiveEx(false);
        }
    }

    [ContextMenu("Test")]
    public void Test()
    {
        Update();
    }
}
