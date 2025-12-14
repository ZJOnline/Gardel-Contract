using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarTroopsBuffConfig : HotfixConfigBase
    {
        /// <summary> 加成组序号  </summary>
        private bool isInit_group;
        private int _group;
        public int group
        {
            get
            {
                if (!isInit_group) { isInit_group = true; _group = GetInt("group"); }
                return _group;
            }
        }

        /// <summary> 宠物品质  </summary>
        private bool isInit_petquality;
        private int _petquality;
        public int petquality
        {
            get
            {
                if (!isInit_petquality) { isInit_petquality = true; _petquality = GetInt("petquality"); }
                return _petquality;
            }
        }

        /// <summary> 公共buff  </summary>
        private bool isInit_commonbuff;
        private int _commonbuff;
        public int commonbuff
        {
            get
            {
                if (!isInit_commonbuff) { isInit_commonbuff = true; _commonbuff = GetInt("commonbuff"); }
                return _commonbuff;
            }
        }

        /// <summary> 种族buff  </summary>
        private bool isInit_racebufflist;
        private List<List<int>> _racebufflist;
        public List<List<int>> racebufflist
        {
            get
            {
                if (!isInit_racebufflist) { isInit_racebufflist = true; _racebufflist = GetIntList2("racebufflist"); }
                return _racebufflist;
            }
        }

        /// <summary> 远征比产出加成千分比  </summary>
        private bool isInit_wargoldplus;
        private int _wargoldplus;
        public int wargoldplus
        {
            get
            {
                if (!isInit_wargoldplus) { isInit_wargoldplus = true; _wargoldplus = GetInt("wargoldplus"); }
                return _wargoldplus;
            }
        }

        /// <summary> 圣水产出加成千分比  </summary>
        private bool isInit_holywaterplus;
        private int _holywaterplus;
        public int holywaterplus
        {
            get
            {
                if (!isInit_holywaterplus) { isInit_holywaterplus = true; _holywaterplus = GetInt("holywaterplus"); }
                return _holywaterplus;
            }
        }

        /// <summary> 开门资源产出加成千分比  </summary>
        private bool isInit_dpplus;
        private int _dpplus;
        public int dpplus
        {
            get
            {
                if (!isInit_dpplus) { isInit_dpplus = true; _dpplus = GetInt("dpplus"); }
                return _dpplus;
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
