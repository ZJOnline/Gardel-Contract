using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GameClass;
using ETHotfix.GameManager;
using System.Linq;
using System;
using ETHotfix.Proto;

namespace ETHotfix
{


    public class ArenaRecordData
    {
        private ArenaRecord m_rawData;
        private DateTime m_recordTime;
        public ArenaRecord record => m_rawData;
        /// <summary>
        /// 是否已经展开
        /// </summary>
        public bool HasUnfolded = false;
        ///// <summary> 指示该记录是否仅作为时间标签 </summary>
        //public bool IsTimeSplitData => m_rawData == null;
        ///// <summary> 记录时间 </summary>

        public ArenaRecordData(ArenaRecord record)
        {
            m_rawData = record;
        }
        //public ArenaRecordData(DateTime RecordTime)
        //{
        //    m_recordTime = RecordTime;
        //}
    }
    [UIViewModel("ArenaRecordView", EnumUIType.Window)]
    public partial class ArenaRecordView : UIViewModelBase
    {
        List<ArenaRecordData> RecordList = new List<ArenaRecordData>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            OFightRecordUpdated();

            GameDocument.Instance.ArenaManager.GetRecordAction += OFightRecordUpdated;

            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.ARENARECORD_LEAF);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ArenaManager.GetRecordAction -= OFightRecordUpdated;
        }

        private void OFightRecordUpdated()
        {
            RecordList.Clear();
            foreach (var it in GameDocument.Instance.ArenaManager.arenaRecords)
            {
                RecordList.Add(new ArenaRecordData(it));
            }
            RecordList = RecordList.OrderByDescending(d => d.record.BattleTime).ToList();
            //DateTime timeStamp = default;
            //for (int i = 0; i < RecordList.Count; i++)
            //{
            //    var record = RecordList[i];
            //    if (i == 0 || timeStamp != record.RecordTime.Date)//增加日期分割标签
            //    {
            //        timeStamp = record.RecordTime.ToLocalTime().Date;
            //        RecordList.Insert(i, new ArenaRecordData(timeStamp));
            //    }
            //}

            NoDataTips.gameObject.SetActive(RecordList.Count == 0);
            RecordNode_LoopListView.UpdateList<ArenaRecordData, ArenaRecordItem>
            (this, RecordList);
            RecordNode_LoopListView.MovePanelToItemIndex(0, 0);
        }
    }
}
