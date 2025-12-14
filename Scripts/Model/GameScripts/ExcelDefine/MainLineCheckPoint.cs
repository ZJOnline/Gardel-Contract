using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineCheckPoint : ConfigBase
    {
        /// <summary> 关卡Id * </summary>
        public int id;
        /// <summary> 关卡类型  </summary>
        public int type;
        /// <summary> 关卡子类型  </summary>
        public int subtype;
        /// <summary> 关卡解锁玩家等级  </summary>
        public int unlocklv;
        /// <summary> 关卡特效  </summary>
        public string effect;
        /// <summary> 通关关卡特效  </summary>
        public string passeffect;
        /// <summary> 关卡所属章节  </summary>
        public int mainlinemissionid;
        /// <summary> 是否是该章节最后一个关卡  </summary>
        public bool isthelastpoint;
        /// <summary> 关卡前置关卡  </summary>
        public int beforecheckpoint;
        /// <summary> 关卡后置关卡  </summary>
        public int aftercheckpoint;
        /// <summary> 关卡内节点  </summary>
        public List<int> nodelist;
        /// <summary> 节点顺序  </summary>
        public List<int> correctorder;
        /// <summary> 解锁迷雾森林层级  </summary>
        public int unlockmistlv;
        /// <summary> 关卡云特效  </summary>
        public string cloudeffect;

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
