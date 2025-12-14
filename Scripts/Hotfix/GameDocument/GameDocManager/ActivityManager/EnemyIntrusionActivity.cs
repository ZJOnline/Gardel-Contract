using ETHotfix.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 外敌入侵活动
    /// </summary>
    public class EnemyIntrusionActivity : Activity, IShowRewardActivity
    {
        public override string Name => GameDocument.Instance.StrLib[604];

        public override string ActivityDetails => GameDocument.Instance.StrLib[886];
        public override EnumActivityState State
        {
            get
            {
                if (GameDocument.Instance.ForeignInvasionManager.IsEnable)
                    return EnumActivityState.Activiting;
                else
                    return EnumActivityState.CommingSoon;
            }
        }


        public IList<RewardView> ShowRewardList { get; private set; }

        public EnemyIntrusionActivity(ClientActivity activityData)
            : base(activityData)
        {
            ShowRewardList = new List<RewardView>();
            
            //var showReawrdId = GameDocument.Instance.ActivityManager.ActivityConfig.showrewards_enemyintrusion;
            //var rewardConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][showReawrdId];
            //if (rewardConfig != null)
            //{
            //    var rewardDataList = rewardConfig.showreward;
            //    foreach (var rewardData in rewardDataList)
            //    {
            //        ShowRewardList.Add(new RewardView(rewardData));
            //    }
            //}
        }

        /// <summary>
        /// 进入外敌入侵
        /// </summary>
        public void EnterActivity()
        {
            if (State != EnumActivityState.Activiting) return;
            GameDocument.Instance.UIManager.ShowUI<MainView>();
        }
    }
}
