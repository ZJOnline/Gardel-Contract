using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetBornConfig : HotfixConfigBase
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

        /// <summary> 出生状态持续时间  </summary>
        private bool isInit_outtime;
        private float _outtime;
        public float outtime
        {
            get
            {
                if (!isInit_outtime) { isInit_outtime = true; _outtime = GetFloat("outtime"); }
                return _outtime;
            }
        }

        /// <summary> 出生动作  </summary>
        private bool isInit_actionname;
        private string _actionname;
        public string actionname
        {
            get
            {
                if (!isInit_actionname) { isInit_actionname = true; _actionname = GetString("actionname"); }
                return _actionname;
            }
        }

        /// <summary> 出生特效Id（一定要配特效时间)  </summary>
        private bool isInit_fxid;
        private int _fxid;
        public int fxid
        {
            get
            {
                if (!isInit_fxid) { isInit_fxid = true; _fxid = GetInt("fxid"); }
                return _fxid;
            }
        }

        /// <summary> 生存时间  </summary>
        private bool isInit_lifetime;
        private float _lifetime;
        public float lifetime
        {
            get
            {
                if (!isInit_lifetime) { isInit_lifetime = true; _lifetime = GetFloat("lifetime"); }
                return _lifetime;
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
