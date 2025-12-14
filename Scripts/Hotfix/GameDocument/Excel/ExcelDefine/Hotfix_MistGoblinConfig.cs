using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistGoblinConfig : HotfixConfigBase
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

        /// <summary> 快速逃跑随机点  </summary>
        private bool isInit_escapepos;
        private List<List<int>> _escapepos;
        public List<List<int>> escapepos
        {
            get
            {
                if (!isInit_escapepos) { isInit_escapepos = true; _escapepos = GetIntList2("escapepos"); }
                return _escapepos;
            }
        }

        /// <summary> 待机气泡  </summary>
        private bool isInit_idleword;
        private int _idleword;
        public int idleword
        {
            get
            {
                if (!isInit_idleword) { isInit_idleword = true; _idleword = GetInt("idleword"); }
                return _idleword;
            }
        }

        /// <summary> 逃跑气泡  </summary>
        private bool isInit_escapeword;
        private int _escapeword;
        public int escapeword
        {
            get
            {
                if (!isInit_escapeword) { isInit_escapeword = true; _escapeword = GetInt("escapeword"); }
                return _escapeword;
            }
        }

        /// <summary> 捕获气泡  </summary>
        private bool isInit_deadword;
        private int _deadword;
        public int deadword
        {
            get
            {
                if (!isInit_deadword) { isInit_deadword = true; _deadword = GetInt("deadword"); }
                return _deadword;
            }
        }

        /// <summary> 快速逃跑气泡  </summary>
        private bool isInit_quickescapeword;
        private int _quickescapeword;
        public int quickescapeword
        {
            get
            {
                if (!isInit_quickescapeword) { isInit_quickescapeword = true; _quickescapeword = GetInt("quickescapeword"); }
                return _quickescapeword;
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
