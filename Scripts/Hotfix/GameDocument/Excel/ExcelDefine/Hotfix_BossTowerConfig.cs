using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BossTowerConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 解锁等级  </summary>
        private bool isInit_unlevel;
        private int _unlevel;
        public int unlevel
        {
            get
            {
                if (!isInit_unlevel) { isInit_unlevel = true; _unlevel = GetInt("unlevel"); }
                return _unlevel;
            }
        }

        /// <summary> 地狱怪物首通奖励  </summary>
        private bool isInit_unbeatablefirstreward;
        private int _unbeatablefirstreward;
        public int unbeatablefirstreward
        {
            get
            {
                if (!isInit_unbeatablefirstreward) { isInit_unbeatablefirstreward = true; _unbeatablefirstreward = GetInt("unbeatablefirstreward"); }
                return _unbeatablefirstreward;
            }
        }

        /// <summary> 地狱怪物阵容ID  </summary>
        private bool isInit_unbeatablefightmakeid;
        private int _unbeatablefightmakeid;
        public int unbeatablefightmakeid
        {
            get
            {
                if (!isInit_unbeatablefightmakeid) { isInit_unbeatablefightmakeid = true; _unbeatablefightmakeid = GetInt("unbeatablefightmakeid"); }
                return _unbeatablefightmakeid;
            }
        }

        /// <summary> 通关次数限制  </summary>
        private bool isInit_passlimit;
        private int _passlimit;
        public int passlimit
        {
            get
            {
                if (!isInit_passlimit) { isInit_passlimit = true; _passlimit = GetInt("passlimit"); }
                return _passlimit;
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
