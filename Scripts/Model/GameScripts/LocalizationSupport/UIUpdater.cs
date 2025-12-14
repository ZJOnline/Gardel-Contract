using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIUpdater : MonoBehaviour
{
    public event Action UpdateAction;
    public event Action LateUpdateAction;

    // Update is called once per frame
    void Update()
    {
        UpdateAction?.Invoke();
    }

    private void LateUpdate()
    {
        LateUpdateAction?.Invoke();
    }
}
