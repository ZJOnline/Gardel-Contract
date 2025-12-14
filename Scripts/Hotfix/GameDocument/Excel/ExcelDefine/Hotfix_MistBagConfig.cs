using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistBagConfig : HotfixConfigBase
    {
        /// <summary> 资源袋id * </summary>
        private bool isInit_bagid;
        private int _bagid;
        public int bagid
        {
            get
            {
                if (!isInit_bagid) { isInit_bagid = true; _bagid = GetInt("bagid"); }
                return _bagid;
            }
        }

        /// <summary> 资源袋特效资源  </summary>
        private bool isInit_bageffectprefab;
        private string _bageffectprefab;
        public string bageffectprefab
        {
            get
            {
                if (!isInit_bageffectprefab) { isInit_bageffectprefab = true; _bageffectprefab = GetString("bageffectprefab"); }
                return _bageffectprefab;
            }
        }

        /// <summary> 资源袋图标资源  </summary>
        private bool isInit_bagicon;
        private string _bagicon;
        public string bagicon
        {
            get
            {
                if (!isInit_bagicon) { isInit_bagicon = true; _bagicon = GetString("bagicon"); }
                return _bagicon;
            }
        }

        /// <summary> 资源袋图标缩放比例  </summary>
        private bool isInit_scale;
        private float _scale;
        public float scale
        {
            get
            {
                if (!isInit_scale) { isInit_scale = true; _scale = GetFloat("scale"); }
                return _scale;
            }
        }

        /// <summary> 资源袋类型 (0:金币 1:生命石 2:钻石 3:精炼石)  </summary>
        private bool isInit_rewardtype;
        private int _rewardtype;
        public int rewardtype
        {
            get
            {
                if (!isInit_rewardtype) { isInit_rewardtype = true; _rewardtype = GetInt("rewardtype"); }
                return _rewardtype;
            }
        }

        /// <summary> 资源数量  </summary>
        private bool isInit_rewardcount;
        private int _rewardcount;
        public int rewardcount
        {
            get
            {
                if (!isInit_rewardcount) { isInit_rewardcount = true; _rewardcount = GetInt("rewardcount"); }
                return _rewardcount;
            }
        }

        /// <summary> 资源进度值  </summary>
        private bool isInit_bagprogress;
        private int _bagprogress;
        public int bagprogress
        {
            get
            {
                if (!isInit_bagprogress) { isInit_bagprogress = true; _bagprogress = GetInt("bagprogress"); }
                return _bagprogress;
            }
        }

        /// <summary> 拾取时播放特效  </summary>
        private bool isInit_takeeffect;
        private string _takeeffect;
        public string takeeffect
        {
            get
            {
                if (!isInit_takeeffect) { isInit_takeeffect = true; _takeeffect = GetString("takeeffect"); }
                return _takeeffect;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "bagid":
					return bagid;
				default:
					return null;
			}
		}
    }
}
