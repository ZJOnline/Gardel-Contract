using System;
using UnityEngine;
using UnityEngine.UI;

public class ImageBundleRef : MonoBehaviour
{
    public Action<string, int, Component> OnDestroyCallback;
    public Component HostComponent;

    private string _bundleName;
    private int _refCount;
    private bool isClosed;


    private void OnDestroy()
    {
        if (!isClosed)
            UnloadCurBundle();
    }

    private void OnApplicationQuit()
    {
        isClosed = true;
    }

    public string BundleName
    {
        get
        {
            return _bundleName;
        }
        set
        {
            if(_bundleName == value)
            {
                _refCount++;
            }
            else
            {
                if(!string.IsNullOrEmpty(_bundleName))
                {
                    UnloadCurBundle();
                }
                _bundleName = value;
                _refCount = 1;
            }
        }
    }

    private void UnloadCurBundle()
    {
        OnDestroyCallback?.Invoke(_bundleName, _refCount, HostComponent);
    }
}
