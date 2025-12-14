using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistNewbieTaskConfig : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 任务id  </summary>
        public int missionid;
        /// <summary> NPC是否显示动态按钮  </summary>
        public bool isshowdynamicbtn;
        /// <summary> 任务描述后是否有指引按钮  </summary>
        public bool isshowguidebtn;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
