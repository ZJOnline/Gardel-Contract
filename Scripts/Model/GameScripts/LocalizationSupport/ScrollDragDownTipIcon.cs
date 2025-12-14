using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollDragDownTipIcon : MonoBehaviour
{
    public ScrollRect Scroll;
    public Image Icon;

    private void Update()
    {
        bool setEnable = false;
        if (Scroll == null || Scroll.viewport == null || Scroll.content == null)
        {
            setEnable = false;
        }
        else if (Scroll.viewport.rect.height < Scroll.content.rect.height)
        {
            setEnable = Scroll.verticalNormalizedPosition > 0;
        }

        Icon.enabled = setEnable;
    }
}
