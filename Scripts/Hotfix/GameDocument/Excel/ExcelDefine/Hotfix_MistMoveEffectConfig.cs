using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistMoveEffectConfig : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 过期时间  </summary>
        private bool isInit_expiretime;
        private int _expiretime;
        public int expiretime
        {
            get
            {
                if (!isInit_expiretime) { isInit_expiretime = true; _expiretime = GetInt("expiretime"); }
                return _expiretime;
            }
        }

        /// <summary> 加成数值  </summary>
        private bool isInit_showadditionamount;
        private List<List<int>> _showadditionamount;
        public List<List<int>> showadditionamount
        {
            get
            {
                if (!isInit_showadditionamount) { isInit_showadditionamount = true; _showadditionamount = GetIntList2("showadditionamount"); }
                return _showadditionamount;
            }
        }

        /// <summary> UI特效预制件  </summary>
        private bool isInit_effectprefab;
        private string _effectprefab;
        public string effectprefab
        {
            get
            {
                if (!isInit_effectprefab) { isInit_effectprefab = true; _effectprefab = GetString("effectprefab"); }
                return _effectprefab;
            }
        }

        /// <summary> 场景特效预制件  </summary>
        private bool isInit_sceneeffect;
        private string _sceneeffect;
        public string sceneeffect
        {
            get
            {
                if (!isInit_sceneeffect) { isInit_sceneeffect = true; _sceneeffect = GetString("sceneeffect"); }
                return _sceneeffect;
            }
        }

        /// <summary> 拖尾名称  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 详细描述  </summary>
        private bool isInit_description;
        private int _description;
        public int description
        {
            get
            {
                if (!isInit_description) { isInit_description = true; _description = GetInt("description"); }
                return _description;
            }
        }

        /// <summary> 获得条件  </summary>
        private bool isInit_qualify;
        private int _qualify;
        public int qualify
        {
            get
            {
                if (!isInit_qualify) { isInit_qualify = true; _qualify = GetInt("qualify"); }
                return _qualify;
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
