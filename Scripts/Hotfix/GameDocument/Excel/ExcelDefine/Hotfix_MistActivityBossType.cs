using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistActivityBossType : HotfixConfigBase
    {
        /// <summary> 迷雾森林单位枚举 * </summary>
        private bool isInit_unittype;
        private int _unittype;
        public int unittype
        {
            get
            {
                if (!isInit_unittype) { isInit_unittype = true; _unittype = GetInt("unittype"); }
                return _unittype;
            }
        }

        /// <summary> 二阶段描述  </summary>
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

        /// <summary> 血条下面的描述  </summary>
        private bool isInit_stagetip;
        private int _stagetip;
        public int stagetip
        {
            get
            {
                if (!isInit_stagetip) { isInit_stagetip = true; _stagetip = GetInt("stagetip"); }
                return _stagetip;
            }
        }

        /// <summary> Boss头像  </summary>
        private bool isInit_iconres;
        private string _iconres;
        public string iconres
        {
            get
            {
                if (!isInit_iconres) { isInit_iconres = true; _iconres = GetString("iconres"); }
                return _iconres;
            }
        }

        /// <summary> Boss各个阶段的图标跟描述  </summary>
        private bool isInit_stagedesc;
        private List<string> _stagedesc;
        public List<string> stagedesc
        {
            get
            {
                if (!isInit_stagedesc) { isInit_stagedesc = true; _stagedesc = GetStringList("stagedesc"); }
                return _stagedesc;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "unittype":
					return unittype;
				default:
					return null;
			}
		}
    }
}
