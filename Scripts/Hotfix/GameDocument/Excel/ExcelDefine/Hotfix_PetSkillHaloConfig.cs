using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetSkillHaloConfig : HotfixConfigBase
    {
        /// <summary> 技能光环id * </summary>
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

        /// <summary> 光环类型  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 目标对象  </summary>
        private bool isInit_campmask;
        private int _campmask;
        public int campmask
        {
            get
            {
                if (!isInit_campmask) { isInit_campmask = true; _campmask = GetInt("campmask"); }
                return _campmask;
            }
        }

        /// <summary> 目标条件  </summary>
        private bool isInit_targetcondition;
        private List<List<int>> _targetcondition;
        public List<List<int>> targetcondition
        {
            get
            {
                if (!isInit_targetcondition) { isInit_targetcondition = true; _targetcondition = GetIntList2("targetcondition"); }
                return _targetcondition;
            }
        }

        /// <summary> 范围  </summary>
        private bool isInit_range;
        private float _range;
        public float range
        {
            get
            {
                if (!isInit_range) { isInit_range = true; _range = GetFloat("range"); }
                return _range;
            }
        }

        /// <summary>
        ///最大目标数量,0为无限制
        ///（只对光环类型0生效）
        /// </summary>
        private bool isInit_maxtargetnum;
        private int _maxtargetnum;
        public int maxtargetnum
        {
            get
            {
                if (!isInit_maxtargetnum) { isInit_maxtargetnum = true; _maxtargetnum = GetInt("maxtargetnum"); }
                return _maxtargetnum;
            }
        }

        /// <summary> 效果  </summary>
        private bool isInit_skilleffect;
        private List<List<float>> _skilleffect;
        public List<List<float>> skilleffect
        {
            get
            {
                if (!isInit_skilleffect) { isInit_skilleffect = true; _skilleffect = GetFloatList2("skilleffect"); }
                return _skilleffect;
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
