using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;

namespace ETHotfix.GameManager
{
    public class MineBuff
    {
        public int BuffName { get; }
        public int BuffDes { get; }
        public string BuffIcon { get; }
        /// <summary> buff消失时间（服务器时间） </summary>
        private DateTime m_buffLifeTime;

        public MineBuff(MineGiftEffect effectData)
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MineGiftBaseCfg>()["cfgid"][effectData.CfgId];
            m_buffLifeTime = CommonTools.TimestampToDateTime(effectData.ExpireTimeStamp);
            if (conf != null)
            {
                BuffName = conf.effectname;
                BuffIcon = conf.iconres;
                BuffDes = conf.effectdes;
                BuffTotalTime = TimeSpan.FromSeconds(conf.effecttime);
            }
        }

        /// <summary> buff总持续时间 </summary>
        public TimeSpan BuffTotalTime { get; }
        /// <summary> Buff剩余持续时间 </summary>
        public TimeSpan BuffRemainTime => m_buffLifeTime - CommonTools.ServerTime;
    }
}
