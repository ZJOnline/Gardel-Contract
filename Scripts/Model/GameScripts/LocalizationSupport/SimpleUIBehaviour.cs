using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class SimpleUIBehaviour : UIBehaviour, IIgnoreUIGenCode
{
    public event System.Action SizeChangeAction;
    protected override void OnRectTransformDimensionsChange()
    {
        base.OnRectTransformDimensionsChange();
        SizeChangeAction?.Invoke();
    }
}
