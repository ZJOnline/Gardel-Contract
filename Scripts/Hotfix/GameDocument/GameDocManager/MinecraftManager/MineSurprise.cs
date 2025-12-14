using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;
using ETModel;
using Excel;

namespace ETHotfix.GameManager
{
    public class MineSurprise
    {
        public int ID { get; private set; }
        /// <summary> 位置索引[0+] </summary>
        public int Position => ID - 1;
        /// <summary> 消失时间 </summary>
        public DateTime LifeEndTime { get; private set; }

        private MineGiftBaseCfg m_conf;

        /// <summary> 持续时间最大值 </summary>
        public TimeSpan LifeTimeMax { get; private set; }
        /// <summary> 地图形象 </summary>
        public string MapPrefab { get; private set; }


        public event Action OnDataChanged;

        public MineSurprise(MineGiftObj surpriseObj)
        {
            Parse(surpriseObj);
        }

        public void Parse(MineGiftObj surpriseObj)
        {
            ID = surpriseObj.GiftId;
            LifeEndTime = CommonTools.TimestampToDateTime(surpriseObj.ExpireTimeStamp);
            m_conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MineGiftBaseCfg>()["cfgid"][surpriseObj.CfgId];
            if (m_conf != null)
            {
                LifeTimeMax = TimeSpan.FromSeconds(m_conf.existtime);
                MapPrefab = m_conf.mapprefab;
            }

            OnDataChanged?.Invoke();
        }

        public async ETTask BeginPeek()
        {
            var response = await MessageSendHelper.CsClaimminegift(new CS_ClaimMineGift { GiftId = ID });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
            else if (m_conf != null && (m_conf.effecttype == 1 || m_conf.effecttype == 2))//buff类型弹出提示
            {
                var str = GameDocument.Instance.StrLib;
                string content = string.Format(str[2383], m_conf.iconres, str[m_conf.effectname], str[m_conf.effectdes]);
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], content, MessageBox.MessageBoxStyleFlag.BTN_OK);
            }
        }
    }
}
