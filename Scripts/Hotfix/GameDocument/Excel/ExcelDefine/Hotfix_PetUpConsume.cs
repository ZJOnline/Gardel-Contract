using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetUpConsume : HotfixConfigBase
    {
        /// <summary> 升级类型  </summary>
        private bool isInit_uptype;
        private int _uptype;
        public int uptype
        {
            get
            {
                if (!isInit_uptype) { isInit_uptype = true; _uptype = GetInt("uptype"); }
                return _uptype;
            }
        }

        /// <summary> 需要经验  </summary>
        private bool isInit_needexp;
        private int _needexp;
        public int needexp
        {
            get
            {
                if (!isInit_needexp) { isInit_needexp = true; _needexp = GetInt("needexp"); }
                return _needexp;
            }
        }

        /// <summary> 需要宠物等级  </summary>
        private bool isInit_needpetlv;
        private int _needpetlv;
        public int needpetlv
        {
            get
            {
                if (!isInit_needpetlv) { isInit_needpetlv = true; _needpetlv = GetInt("needpetlv"); }
                return _needpetlv;
            }
        }

        /// <summary> 当前等级/星级/觉醒等级  </summary>
        private bool isInit_uplvl;
        private int _uplvl;
        public int uplvl
        {
            get
            {
                if (!isInit_uplvl) { isInit_uplvl = true; _uplvl = GetInt("uplvl"); }
                return _uplvl;
            }
        }

        /// <summary> 宠物id  </summary>
        private bool isInit_petcfgid;
        private int _petcfgid;
        public int petcfgid
        {
            get
            {
                if (!isInit_petcfgid) { isInit_petcfgid = true; _petcfgid = GetInt("petcfgid"); }
                return _petcfgid;
            }
        }

        /// <summary> 需要消耗  </summary>
        private bool isInit_upconsume;
        private List<List<int>> _upconsume;
        public List<List<int>> upconsume
        {
            get
            {
                if (!isInit_upconsume) { isInit_upconsume = true; _upconsume = GetIntList2("upconsume"); }
                return _upconsume;
            }
        }

        /// <summary> 成功几率*1000  </summary>
        private bool isInit_upsucrate;
        private int _upsucrate;
        public int upsucrate
        {
            get
            {
                if (!isInit_upsucrate) { isInit_upsucrate = true; _upsucrate = GetInt("upsucrate"); }
                return _upsucrate;
            }
        }

        /// <summary> 额外消耗  </summary>
        private bool isInit_extraconsume;
        private List<List<int>> _extraconsume;
        public List<List<int>> extraconsume
        {
            get
            {
                if (!isInit_extraconsume) { isInit_extraconsume = true; _extraconsume = GetIntList2("extraconsume"); }
                return _extraconsume;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
