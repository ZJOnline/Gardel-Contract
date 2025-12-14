using ETHotfix;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class BagItem
    {
        public long Num { get => num; set => num = value; }
        private long num;

        private Item configItem;
        public Item ConfigItem { get => configItem; }

        public bool IsMistTreasureBox => CheckMistTreasureBox(configItem);

        //public bool HasOpenTimeLimit
        //{
        //    get
        //    {
        //        if (IsMistTreasureBox)
        //        {
        //            switch (configItem.specialtype)
        //            {
        //                case 1: return GameDocument.Instance.GameConfig.mistdailyopenboxtime >= 0;
        //                case 3: return GameDocument.Instance.GameConfig.mistdailyopenbossboxtime >= 0;
        //                case 6: return GameDocument.Instance.GameConfig.mistdailyopenteamboxtime >= 0;
        //            }
        //        }
        //        else
        //        {
        //            return configItem.dailyusetimeslimit > 0;
        //        }

        //        return false;
        //    }
        //}

        public BagItem(Item iconfig, long inum)
        {
            num = inum;
            configItem = iconfig;
        }

        public static bool CheckMistTreasureBox(Excel.Item config)
        {
            return config.specialtype == 1 || config.specialtype == 3 || config.specialtype == 6;
        }
    }

}
