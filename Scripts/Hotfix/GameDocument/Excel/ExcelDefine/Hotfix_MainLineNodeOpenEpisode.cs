using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineNodeOpenEpisode : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 开放的插曲节点  </summary>
        private bool isInit_episodeid;
        private int _episodeid;
        public int episodeid
        {
            get
            {
                if (!isInit_episodeid) { isInit_episodeid = true; _episodeid = GetInt("episodeid"); }
                return _episodeid;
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
