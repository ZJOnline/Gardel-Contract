using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETHotfix.GameManager;
using ETModel;
using ETHotfix.Proto;
using System;

namespace ETHotfix
{
    [UIViewModel("ExploreEventView", EnumUIType.Window)]
    public partial class ExploreEventView : UIViewModelBase
    {
        private PatrolManager manager;
        private PatrolPoint patroPoint;

        private StrLib strLib;
        private bool isButton = true;
        private ExploreEventClose close;

        public PatrolSearchEvent patrolSearchEvent;

        [UIFieldInit("PatrolEventItems")]
        List<PatrolEventItem> eventItems;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PatrolManager;
            strLib = GameDocument.Instance.StrLib;
        }
        protected override void OnShow()
        {
            isButton = true;
        }

        public void LoadExploreEventViewData(PatrolPoint patrolPoint)
        {
            this.patroPoint = patrolPoint;
            for (int i = 0; i < eventItems.Count; i++)
            {
                eventItems[i].ClickAction = OnClickItem;
                eventItems[i].SetEvent(patrolPoint.ExploreStatus[i], i + 1);
            }
        }
        private void OnClickItem(int index)
        {
            isButton = false;
            patrolSearchEvent = (PatrolSearchEvent)index;
            Explore(patrolSearchEvent);
            this.Hide();
        }


        private async void Explore(PatrolSearchEvent patrolSearchEvent)
        {
            await manager.PatrolExplore(patroPoint, patrolSearchEvent);
        }
    }
}