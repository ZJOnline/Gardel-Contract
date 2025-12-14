using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class JobtilePage_MissionItem : UIControllerBase
    {
        [UIFieldInit("title")]
        public Text MissionNameTxt;
        [UIFieldInit("step")]
        public Text StepTxt;

        public void SetData(JobTileMissionData jobTileMissionData)
        {
            var tempStr = GameDocument.Instance.StrLib[jobTileMissionData.MissionDes];
            tempStr = tempStr.Replace("#addition", jobTileMissionData.Addition.ToString()).Replace("#targetcount", jobTileMissionData.MaxStep.ToString());
            MissionNameTxt.text = tempStr;
            var currentStr = jobTileMissionData.CurrentStep.ToString().ColoredByUse(jobTileMissionData.CurrentStep < jobTileMissionData.MaxStep ? ByUseColor.Insufficient : ByUseColor.Sufficient);
            StepTxt.text = $"({currentStr}/{jobTileMissionData.MaxStep})";
        }
    }
}

