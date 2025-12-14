using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineCheckPoint : HotfixConfigBase
    {
        /// <summary> 关卡Id * </summary>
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

        /// <summary> 关卡类型  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 关卡子类型  </summary>
        private bool isInit_subtype;
        private int _subtype;
        public int subtype
        {
            get
            {
                if (!isInit_subtype) { isInit_subtype = true; _subtype = GetInt("subtype"); }
                return _subtype;
            }
        }

        /// <summary> 关卡解锁玩家等级  </summary>
        private bool isInit_unlocklv;
        private int _unlocklv;
        public int unlocklv
        {
            get
            {
                if (!isInit_unlocklv) { isInit_unlocklv = true; _unlocklv = GetInt("unlocklv"); }
                return _unlocklv;
            }
        }

        /// <summary> 关卡特效  </summary>
        private bool isInit_effect;
        private string _effect;
        public string effect
        {
            get
            {
                if (!isInit_effect) { isInit_effect = true; _effect = GetString("effect"); }
                return _effect;
            }
        }

        /// <summary> 通关关卡特效  </summary>
        private bool isInit_passeffect;
        private string _passeffect;
        public string passeffect
        {
            get
            {
                if (!isInit_passeffect) { isInit_passeffect = true; _passeffect = GetString("passeffect"); }
                return _passeffect;
            }
        }

        /// <summary> 关卡所属章节  </summary>
        private bool isInit_mainlinemissionid;
        private int _mainlinemissionid;
        public int mainlinemissionid
        {
            get
            {
                if (!isInit_mainlinemissionid) { isInit_mainlinemissionid = true; _mainlinemissionid = GetInt("mainlinemissionid"); }
                return _mainlinemissionid;
            }
        }

        /// <summary> 是否是该章节最后一个关卡  </summary>
        private bool isInit_isthelastpoint;
        private bool _isthelastpoint;
        public bool isthelastpoint
        {
            get
            {
                if (!isInit_isthelastpoint) { isInit_isthelastpoint = true; _isthelastpoint = GetBool("isthelastpoint"); }
                return _isthelastpoint;
            }
        }

        /// <summary> 关卡前置关卡  </summary>
        private bool isInit_beforecheckpoint;
        private int _beforecheckpoint;
        public int beforecheckpoint
        {
            get
            {
                if (!isInit_beforecheckpoint) { isInit_beforecheckpoint = true; _beforecheckpoint = GetInt("beforecheckpoint"); }
                return _beforecheckpoint;
            }
        }

        /// <summary> 关卡后置关卡  </summary>
        private bool isInit_aftercheckpoint;
        private int _aftercheckpoint;
        public int aftercheckpoint
        {
            get
            {
                if (!isInit_aftercheckpoint) { isInit_aftercheckpoint = true; _aftercheckpoint = GetInt("aftercheckpoint"); }
                return _aftercheckpoint;
            }
        }

        /// <summary> 关卡内节点  </summary>
        private bool isInit_nodelist;
        private List<int> _nodelist;
        public List<int> nodelist
        {
            get
            {
                if (!isInit_nodelist) { isInit_nodelist = true; _nodelist = GetIntList("nodelist"); }
                return _nodelist;
            }
        }

        /// <summary> 节点顺序  </summary>
        private bool isInit_correctorder;
        private List<int> _correctorder;
        public List<int> correctorder
        {
            get
            {
                if (!isInit_correctorder) { isInit_correctorder = true; _correctorder = GetIntList("correctorder"); }
                return _correctorder;
            }
        }

        /// <summary> 解锁迷雾森林层级  </summary>
        private bool isInit_unlockmistlv;
        private int _unlockmistlv;
        public int unlockmistlv
        {
            get
            {
                if (!isInit_unlockmistlv) { isInit_unlockmistlv = true; _unlockmistlv = GetInt("unlockmistlv"); }
                return _unlockmistlv;
            }
        }

        /// <summary> 关卡云特效  </summary>
        private bool isInit_cloudeffect;
        private string _cloudeffect;
        public string cloudeffect
        {
            get
            {
                if (!isInit_cloudeffect) { isInit_cloudeffect = true; _cloudeffect = GetString("cloudeffect"); }
                return _cloudeffect;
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
