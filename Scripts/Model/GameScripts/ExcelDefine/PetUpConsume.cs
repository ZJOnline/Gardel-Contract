using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetUpConsume : ConfigBase
    {
        /// <summary> 升级类型  </summary>
        public int uptype;
        /// <summary> 需要经验  </summary>
        public int needexp;
        /// <summary> 需要宠物等级  </summary>
        public int needpetlv;
        /// <summary> 当前等级/星级/觉醒等级  </summary>
        public int uplvl;
        /// <summary> 宠物id  </summary>
        public int petcfgid;
        /// <summary> 需要消耗  </summary>
        public List<List<int>> upconsume;
        /// <summary> 成功几率*1000  </summary>
        public int upsucrate;
        /// <summary> 额外消耗  </summary>
        public List<List<int>> extraconsume;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
