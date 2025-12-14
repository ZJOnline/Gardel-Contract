using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class MistGhostBusterActivity : NormalActivity, IActivityRedGetAward
    {
        public override string Name =>  GameDocument.Instance.StrLib[0];

        public override long ID => id;

        public  int HasGetAwardCount => MissionList.Where((it) => it.State == MissionStatusEnum.MseFinished).Count();
        private long id;
        public MistGhostBusterActivity(ClientActivity activityData) : base(activityData)
        {
           
        }

        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);
            id = activityData.ActicityId;
        }
    }

}

