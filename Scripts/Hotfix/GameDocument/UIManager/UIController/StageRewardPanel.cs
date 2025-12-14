using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public enum StageRewardType
    {
        TreasureChest,
        Egg
    }
    public partial class StageRewardPanel : UIControllerBase
    {
        [UIFieldInit("PointAndProgressPanel")]
        public ETHotfix.PointAndProgressPanel PointAndProgressPanel;
        [UISerializable]
        public StageRewardType StageType;
        IStageAgent agent;
        public void Init(IStageAgent stageAgent)
        {
            agent = stageAgent;
            agent.UpdateViewAction -= UpdateView;
            agent.UpdateViewAction += UpdateView;
            switch (StageType)
            {
                case StageRewardType.TreasureChest:
                    PointAndProgressPanel.InitAwards<IStagePoint, StageNodeControl>(agent.CurrentProgress, agent.Points, (s) => s.Init(agent, OnShowAward));
                    break;
                case StageRewardType.Egg:
                    PointAndProgressPanel.InitAwards<IStagePoint, EggStageNodeItem>(agent.CurrentProgress, agent.Points, (s) => s.Init(agent, OnShowAward));
                    break;
                default:
                    PointAndProgressPanel.InitAwards<IStagePoint, StageNodeControl>(agent.CurrentProgress, agent.Points, (s) => s.Init(agent, OnShowAward));
                    break;
            }
        }

        public void UpdateView()
        {
            switch (StageType)
            {
                case StageRewardType.TreasureChest:
                    PointAndProgressPanel.UpdateView<IStagePoint, StageNodeControl>(agent.CurrentProgress, agent.Points);
                    break;
                case StageRewardType.Egg:
                    PointAndProgressPanel.UpdateView<IStagePoint, EggStageNodeItem>(agent.CurrentProgress, agent.Points);
                    break;
                default:
                    PointAndProgressPanel.UpdateView<IStagePoint, StageNodeControl>(agent.CurrentProgress, agent.Points);
                    break;
            }
        }

        private void OnShowAward(IStagePoint obj)
        {
            agent.ShowAwardsAndUpdate(obj);
        }
        protected override void OnDispose()
        {
            agent.UpdateViewAction -= UpdateView;
        }
    }
}