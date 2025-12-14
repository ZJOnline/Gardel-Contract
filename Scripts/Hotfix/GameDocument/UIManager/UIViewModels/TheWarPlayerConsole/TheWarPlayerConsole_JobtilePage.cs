using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Linq;
using System.Collections.Generic;
using GPCommon;
using Excel;

namespace ETHotfix
{
    public class TheWarPlayerConsole_JobtilePage : UIControllerBase
    {
        [UIFieldInit("Btn_UpJobtile")]
        public Button Btn_UpJobTile;
        [UIFieldInit("JobtileName")]
        public Text JobtileName;
        [UIFieldInit("JobtileIcon")]
        public Image JobtileIcon;
        [UIFieldInit("CommItemList")]
        public List<CommItem> CommItemList;
        [UIFieldInit("RewardClaimList")]
        public List<GameObject> RewardClaimList;
        [UIFieldInit("missionItemList")]
        public List<JobtilePage_MissionItem> MissionItemList;
        [UIFieldInit("MissionItemGroup")]
        public GameObject MissionNode;
        [UIFieldInit("EmptyFlag")]
        public GameObject MissionEmptyNode;
        [UIFieldInit("EmptyFlagTipTxt")]
        public Text EmptyFlagTipTxt;
        [UIFieldInit("Btn_Right")]
        public Button Btn_Right;
        [UIFieldInit("Btn_Left")]
        public Button Btn_Left;
        [UIFieldInit("rightsItemList")]
        public List<JobtilePage_RightsItem> RightsItemList;
        [UIFieldInit("current")]
        public TheWarJobController current;
        [UIFieldInit("next")]
        public TheWarJobController next;

        private int m_currentShowLevel;

        protected override void OnAwake()
        {
            Btn_UpJobTile.onClick.Add(OnClickUpJobTile);
            Btn_Right.onClick.Add(() => UpdateUI(m_currentShowLevel + 1));
            Btn_Left.onClick.Add(() => UpdateUI(m_currentShowLevel - 1));
        }

        private async void OnClickUpJobTile()
        {
            var res = await GameDocument.Instance.TheWarManager.Environment.PlayerJobTileManul.PromoteJobTile();
            if (res)
            {
                OnShow();
            }
        }

        protected override void OnShow()
        {
            var jobManul = GameDocument.Instance.TheWarManager.Environment.PlayerJobTileManul;
            int jobTileLevel = jobManul.JobTileLevel;
            UpdateUI(jobTileLevel);

            var currentConf = jobManul.FindJobTileConfigByLevel(jobTileLevel);
            var nextConf = jobManul.FindJobTileConfigByLevel(jobTileLevel + 1);
            //更新下一职位预览UI
            _updateJobController(currentConf, nextConf);
        }

        public void UpdateUI(int currentJobLevel)
        {
            m_currentShowLevel = currentJobLevel;
            var jobTileManul = GameDocument.Instance.TheWarManager.Environment.PlayerJobTileManul;

            var currentConf = jobTileManul.FindJobTileConfigByLevel(currentJobLevel);
            var nextConf = jobTileManul.FindJobTileConfigByLevel(currentJobLevel + 1);

            JobtileName.text = GameDocument.Instance.StrLib[currentConf.jobtilename];
            JobtileIcon.SetSprite(currentConf.icon);

            //更新职位奖励
            _updateJobReward(jobTileManul, currentConf, nextConf);
            //更新升职任务
            _updateMissionNode(jobTileManul, currentConf, nextConf);
            //更新职位特权信息
            _updateRightsItem(jobTileManul, currentConf, nextConf);
            //更新翻页按钮
            _updateTurnBtn(jobTileManul, currentConf);
        }

        private void _updateJobController(TheWarJobTileConfig currentConf, TheWarJobTileConfig nextConf)
        {
            current.SetData(currentConf.id);

            if (currentConf == nextConf)
            {
                next.gameObject.transform.parent.gameObject.SetActiveEx(false);
            }
            else
            {
                next.gameObject.transform.parent.gameObject.SetActiveEx(true);
                next.SetData(nextConf.id);
            }
        }

        private void _updateTurnBtn(TheWarJobTileManul jobTileManul, TheWarJobTileConfig currentConf)
        {
            Btn_Left.gameObject.SetActiveEx(currentConf.id > 1);
            //翻页最远只能翻到倒数第二页，或者玩家当前职位等级页
            int rightLimitLevel = Mathf.Max(GameDocument.Instance.TheWarManager.JobTilesMaxLevel - 1, jobTileManul.JobTileLevel);
            Btn_Right.gameObject.SetActiveEx(currentConf.id < rightLimitLevel);
        }

        private void _updateRightsItem(TheWarJobTileManul jobTileManul, TheWarJobTileConfig currentConf, TheWarJobTileConfig nextConf)
        {
            foreach (var rightsItem in RightsItemList)
            {
                rightsItem.UpdateValue(jobTileManul, currentConf, nextConf);
            }
        }

        private void _updateJobReward(TheWarJobTileManul jobTileManul, TheWarJobTileConfig currentConf, TheWarJobTileConfig nextConf)
        {
            bool rewardClaimed = currentConf.id < jobTileManul.JobTileLevel;

            for (int i = 0; i < CommItemList.Count; i++)
            {
                var itemUI = CommItemList[i];
                var claimFlag = RewardClaimList[i];
                if (nextConf.jobtilereward.Count > i)
                {
                    itemUI.gameObject.SetActiveEx(true);
                    itemUI.SetData(new RewardView(nextConf.jobtilereward[i]));
                    claimFlag.SetActiveEx(rewardClaimed);
                }
                else
                {
                    itemUI.gameObject.SetActiveEx(false);
                    claimFlag.SetActiveEx(false);
                }
            }
        }

        private void _updateMissionNode(TheWarJobTileManul jobTileManul, TheWarJobTileConfig currentConf, TheWarJobTileConfig nextConf)
        {
            if (currentConf == nextConf) //已到达最大职位
            {
                MissionNode.SetActiveEx(false);
                MissionEmptyNode.SetActiveEx(true);
                EmptyFlagTipTxt.text = GameDocument.Instance.StrLib[3938];
                Btn_UpJobTile.gameObject.SetActiveEx(false);
            }
            else if (jobTileManul.JobTileLevel > currentConf.id) //低于当前职位
            {
                MissionNode.SetActiveEx(false);
                MissionEmptyNode.SetActiveEx(true);
                EmptyFlagTipTxt.text = GameDocument.Instance.StrLib[4113];
                Btn_UpJobTile.gameObject.SetActiveEx(false);
            }
            else
            {
                MissionNode.SetActiveEx(true);
                MissionEmptyNode.SetActiveEx(false);
                Btn_UpJobTile.gameObject.SetActiveEx(true);

                List<JobTileMissionData> missionData = null;
                if (currentConf == jobTileManul.CurrentConf)//展示的是当前玩家段位
                {
                    missionData = jobTileManul.UpJobtileMission;
                    Btn_UpJobTile.interactable = jobTileManul.CanUpLevel;
                }
                else
                {
                    missionData = new List<JobTileMissionData>();
                    foreach (var missionId in nextConf.achievecondition)
                    {
                        var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarTargetConfig>()["id"][missionId];
                        if (conf != null)
                        {
                            var jobtileMission = new JobTileMissionData(missionId, conf);
                            missionData.Add(jobtileMission);
                        }
                    }
                    Btn_UpJobTile.interactable = false;
                }

                for (int i = 0; i < MissionItemList.Count; i++)
                {
                    var itemUI = MissionItemList[i];
                    if (missionData.Count > i)
                    {
                        itemUI.gameObject.SetActiveEx(true);
                        itemUI.SetData(missionData[i]);
                    }
                    else
                    {
                        itemUI.gameObject.SetActiveEx(false);
                    }
                }
            }

        }
    }
}
