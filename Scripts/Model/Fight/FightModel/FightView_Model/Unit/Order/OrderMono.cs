using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderMono : MonoBehaviour
{
    private int _curOrder;
    private int _realOrder;
    private Transform _trans;
    private Renderer[] _renderers;
    void Start()
    {
        _trans = transform;
        _renderers = gameObject.GetComponentsInChildren<Renderer>(true);
    }

    // Update is called once per frame
    void Update()
    {
        _realOrder = PosToOrder();
        if (_curOrder != _realOrder)
        {
            SetOrder();
            _curOrder = _realOrder;
        }
    }

    private int PosToOrder()
    {
        float y = _trans.position.y;
        return -Mathf.RoundToInt(y * 100);
    }

    private void SetOrder()
    {
        if(_renderers != null)
        {
            foreach (Renderer render in _renderers)
            {
                render.sortingOrder = _realOrder;
            }
        }
    }

    public void RefreshRenders()
    {
        _renderers = gameObject.GetComponentsInChildren<Renderer>(true);
        SetOrder();
    }
}
