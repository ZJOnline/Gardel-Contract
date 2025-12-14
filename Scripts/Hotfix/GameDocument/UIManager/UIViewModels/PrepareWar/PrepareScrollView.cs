using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ETModel;
using System;

public class PrepareScrollView : UIControllerBase
{
    [UIFieldInit("PrepareWarGrid")]
    public GameObject PrepareWarGrid;

    [UIFieldInit("PrepareScrollView")]
    public ScrollRect srcollRect;

    private List<PrepareWarItem> items;


    public delegate void OnItemDragHandle(BaseEventData eventData, PrepareWarItem sender);
    public event OnItemDragHandle OnItemDrag;

    public delegate void OnItemEndDragHandle(BaseEventData eventData, PrepareWarItem sender);
    public event OnItemEndDragHandle OnItemEndDrag;

    public delegate void OnItemBeginDragHandle(BaseEventData eventData, PrepareWarItem sender);
    public event OnItemBeginDragHandle OnItemBeginDrag;

    protected override void OnAwake()
    {
        items = new List<PrepareWarItem>();
    }

    public void InitGrid(int count)
    {
        foreach (var item in items)
        {
            item.Dispose();
        }
        items.Clear();
        for (int i = 0; i < count; i++)
        {
            PrepareWarItem item = CreateChildController<PrepareWarItem>(PrepareWarItem.AssetList.PrepareWarItem, PrepareWarGrid.transform);
            item.OnItemDrag += Item_OnItemDrag;
            item.OnItemBeginDrag += Item_OnItemBeginDrag;
            item.OnItemEndDrag += Item_OnItemEndDrag;
            items.Add(item);
        }
    }


    private void Item_OnItemEndDrag(BaseEventData eventData, PrepareWarItem sender)
    {
        OnItemEndDrag?.Invoke(eventData, sender);
    }

    private void Item_OnItemBeginDrag(BaseEventData eventData, PrepareWarItem sender)
    {
        OnItemBeginDrag?.Invoke(eventData, sender);
    }

    private void Item_OnItemDrag(BaseEventData eventData, PrepareWarItem sender)
    {
        OnItemDrag?.Invoke(eventData, sender);
    }
}
