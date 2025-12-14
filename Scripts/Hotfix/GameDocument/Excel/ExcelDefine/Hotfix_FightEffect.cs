using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightEffect : HotfixConfigBase
    {
        /// <summary> 战斗特效Id * </summary>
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

        /// <summary> 特效名称  </summary>
        private bool isInit_name;
        private string _name;
        public string name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetString("name"); }
                return _name;
            }
        }

        /// <summary> 特效挂点  </summary>
        private bool isInit_point;
        private int _point;
        public int point
        {
            get
            {
                if (!isInit_point) { isInit_point = true; _point = GetInt("point"); }
                return _point;
            }
        }

        /// <summary> 特效持续时间  </summary>
        private bool isInit_duration;
        private float _duration;
        public float duration
        {
            get
            {
                if (!isInit_duration) { isInit_duration = true; _duration = GetFloat("duration"); }
                return _duration;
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
