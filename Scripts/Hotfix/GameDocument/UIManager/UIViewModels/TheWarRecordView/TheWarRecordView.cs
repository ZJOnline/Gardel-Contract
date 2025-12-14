using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GameClass;
using ETHotfix.GameManager;
using System.Linq;
using System;

namespace ETHotfix
{
    [UIViewModel("TheWarRecordView", EnumUIType.Window)]
    public partial class TheWarRecordView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            OnRecordUpdated();

            GameDocument.Instance.MinecraftManager.OnFightRecordUpdated += OnRecordUpdated;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MinecraftManager.OnFightRecordUpdated -= OnRecordUpdated;
        }

        private void OnRecordUpdated()
        {
            var RecordList = new List<TheWarRecordData>(GameDocument.Instance.TheWarManager.RecordList);
            RecordList = RecordList.OrderByDescending(d => d.RecordTime).ToList();
            DateTime timeStamp = default;
            for (int i = 0; i < RecordList.Count; i++)
            {
                var record = RecordList[i];
                if (i == 0 || timeStamp != record.RecordTime.Date)//增加日期分割标签
                {
                    timeStamp = record.RecordTime.Date;
                    RecordList.Insert(i, new TheWarRecordData(timeStamp));
                }
            }

            NoDataTips.gameObject.SetActive(RecordList.Count == 0);
            RecordNode_LoopListView.UpdateList<TheWarRecordData, TheWarRecordItem>
            (this, RecordList);
        }
    }
}
