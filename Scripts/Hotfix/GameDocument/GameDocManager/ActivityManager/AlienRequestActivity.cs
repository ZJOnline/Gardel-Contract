using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;
using ETModel;

namespace ETHotfix.GameManager
{
    public class AlienRequestActivity : GeneralActivity
    {
        public override string PageNodeName => ETHotfix.UIControllerBase.AssetList.AlienRequestPage;

        /// <summary> 宠物兑换任务 </summary>
        public List<ActivityExchange> RequestTask { get; private set; }

        public AlienRequestActivity(ClientActivity activityData) : base(activityData)
        {

        }

        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);

            RequestTask = new List<ActivityExchange>();
            foreach (var exchange in activityData.ExchangeLists)
            {
                var exchangeMission = new ActivityExchange(exchange, this);
                foreach (var reward in exchangeMission.ExchangeTarget)
                {
                    RequestTask.Add(exchangeMission); break;
                }
            }
        }
    }
}
