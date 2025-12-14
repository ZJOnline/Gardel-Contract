using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    [UIViewModel("CrazyDuelSelectBuffView", EnumUIType.Window)]
    public partial class CrazyDuelSelectBuffView : UIViewModelBase
    {
     
        List<SelectBuffData> AllBuffList = new List<SelectBuffData>();
        protected override void OnAwake()
        {
            Btn_YellowSmall_ButtonEx.onClick.Add(()=> 
            {
                List<int> tempBuffs = new List<int>();
                foreach (var item in AllBuffList)
                {
                    if (item.Selected)
                    {
                        tempBuffs.Add(item.buffId);
                    }
                }
                CallBack?.Invoke(tempBuffs);
                Hide();
            });

            Btn_Close.onClick.Add(() => { Hide();});
        }
        private int SelectNum;
        private int limit;
        private Action<List<int>> CallBack;
        public void SetData(List<int> selectBuffs,int limitNum,Action<List<int>> callBack)
        {
            CallBack = callBack;
            SelectNum = 0;
            limit = limitNum;
            AllBuffList.Clear();
            foreach (var item in GameDocument.Instance.CrazyDuelManager.CrazyDuelCfg.buffpool)
            {
                var isSelected  = selectBuffs.Contains(item);
                if (isSelected)
                {
                    SelectNum++;
                }
                AllBuffList.Add(new SelectBuffData() { buffId = item, Selected = isSelected});
            }
            NumLimt_Text.text = $"{limitNum.MaxColorByConCom(SelectNum)}";
            LoopListScrollView_LoopListView.UpdateList<SelectBuffData, CrazyDuelSelectBuffItem>(this, AllBuffList,(item)=> 
            item.ClickAction=Selected);
        }

        protected override void OnHide()
        {
          
        }

        private void Selected(CrazyDuelSelectBuffItem obj)
        {
            var select = !obj.curData.Selected;
            if (select&& SelectNum>=limit)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000921]);
                return;
            }
            obj.curData.Selected = select;
            SelectNum=select? SelectNum+1:SelectNum-1;
            obj.Refresh();
            NumLimt_Text.text = $"{limit.MaxColorByConCom(SelectNum)}";
        }
    }

    public class SelectBuffData
    {
        public int buffId;
        public bool Selected;
    }
}
