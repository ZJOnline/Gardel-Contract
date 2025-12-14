using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ResourceCopyConfig : HotfixConfigBase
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

        /// <summary> 副本名  </summary>
        private bool isInit_copyname;
        private int _copyname;
        public int copyname
        {
            get
            {
                if (!isInit_copyname) { isInit_copyname = true; _copyname = GetInt("copyname"); }
                return _copyname;
            }
        }

        /// <summary> 初始可挑战次数  </summary>
        private bool isInit_challengetimes;
        private int _challengetimes;
        public int challengetimes
        {
            get
            {
                if (!isInit_challengetimes) { isInit_challengetimes = true; _challengetimes = GetInt("challengetimes"); }
                return _challengetimes;
            }
        }

        /// <summary> 购买消耗  </summary>
        private bool isInit_buytimesconsume;
        private List<int> _buytimesconsume;
        public List<int> buytimesconsume
        {
            get
            {
                if (!isInit_buytimesconsume) { isInit_buytimesconsume = true; _buytimesconsume = GetIntList("buytimesconsume"); }
                return _buytimesconsume;
            }
        }

        /// <summary> 特效  </summary>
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

        /// <summary> 展示的资源图片  </summary>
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

        /// <summary> 文字颜色  </summary>
        private bool isInit_textcolor;
        private string _textcolor;
        public string textcolor
        {
            get
            {
                if (!isInit_textcolor) { isInit_textcolor = true; _textcolor = GetString("textcolor"); }
                return _textcolor;
            }
        }

        /// <summary> 掉落道具  </summary>
        private bool isInit_showreward;
        private List<List<int>> _showreward;
        public List<List<int>> showreward
        {
            get
            {
                if (!isInit_showreward) { isInit_showreward = true; _showreward = GetIntList2("showreward"); }
                return _showreward;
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
