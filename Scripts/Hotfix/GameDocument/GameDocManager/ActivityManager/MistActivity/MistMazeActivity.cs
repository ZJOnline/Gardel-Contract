using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace ETHotfix.GameManager
{
    public class MistMazeActivity : Activity
    {
        public override string Name => GameDocument.Instance.StrLib[8801];

        public MistMazeActivity(ClientActivity activityData) : base(activityData)
        {
           
        }

        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);

            ID = activityData.ActicityId;

        }
    }
}

