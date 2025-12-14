using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("ThePatroSweepView", EnumUIType.Window)]
    public partial class ThePatroSweepView : UIViewModelBase
    {

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Button_ButtonEx.onClick.Add(OnSweep);
        }

        protected override void OnShow()
        {
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<MonsterDifficulty>()["id"][Mathf.Max(1, GameDocument.Instance.MainLineManager.LastOperationt)];
            List<RewardView> rvlist = new List<RewardView>();
            for (int i = 0; i < config.patrolsweepreward.Count; i++)
            {
                rvlist.Add(new RewardView(config.patrolsweepreward[i]));
            }
            int featId = GameDocument.Instance.GameConfig.featidlist[2];
            int count = GameDocument.Instance.GameConfig.patrol_sweep;
            rvlist.Add(new RewardView(RewardTypeEnum.RteItem, featId, count));//Ìí¼Ó¹¦Ñ«½±Àø

            ScrollView_LoopListView.UpdateList<RewardView, RewardViewItem>(this, rvlist);
            consumeBar_ConsumeBar.SetCfgInfo(GameDocument.Instance.GameConfig.patrolsweepconsume, true, true);
        }

        private async void OnSweep()
        {
            var consume = GameDocument.Instance.GameConfig.patrolsweepconsume;
            if (consume.Count >= 3 && ResUtil.EnoughRes(consume[0], consume[1], consume[2]))
            {
                await GameDocument.Instance.PatrolManager.Send_CS_PatrolSweep();
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[8914]);
            }
        }
    }
}
