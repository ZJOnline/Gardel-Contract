using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetDieConfig : HotfixConfigBase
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

        /// <summary> 消失时间  </summary>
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

        /// <summary> 死亡动作  </summary>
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

        /// <summary> 死亡特效Id（一定要配特效时间)  </summary>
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

        /// <summary> 材质效果  </summary>
        private bool isInit_mattype;
        private int _mattype;
        public int mattype
        {
            get
            {
                if (!isInit_mattype) { isInit_mattype = true; _mattype = GetInt("mattype"); }
                return _mattype;
            }
        }

        /// <summary> 材质开始变化时间  </summary>
        private bool isInit_matbegintime;
        private float _matbegintime;
        public float matbegintime
        {
            get
            {
                if (!isInit_matbegintime) { isInit_matbegintime = true; _matbegintime = GetFloat("matbegintime"); }
                return _matbegintime;
            }
        }

        /// <summary> 材质变化时长  </summary>
        private bool isInit_matduration;
        private float _matduration;
        public float matduration
        {
            get
            {
                if (!isInit_matduration) { isInit_matduration = true; _matduration = GetFloat("matduration"); }
                return _matduration;
            }
        }

        /// <summary> 死亡技能ID  </summary>
        private bool isInit_skillid;
        private int _skillid;
        public int skillid
        {
            get
            {
                if (!isInit_skillid) { isInit_skillid = true; _skillid = GetInt("skillid"); }
                return _skillid;
            }
        }

        /// <summary> 技能持续时间  </summary>
        private bool isInit_skillduration;
        private float _skillduration;
        public float skillduration
        {
            get
            {
                if (!isInit_skillduration) { isInit_skillduration = true; _skillduration = GetFloat("skillduration"); }
                return _skillduration;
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
