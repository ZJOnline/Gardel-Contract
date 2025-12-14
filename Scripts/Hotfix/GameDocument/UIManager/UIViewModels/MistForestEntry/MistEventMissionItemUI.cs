using ETHotfix;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.UI;

namespace GameClass
{
    public class MistEventMissionItemUI : UIControllerBase
    {
        [UIFieldInit("MissionStepDes")]
        public Text MissionDesText;
        [UIFieldInit("CommItemList")]
        public List<CommItem> CommItemList;

        public void SetData(MistEventManager.MistEventMission missionData)
        {
            MissionDesText.text = $"{GameDocument.Instance.StrLib[missionData.Describ]}({missionData.Step}/{missionData.MaxStep})";

            foreach (var commItem in CommItemList)
                commItem.gameObject.SetActiveEx(false);

            for (int i = 0; i < CommItemList.Count; i++)
            {
                if (missionData.RewardList.Count > i)
                {
                    CommItemList[i].SetData(missionData.RewardList[i]);
                    CommItemList[i].gameObject.SetActiveEx(true);
                }
            }
        }
    }
}
