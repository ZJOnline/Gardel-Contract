using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetBattleWikiCfg : HotfixConfigBase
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

        /// <summary> 显示等级  </summary>
        private bool isInit_showlevelname;
        private int _showlevelname;
        public int showlevelname
        {
            get
            {
                if (!isInit_showlevelname) { isInit_showlevelname = true; _showlevelname = GetInt("showlevelname"); }
                return _showlevelname;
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

        /// <summary> 效果名称  </summary>
        private bool isInit_effectname;
        private int _effectname;
        public int effectname
        {
            get
            {
                if (!isInit_effectname) { isInit_effectname = true; _effectname = GetInt("effectname"); }
                return _effectname;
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
