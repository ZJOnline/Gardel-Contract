using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PopupMissionTypeCfg : ConfigBase
    {
        /// <summary> 任务类型 * </summary>
        public int missiontype;
        /// <summary> 下次弹窗间隔时间(s)  </summary>
        public int nextpoptime;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "missiontype":
					return missiontype;
				default:
					return null;
			}
		}
    }
}
