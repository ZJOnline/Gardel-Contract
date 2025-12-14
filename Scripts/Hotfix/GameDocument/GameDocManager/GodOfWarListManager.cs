using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExcelModelBase;
using Excel;
using ETHotfix.Proto;
using ETModel;
using System.Linq;

namespace ETHotfix.GameManager
{
    public class GodOfWarListManager : GameDocManagerBase
    {
        public enum SubView { EntranceView = 1, WinView, PassView, PeakView };//索引从1开始，与配置表id对应；榜单类型；只在客户端使用（配合配置表）
        private MultiKeyDictionary<GodOfWarViewConfig> dicViewConfig;
        public List<GodOfWarViewConfig> ListConfig { get { return this.dicViewConfig.ToList(); } }//配置信息
        public enum WorshipType { Win = 1, Score = 2, Duel = 3 }; //已膜拜过的榜单的类型（历史遗留problem）
        public List<int> Worshiped = new List<int>();
        public Action OnReset2NewDay;
        public override void Reset() 
        {
            Worshiped.Clear();
        }
        public void Reset2NewDayData()
        {
            Worshiped.Clear();
            OnReset2NewDay?.Invoke();
        }
        protected override void OnInit()
        {
            this.dicViewConfig = GameDocument.Instance.ExcelLoader.GetExcelData<GodOfWarViewConfig>();
        }

        public async ETTask<IList<CrossArenaRankItem>> CsCrossArenaRank(CrossArenaRankType type, int arenaId = 0)
        {
            SC_CrossArenaRank response = await MessageSendHelper.CsCrossarenarank(new CS_CrossArenaRank() { Rank = type ,AreaId = arenaId });
            if (response.Ranks != null)
            {
                //保存已膜拜过的排行榜
                for (int i = 0, count = response.NoteAward.count; i < count; i++)
                {
                    int rankType = response.NoteAward[i];
                    if (!Worshiped.Contains(rankType))
                    {
                        Worshiped.Add(rankType);
                    }
                }
                return response.Ranks;
            }
            else
            {
                Debug.LogError("排行榜协议返回错误");
            }
            return null;
        }


        public async ETTask CsCrossArenaNoteWorship(CrossArenaNoteType _type)
        {
            SC_CrossArenaNoteWorship response = await MessageSendHelper.CsCrossarenanoteworship(new CS_CrossArenaNoteWorship() { Type = _type });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                this.UpdateWorshipBtn(response.Type);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        private void UpdateWorshipBtn(CrossArenaNoteType _type)
        {
            switch (_type)
            {
                case CrossArenaNoteType.ContWin:
                    GameDocument.Instance.UIManager.GetUIViewModel<GodOfWarListWinView>().WorshipButton_ButtonEx.interactable = false;
                    break;
                case CrossArenaNoteType.InsPass:
                    GameDocument.Instance.UIManager.GetUIViewModel<GodOfWarListPassView>().WorshipButton_ButtonEx.interactable = false;
                    break;
                case CrossArenaNoteType.TopFirst:
                    GameDocument.Instance.UIManager.GetUIViewModel<GodOfWarListPeakView>().WorshipButton_ButtonEx.interactable = false;
                    break;
            }
        }

    }
}
