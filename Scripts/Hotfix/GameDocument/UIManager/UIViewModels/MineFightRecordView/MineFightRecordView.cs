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
    [UIViewModel("MineFightRecordView", EnumUIType.Window)]
    public partial class MineFightRecordView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            MinecraftManager_OnFightRecordUpdated();

            GameDocument.Instance.MinecraftManager.OnFightRecordUpdated += MinecraftManager_OnFightRecordUpdated;

            //GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.PLUNDERRECORD_LEAF);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MinecraftManager.OnFightRecordUpdated -= MinecraftManager_OnFightRecordUpdated;
        }

        private void MinecraftManager_OnFightRecordUpdated()
        {
            var RecordList = new List<MineFightRecordData>(GameDocument.Instance.MinecraftManager.FightRecordList);
            RecordList = RecordList.OrderByDescending(d => d.RecordTime).ToList();
            DateTime timeStamp = default;
            for (int i = 0; i < RecordList.Count; i++)
            {
                var record = RecordList[i];
                if (i == 0 || timeStamp != record.RecordTime.Date)//增加日期分割标签
                {
                    timeStamp = record.RecordTime.Date;
                    RecordList.Insert(i, new MineFightRecordData(timeStamp));
                }
            }

            NoDataTips.gameObject.SetActive(RecordList.Count == 0);
            RecordNode_LoopListView.UpdateList<MineFightRecordData, MineFightRecordItem>
            (this, RecordList);
        }
    }
}
