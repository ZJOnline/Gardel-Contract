using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistUnitWord : HotfixConfigBase
    {
        /// <summary> 气泡组Id * </summary>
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

        /// <summary> 气泡文字Id  </summary>
        private bool isInit_words;
        private List<int> _words;
        public List<int> words
        {
            get
            {
                if (!isInit_words) { isInit_words = true; _words = GetIntList("words"); }
                return _words;
            }
        }

        /// <summary> 持续时间  </summary>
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

        /// <summary> 间隔时间  </summary>
        private bool isInit_interval;
        private float _interval;
        public float interval
        {
            get
            {
                if (!isInit_interval) { isInit_interval = true; _interval = GetFloat("interval"); }
                return _interval;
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
