using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using ExcelModelBase;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    [UIViewModel("CrazyDuelSelectBuffNewView", EnumUIType.Window)]
    public partial class CrazyDuelSelectBuffNewView : UIViewModelBase
    {
        List<BuffNewInfo> buffNewInfos = new List<BuffNewInfo>();
        private MultiKeyDictionary<CrossArenaLvCfg> crossArenaLvCfg;

        //private CrazyDuelTeamSet CurteamSet;

        private int BufflimitNum;
        private int SelectNum;
        private List<CrazyDuelSelectBuffNewViewItem> selectlist = new List<CrazyDuelSelectBuffNewViewItem>();
        protected override void OnAwake()
        {
            crossArenaLvCfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaLvCfg>();
        }

        protected override void OnClickMask()
        {
            Hide();
        }

        protected override void OnShow()
        {
        }
        //public void SetData(CrazyDuelTeamSet teamSet)
        //{
        //    var config = GameDocument.Instance.CrazyDuelManager.GetCrazyDuelDanConfig();
        //    BufflimitNum = config != null ? config.buffnum : 0;
        //    SelectNum = 0;
        //    CurteamSet = teamSet;
        //    buffNewInfos.Clear();
        //    foreach (CrazyDuelDan item in GameDocument.Instance.CrazyDuelManager.CrazyDuelDans)
        //    {

        //        foreach (var buffid in item.buffpool)
        //        {
        //            if (item.dan<=GameDocument.Instance.ContestArenaManager.CrossArenaInfo.SceneId  && teamSet.BuffId.Contains(buffid))
        //            {
        //                SelectNum++;
        //            }
        //            buffNewInfos.Add(new BuffNewInfo() { BuffId = buffid, NeedArenaLv = item.dan, isSelect = item.dan <= GameDocument.Instance.ContestArenaManager.CrossArenaInfo.SceneId && teamSet.BuffId.Contains(buffid) });
        //        }
        //    }
        //    NumLimt_Text.text = $"{BufflimitNum.MaxColorByConCom(SelectNum)}";
        //    LoopListScrollView_LoopListView.UpdateList<BuffNewInfo, CrazyDuelSelectBuffNewViewItem>(this, buffNewInfos, (item) =>
        //     item.ClickAction = Selected);
        //}

        Action<int> action;

        public void SetData(List<int> buffidpool, Action<int> selectBuffAction)
        {
            action = selectBuffAction;
            BufflimitNum = 1;
            SelectNum = 0;
            selectlist.Clear();
            NumLimt_Text.text = $"{BufflimitNum.MaxColorByConCom(SelectNum)}";
            buffNewInfos.Clear();
            for (int i = 0; i < buffidpool.Count; i++)
            {
                buffNewInfos.Add(new BuffNewInfo() { BuffId = buffidpool[i], NeedArenaLv = 0, isSelect = false});
            }
            LoopListScrollView_LoopListView.UpdateList<BuffNewInfo, CrazyDuelSelectBuffNewViewItem>(this, buffNewInfos, (item) =>
             item.ClickAction = Selected);
        }

        private void Selected(CrazyDuelSelectBuffNewViewItem obj)
        {
            if (selectlist.Contains(obj))
            {
                obj.curData.isSelect = false;
                SelectNum -= 1;
                NumLimt_Text.text = $"{BufflimitNum.MaxColorByConCom(SelectNum)}";
                obj.Refresh();
                selectlist.Remove(obj);
            }
            else
            {
                if(selectlist.Count >= BufflimitNum)
                {
                    selectlist[0].curData.isSelect = false;
                    SelectNum -= 1;
                    selectlist[0].Refresh();
                    selectlist.RemoveAt(0);
                }
                SelectNum += 1;
                obj.curData.isSelect = true;
                obj.Refresh();
                selectlist.Add(obj);
                NumLimt_Text.text = $"{BufflimitNum.MaxColorByConCom(SelectNum)}";
            }
        }

        //protected override void OnHide()
        //{
        //    List<int> aaa = new List<int>();
        //    foreach (var item in buffNewInfos)
        //    {
        //        if (item.isSelect)
        //        {
        //            aaa.Add(item.BuffId);
        //        }
        //    }
        //    GameDocument.Instance.CrazyDuelManager.UpDateCrazyDuelTeamBuff(CurteamSet.Floor, aaa);

        //}

        protected override void OnHide()
        {
            foreach (var item in buffNewInfos)
            {
                if (item.isSelect)
                {
                    action?.Invoke(item.BuffId);
                    break;
                }
            }

        }
    }

    public class BuffNewInfo
    {
        public int BuffId;
        public int NeedArenaLv;
        public bool isSelect;
    }
}
