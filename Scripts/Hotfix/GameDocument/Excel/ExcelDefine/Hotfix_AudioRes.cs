using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_AudioRes : HotfixConfigBase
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

        /// <summary> 简中内容  </summary>
        private bool isInit_content_cn;
        private string _content_cn;
        public string content_cn
        {
            get
            {
                if (!isInit_content_cn) { isInit_content_cn = true; _content_cn = GetString("content_cn"); }
                return _content_cn;
            }
        }

        /// <summary> 繁中内容  </summary>
        private bool isInit_content_tw;
        private string _content_tw;
        public string content_tw
        {
            get
            {
                if (!isInit_content_tw) { isInit_content_tw = true; _content_tw = GetString("content_tw"); }
                return _content_tw;
            }
        }

        /// <summary> 英文  </summary>
        private bool isInit_content_en;
        private string _content_en;
        public string content_en
        {
            get
            {
                if (!isInit_content_en) { isInit_content_en = true; _content_en = GetString("content_en"); }
                return _content_en;
            }
        }

        /// <summary>   </summary>
        private bool isInit_volume;
        private int _volume;
        public int volume
        {
            get
            {
                if (!isInit_volume) { isInit_volume = true; _volume = GetInt("volume"); }
                return _volume;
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
