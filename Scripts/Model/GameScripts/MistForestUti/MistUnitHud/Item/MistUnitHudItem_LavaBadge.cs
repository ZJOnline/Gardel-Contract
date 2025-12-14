using GameCore.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MistUnitHudItem_LavaBadge : MistUnitHudItem
{
    public GameObject BadgeIcon;
    private List<GameObject> _badgeList;

    protected override void Awake()
    {
        base.Awake();
        _badgeList = new List<GameObject>();
        _badgeList.Add(BadgeIcon);
    }

    public void SetCount(int count)
    {
        for (var i = 0; i < count; i++)
        {
            if (_badgeList.Count > i)
            {
                _badgeList[i].SetActive(true);
            }
            else
            {
                var badge = GameObject.Instantiate(BadgeIcon);
                GameObjectUtil.AttachChild(_trans.gameObject, badge);
                _badgeList.Add(badge);
            }
        }
        for (var i = count; i < _badgeList.Count; i++)
        {
            _badgeList[i].SetActive(false);
        }
    }
}
