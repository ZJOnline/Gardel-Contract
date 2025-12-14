using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistNpcTaskConfig : HotfixConfigBase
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

        /// <summary> 任务目标  </summary>
        private bool isInit_targetcount;
        private int _targetcount;
        public int targetcount
        {
            get
            {
                if (!isInit_targetcount) { isInit_targetcount = true; _targetcount = GetInt("targetcount"); }
                return _targetcount;
            }
        }

        /// <summary> 任务完成奖励  </summary>
        private bool isInit_finishrewrad;
        private List<List<int>> _finishrewrad;
        public List<List<int>> finishrewrad
        {
            get
            {
                if (!isInit_finishrewrad) { isInit_finishrewrad = true; _finishrewrad = GetIntList2("finishrewrad"); }
                return _finishrewrad;
            }
        }

        /// <summary> 任务描述  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
            }
        }

        /// <summary> 任务目标描述  </summary>
        private bool isInit_targetdesc;
        private int _targetdesc;
        public int targetdesc
        {
            get
            {
                if (!isInit_targetdesc) { isInit_targetdesc = true; _targetdesc = GetInt("targetdesc"); }
                return _targetdesc;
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
