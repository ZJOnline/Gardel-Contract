using System;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.Proto;
using ETModel;

namespace ETHotfix.GameManager
{
    public class StarrySkyTreasureActivity : NormalActivity//, IRequestableActivity
    {
        StarrySkyTreasureManager mgr;
        
        public override EnumClientActivityTabType ActivityPageType => EnumClientActivityTabType.EcattIndependent;
        public ClientActivity ClientActivityData { get; set; }
        public override long ID { get => ClientActivityData.ActicityId; }
        
        public StarrySkyTreasureActivity(ClientActivity activityData) : base(activityData)
        {
            mgr = GameDocument.Instance.StarrySkyTreasureManager;
            ClientActivityData = activityData;
        }

        public override string Name => string.Empty;
        

        public async ETTask RequestServerData()
        {
            
        }

        public string GetEndTimeStr()
        {
            return GetStateRelativeTimeSpan().GetACTEndCountDown();
        }
        
        /// <summary>
        /// index=0,newpro=0 表示清空购买列表
        /// </summary>
        /// <param name="msg"></param>
        public override void OnRefreshActivity(RefreshActivity msg)
        {

        }
    }
}