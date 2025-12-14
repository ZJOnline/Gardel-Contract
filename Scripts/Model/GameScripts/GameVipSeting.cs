using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    /// <summary>
    ///  游戏里的所有vip相关设置包含擂台vip和主界面vip
    /// </summary>
    public static class GameVipSeting
    {
        public static int CrossArenaVip;
        #region 迷雾森林
        /// <summary>
        /// boss召唤消耗
        /// </summary>
        public static int Mist_CallBossSummonnum
        {
            get
            {
                var cfgNumber = MistBattleEnvironment.ExcelGetter.GetExcelData<GameConfig>()["id"][1].mistsummonnum;

                var cfg = LogicConfigManager.Instance.CrossArenaLvCfg_lv[CrossArenaVip];
                int number = cfgNumber;
                if (cfg != null)
                {
                    number -= cfg.mist_callbossreduction;
                }
                return number;

            }
        }
        #endregion
    }
}
