using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ArtifactEnhancePointConfig : HotfixConfigBase
    {
        /// <summary> 神器ID * </summary>
        private bool isInit_key;
        private int _key;
        public int key
        {
            get
            {
                if (!isInit_key) { isInit_key = true; _key = GetInt("key"); }
                return _key;
            }
        }

        /// <summary> 强化点ID  </summary>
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

        /// <summary> 强化点等级  </summary>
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

        /// <summary> 升级消耗  </summary>
        private bool isInit_upconsume;
        private List<int> _upconsume;
        public List<int> upconsume
        {
            get
            {
                if (!isInit_upconsume) { isInit_upconsume = true; _upconsume = GetIntList("upconsume"); }
                return _upconsume;
            }
        }

        /// <summary> 提供属性  </summary>
        private bool isInit_increaseproperty;
        private List<List<int>> _increaseproperty;
        public List<List<int>> increaseproperty
        {
            get
            {
                if (!isInit_increaseproperty) { isInit_increaseproperty = true; _increaseproperty = GetIntList2("increaseproperty"); }
                return _increaseproperty;
            }
        }

        /// <summary> 是否是天赋  </summary>
        private bool isInit_istalent;
        private bool _istalent;
        public bool istalent
        {
            get
            {
                if (!isInit_istalent) { isInit_istalent = true; _istalent = GetBool("istalent"); }
                return _istalent;
            }
        }

        /// <summary> 强化所需玩家等级  </summary>
        private bool isInit_needplayerlv;
        private int _needplayerlv;
        public int needplayerlv
        {
            get
            {
                if (!isInit_needplayerlv) { isInit_needplayerlv = true; _needplayerlv = GetInt("needplayerlv"); }
                return _needplayerlv;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
