using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
/// <summary>
/// 用于点击拉到某个位置，到达某个位置显示，反之隐藏 自动设置了movementType（content在scroll范围内则为Clamped不能拖动）
/// </summary>
public class ScrollArrowButton : Button
{
    /// <summary>
    /// 上拉到顶部的NormalizedPosition
    /// </summary>
    public float topPosition;
    public ScrollRect scrollRect;
    private const float minimumZoneError = 0.01f;
    protected override void Awake()
    {
        base.Awake();
        if (scrollRect == null)
            return;
        scrollRect.onValueChanged.AddListener(OnValueChange);
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        UpdateView();
    }
    private void OnValueChange(Vector2 arg0)
    {
        UpdateView();
    }

    private void Update()
    {
        UpdateView();
    }
    private void UpdateView()
    {
        if (!Application.isPlaying)
            return;
        if (scrollRect == null)
            return;
        if (scrollRect.vertical)
        {
            if (scrollRect.content.rect.height < (scrollRect.transform as RectTransform).rect.height)
            {
                gameObject.SetActive(false);
                scrollRect.movementType = ScrollRect.MovementType.Clamped;
                return;
            }
        }
        else if (scrollRect.horizontal)
        {
            if (scrollRect.content.rect.width < (scrollRect.transform as RectTransform).rect.width)
            {
                gameObject.SetActive(false);
                scrollRect.movementType = ScrollRect.MovementType.Clamped;
                return;
            }
        }

        scrollRect.movementType = ScrollRect.MovementType.Elastic;

        if (scrollRect.horizontal)
        {
            gameObject.SetActive(Mathf.Abs(scrollRect.horizontalNormalizedPosition - topPosition) > minimumZoneError);
        }
        else if (scrollRect.vertical)
        {
            gameObject.SetActive(Mathf.Abs(scrollRect.verticalNormalizedPosition - topPosition) > minimumZoneError);
        }
    }
    public override void OnPointerClick(PointerEventData eventData)
    {
        base.OnPointerClick(eventData);
        if (scrollRect == null)
            return;
        if (interactable)
        {
            if (scrollRect.horizontal)
            {
                scrollRect.horizontalNormalizedPosition = topPosition;
            }
            else if (scrollRect.vertical)
            {
                scrollRect.verticalNormalizedPosition = topPosition;
            }
            gameObject.SetActive(false);
        }
    }

}
