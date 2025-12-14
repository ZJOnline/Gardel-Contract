using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("TitlePropertyIntroView", EnumUIType.Window)]
    public partial class TitlePropertyIntroView : UIViewModelBase
    {
        List<Vector2Int> sumPropertyList = new List<Vector2Int>();
        TitleManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.TitleManager;
        }
        protected override void OnShow()
        {
            if (GameDocument.Instance.TitleManager.UnLockTiles.Count == 0)
            {
                content_UIControlPool.UpdateList<List<int>, PropertyItem>(null);
                Empty.gameObject.SetActive(true);
            }
            else
            {
                manager.GetTitlesProperty(manager.UnLockTiles.Keys.ToList(), sumPropertyList);
                content_UIControlPool.UpdateList<Vector2Int, PropertyItem>(sumPropertyList);
                Empty.gameObject.SetActive(false);
            }
        }
        protected override void OnHide()
        {
           
        }
    }
}