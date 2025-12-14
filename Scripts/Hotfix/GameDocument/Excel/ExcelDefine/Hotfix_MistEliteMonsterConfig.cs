using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistEliteMonsterConfig : HotfixConfigBase
    {
        /// <summary> Id * </summary>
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

        /// <summary> 随机奖励信息  </summary>
        private bool isInit_radnombattlereward;
        private List<List<int>> _radnombattlereward;
        public List<List<int>> radnombattlereward
        {
            get
            {
                if (!isInit_radnombattlereward) { isInit_radnombattlereward = true; _radnombattlereward = GetIntList2("radnombattlereward"); }
                return _radnombattlereward;
            }
        }

        /// <summary> 小地图显示的图标  </summary>
        private bool isInit_miniicon;
        private string _miniicon;
        public string miniicon
        {
            get
            {
                if (!isInit_miniicon) { isInit_miniicon = true; _miniicon = GetString("miniicon"); }
                return _miniicon;
            }
        }

        /// <summary> 精英怪描述  </summary>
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
