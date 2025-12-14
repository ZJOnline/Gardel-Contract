using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarGridStationConfig : HotfixConfigBase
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

        /// <summary> 组号(用于编辑器指定驻扎配置)  </summary>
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

        /// <summary> 品质  </summary>
        private bool isInit_quality;
        private int _quality;
        public int quality
        {
            get
            {
                if (!isInit_quality) { isInit_quality = true; _quality = GetInt("quality"); }
                return _quality;
            }
        }

        /// <summary> 远征币加成千分比  </summary>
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

        /// <summary> 圣水加成千分比  </summary>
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

        /// <summary> 开门资源加成千分比  </summary>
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

        /// <summary> 种族Buff千分比文本参数  </summary>
        private bool isInit_racebuffplusparam;
        private List<List<int>> _racebuffplusparam;
        public List<List<int>> racebuffplusparam
        {
            get
            {
                if (!isInit_racebuffplusparam) { isInit_racebuffplusparam = true; _racebuffplusparam = GetIntList2("racebuffplusparam"); }
                return _racebuffplusparam;
            }
        }

        /// <summary> Buff描述文本  </summary>
        private bool isInit_buffdescrib;
        private int _buffdescrib;
        public int buffdescrib
        {
            get
            {
                if (!isInit_buffdescrib) { isInit_buffdescrib = true; _buffdescrib = GetInt("buffdescrib"); }
                return _buffdescrib;
            }
        }

        /// <summary> Buff千分比文本参数  </summary>
        private bool isInit_buffplusparam;
        private int _buffplusparam;
        public int buffplusparam
        {
            get
            {
                if (!isInit_buffplusparam) { isInit_buffplusparam = true; _buffplusparam = GetInt("buffplusparam"); }
                return _buffplusparam;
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
