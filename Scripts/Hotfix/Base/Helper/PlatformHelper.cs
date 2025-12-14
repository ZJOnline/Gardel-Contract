using ETModel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PlatformHelper
{
    public static Vector3 GetClickPos()
    {
        if (Define.IsEditorMode)
            return Input.mousePosition;
        else
            return Input.GetTouch(0).position;
    }
}
