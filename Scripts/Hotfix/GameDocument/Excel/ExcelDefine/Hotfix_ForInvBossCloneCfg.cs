using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ForInvBossCloneCfg : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 积分加成  </summary>
        private bool isInit_integraladdition;
        private int _integraladdition;
        public int integraladdition
        {
            get
            {
                if (!isInit_integraladdition) { isInit_integraladdition = true; _integraladdition = GetInt("integraladdition"); }
                return _integraladdition;
            }
        }

        /// <summary> 资源底  </summary>
        private bool isInit_res;
        private string _res;
        public string res
        {
            get
            {
                if (!isInit_res) { isInit_res = true; _res = GetString("res"); }
                return _res;
            }
        }

        /// <summary> 显示特定的文字  </summary>
        private bool isInit_showname;
        private int _showname;
        public int showname
        {
            get
            {
                if (!isInit_showname) { isInit_showname = true; _showname = GetInt("showname"); }
                return _showname;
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
