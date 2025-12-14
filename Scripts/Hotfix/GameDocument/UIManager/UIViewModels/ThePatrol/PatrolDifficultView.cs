using ETHotfix.GameManager;
using Excel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using System;
using UnityEngine.EventSystems;
using ETHotfix.Proto;

namespace ETHotfix
{
    [Obsolete("取消掉了巡逻队难度")]
    [UIViewModel("PatrolDifficultView", EnumUIType.Page)]
    public partial class PatrolDifficultView : UIViewModelBase
    {
        //protected override void OnAwake()
        //{
        //    base.OnAwake();
        //    for (int i = 0; i < GameDocument.Instance.PatrolManager.PatrolLvlCfgs.ToList().Count; i++)
        //    {
        //        if (gradeDifficultys.Count > i)
        //        {
        //            PatrolDifficultItem difficultItem = CreateChildController<PatrolDifficultItem>("PatrolDifficultItem", gradeDifficultys[i].transform);
        //            difficultItem.SetItem(i + 1);
        //        }
        //    }
        //    back_ButtonEx.onClick.Add(() =>
        //    {
        //        GameDocument.Instance.UIManager.ShowUI<MainView>();
        //    });
        //    currencyBar.SetType(MoneyType.Item, null, (int)ItemIDEnum.MiJingJuan);
        //}
        //private void OnInitPatrolMap()
        //{
        //    Hide();
        //    var view = GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>();
        //    view.SetBestTeam();
        //    view.HideActin = () => GameDocument.Instance.UIManager.ShowUI<ThePatrolMapView>();
        //}

        //protected override void OnShow()
        //{
        //    base.OnShow();
        //    GameDocument.Instance.PatrolManager.PatrolMapHandles += OnInitPatrolMap;

        //}
        //protected override void OnHide()
        //{
        //    base.OnHide();
        //    GameDocument.Instance.PatrolManager.PatrolMapHandles -= OnInitPatrolMap;
        //}
    }


}