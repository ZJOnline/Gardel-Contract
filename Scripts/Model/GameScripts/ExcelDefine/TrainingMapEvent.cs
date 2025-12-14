using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TrainingMapEvent : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 提示内容  </summary>
        public int tips;
        /// <summary> 选项奖励  </summary>
        public List<List<int>> reward;
        /// <summary> 后续事件  </summary>
        public List<int> events;
        /// <summary> 选项按钮  </summary>
        public int btntext;
        /// <summary> NPC头像  </summary>
        public string npcheadimg;
        /// <summary> NPC名字  </summary>
        public int npcname;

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
