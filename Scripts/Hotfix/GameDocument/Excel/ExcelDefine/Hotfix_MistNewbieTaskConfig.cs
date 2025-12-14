using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistNewbieTaskConfig : HotfixConfigBase
    {
        /// <summary> 序号 * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 任务id  </summary>
        private bool isInit_missionid;
        private int _missionid;
        public int missionid
        {
            get
            {
                if (!isInit_missionid) { isInit_missionid = true; _missionid = GetInt("missionid"); }
                return _missionid;
            }
        }

        /// <summary> NPC是否显示动态按钮  </summary>
        private bool isInit_isshowdynamicbtn;
        private bool _isshowdynamicbtn;
        public bool isshowdynamicbtn
        {
            get
            {
                if (!isInit_isshowdynamicbtn) { isInit_isshowdynamicbtn = true; _isshowdynamicbtn = GetBool("isshowdynamicbtn"); }
                return _isshowdynamicbtn;
            }
        }

        /// <summary> 任务描述后是否有指引按钮  </summary>
        private bool isInit_isshowguidebtn;
        private bool _isshowguidebtn;
        public bool isshowguidebtn
        {
            get
            {
                if (!isInit_isshowguidebtn) { isInit_isshowguidebtn = true; _isshowguidebtn = GetBool("isshowguidebtn"); }
                return _isshowguidebtn;
            }
        }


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
