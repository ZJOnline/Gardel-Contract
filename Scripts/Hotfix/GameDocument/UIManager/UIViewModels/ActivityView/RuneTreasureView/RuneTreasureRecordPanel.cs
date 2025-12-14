using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class RuneTreasureRecordPanel : UIControllerBase
    {
        [UIFieldInit("LoopListScrollView")]
        public UnityEngine.UI.ScrollRect LoopListScrollView_ScrollRect;
        [UIFieldInit("LoopListScrollView")]
        public SuperScrollView.LoopListView LoopListScrollView_LoopListView;

        RuneTreasureManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneTreasureManager;
        }

        public void UpdateRecord()
        {
            int index = 0;
            LoopListScrollView_LoopListView.UpdateList<string, RuneTreasureRecordItem>(this, manager.Records, (s) =>
            {
                s.SetIndex(index);
                index++;
            });
        }

        protected override void OnShow()
        {
            manager.RecordUpdate += UpdateRecord;
            UpdateRecord();

        }
        protected override void OnHide()
        {
            manager.RecordUpdate -= UpdateRecord;
        }
    }
}