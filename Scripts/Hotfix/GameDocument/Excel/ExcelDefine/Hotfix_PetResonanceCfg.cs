using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetResonanceCfg : HotfixConfigBase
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

        /// <summary> 共鸣等级  </summary>
        private bool isInit_level;
        private int _level;
        public int level
        {
            get
            {
                if (!isInit_level) { isInit_level = true; _level = GetInt("level"); }
                return _level;
            }
        }

        /// <summary> 共鸣所属id  </summary>
        private bool isInit_groupid;
        private int _groupid;
        public int groupid
        {
            get
            {
                if (!isInit_groupid) { isInit_groupid = true; _groupid = GetInt("groupid"); }
                return _groupid;
            }
        }

        /// <summary> 需要宠物  </summary>
        private bool isInit_needpet;
        private List<List<int>> _needpet;
        public List<List<int>> needpet
        {
            get
            {
                if (!isInit_needpet) { isInit_needpet = true; _needpet = GetIntList2("needpet"); }
                return _needpet;
            }
        }

        /// <summary> 增加buff  </summary>
        private bool isInit_bufflist;
        private List<int> _bufflist;
        public List<int> bufflist
        {
            get
            {
                if (!isInit_bufflist) { isInit_bufflist = true; _bufflist = GetIntList("bufflist"); }
                return _bufflist;
            }
        }

        /// <summary> 描述  </summary>
        private bool isInit_tip;
        private int _tip;
        public int tip
        {
            get
            {
                if (!isInit_tip) { isInit_tip = true; _tip = GetInt("tip"); }
                return _tip;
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
