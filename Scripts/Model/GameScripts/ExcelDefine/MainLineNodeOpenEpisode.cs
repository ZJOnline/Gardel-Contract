using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineNodeOpenEpisode : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 开放的插曲节点  </summary>
        public int episodeid;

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
