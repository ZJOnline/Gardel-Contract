using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollArrow : MonoBehaviour
{
    public bool isHorizontal = true;
    public bool isVertical = false;
    public bool isLeftOrDown = true;
    public ScrollRect scrollRect;
    public GameObject arrow;
    RectTransform cotentRect;
    RectTransform scrollRectTrans;
    [Header("误差值")]
    public float minimumZoneError = 0.02f;
    [Tooltip("当content只比scorllview大该值时，隐藏arrow")]
    public float disableMinNumber = 10f;
    // Start is called before the first frame update
    void Start()
    {
        cotentRect = scrollRect.content;
        scrollRectTrans = scrollRect.transform as RectTransform;
    }
    
    // Update is called once per frame
    void Update()
    {
        if (arrow != null)
        {
            if (isVertical)
            {
                if (cotentRect.rect.height <= scrollRectTrans.rect.height || (cotentRect.rect.height - scrollRectTrans.rect.height <= disableMinNumber))
                {
                    arrow.SetActive(false);
                }
                else
                {
                    if (isLeftOrDown)
                    {
                        arrow.SetActive(scrollRect.verticalNormalizedPosition > minimumZoneError);
                    }
                    else
                    {
                        arrow.SetActive(scrollRect.verticalNormalizedPosition < (1 - minimumZoneError));
                    }
                }
            }
            else if (isHorizontal)
            {
                if (cotentRect.rect.width <= scrollRectTrans.rect.width || (cotentRect.rect.width - scrollRectTrans.rect.width <= disableMinNumber))
                {
                    arrow.SetActive(false);
                }
                else
                {
                    if (isLeftOrDown)
                    {
                        arrow.SetActive(scrollRect.horizontalNormalizedPosition > minimumZoneError);
                    }
                    else
                    {
                        arrow.SetActive(scrollRect.horizontalNormalizedPosition < (1 - minimumZoneError));
                    }
                }
            }

        }
    }
}
