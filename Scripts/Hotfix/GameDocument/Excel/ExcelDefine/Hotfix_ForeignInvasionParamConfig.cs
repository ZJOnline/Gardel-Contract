using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ForeignInvasionParamConfig : HotfixConfigBase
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

        /// <summary> 小怪切换状态  </summary>
        private bool isInit_statusswitch;
        private float _statusswitch;
        public float statusswitch
        {
            get
            {
                if (!isInit_statusswitch) { isInit_statusswitch = true; _statusswitch = GetFloat("statusswitch"); }
                return _statusswitch;
            }
        }

        /// <summary> 请求时间（秒）  </summary>
        private bool isInit_delaytime;
        private List<int> _delaytime;
        public List<int> delaytime
        {
            get
            {
                if (!isInit_delaytime) { isInit_delaytime = true; _delaytime = GetIntList("delaytime"); }
                return _delaytime;
            }
        }

        /// <summary> 第一阶段小怪刷新时间  </summary>
        private bool isInit_firststagerefeashtime;
        private int _firststagerefeashtime;
        public int firststagerefeashtime
        {
            get
            {
                if (!isInit_firststagerefeashtime) { isInit_firststagerefeashtime = true; _firststagerefeashtime = GetInt("firststagerefeashtime"); }
                return _firststagerefeashtime;
            }
        }

        /// <summary> 过渡阶段随机奖池  </summary>
        private bool isInit_transitionrandompool;
        private List<List<int>> _transitionrandompool;
        public List<List<int>> transitionrandompool
        {
            get
            {
                if (!isInit_transitionrandompool) { isInit_transitionrandompool = true; _transitionrandompool = GetIntList2("transitionrandompool"); }
                return _transitionrandompool;
            }
        }

        /// <summary> 过渡阶段随机奖池显示图片  </summary>
        private bool isInit_transitionrandompoolimage;
        private string _transitionrandompoolimage;
        public string transitionrandompoolimage
        {
            get
            {
                if (!isInit_transitionrandompoolimage) { isInit_transitionrandompoolimage = true; _transitionrandompoolimage = GetString("transitionrandompoolimage"); }
                return _transitionrandompoolimage;
            }
        }

        /// <summary> 过渡阶段奖励刷新时间  </summary>
        private bool isInit_transitionrepeattime;
        private int _transitionrepeattime;
        public int transitionrepeattime
        {
            get
            {
                if (!isInit_transitionrepeattime) { isInit_transitionrepeattime = true; _transitionrepeattime = GetInt("transitionrepeattime"); }
                return _transitionrepeattime;
            }
        }

        /// <summary> 过渡阶段奖励最大数量  </summary>
        private bool isInit_transitionrewardmaxnum;
        private int _transitionrewardmaxnum;
        public int transitionrewardmaxnum
        {
            get
            {
                if (!isInit_transitionrewardmaxnum) { isInit_transitionrewardmaxnum = true; _transitionrewardmaxnum = GetInt("transitionrewardmaxnum"); }
                return _transitionrewardmaxnum;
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
