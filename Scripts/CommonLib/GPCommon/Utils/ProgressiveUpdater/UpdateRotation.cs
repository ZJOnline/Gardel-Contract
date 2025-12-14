using GPCommon;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateRotation : MonoBehaviour
{
    public Vector3 rotationEnd;
    public Vector3 rotationBegin;
    public AnimationCurve rotationCurve;

    [ContextMenu("SaveAsEndRotation")]
    public void SaveAsEndRotation()
    {
        rotationEnd = transform.eulerAngles;
    }

    [ContextMenu("SaveAsBeginRotation")]
    public void SaveAsBeginRotation()
    {
        rotationBegin = transform.eulerAngles;
    }

    void Awake()
    {
        gameObject.GetComponent<ProgressiveUpdater>().OnProgressUpdate += OnProgressUpdate;
    }

    private void OnProgressUpdate(float progress)
    {
        transform.eulerAngles = Vector3.LerpUnclamped(rotationBegin, rotationEnd, rotationCurve.Evaluate(progress));
    }
}