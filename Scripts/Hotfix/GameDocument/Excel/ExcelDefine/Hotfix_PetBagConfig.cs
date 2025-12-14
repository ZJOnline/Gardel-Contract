using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetBagConfig : HotfixConfigBase
    {
        /// <summary> 当前扩充次数 * </summary>
        private bool isInit_enlargetime;
        private int _enlargetime;
        public int enlargetime
        {
            get
            {
                if (!isInit_enlargetime) { isInit_enlargetime = true; _enlargetime = GetInt("enlargetime"); }
                return _enlargetime;
            }
        }

        /// <summary> 宠物背包扩充消耗道具  </summary>
        private bool isInit_petbagconsume;
        private List<int> _petbagconsume;
        public List<int> petbagconsume
        {
            get
            {
                if (!isInit_petbagconsume) { isInit_petbagconsume = true; _petbagconsume = GetIntList("petbagconsume"); }
                return _petbagconsume;
            }
        }

        /// <summary> 道具背包单次扩充数量  </summary>
        private bool isInit_petbagenlarge;
        private int _petbagenlarge;
        public int petbagenlarge
        {
            get
            {
                if (!isInit_petbagenlarge) { isInit_petbagenlarge = true; _petbagenlarge = GetInt("petbagenlarge"); }
                return _petbagenlarge;
            }
        }

        /// <summary> 符文背包扩充消耗道具  </summary>
        private bool isInit_petrunebagconsume;
        private List<int> _petrunebagconsume;
        public List<int> petrunebagconsume
        {
            get
            {
                if (!isInit_petrunebagconsume) { isInit_petrunebagconsume = true; _petrunebagconsume = GetIntList("petrunebagconsume"); }
                return _petrunebagconsume;
            }
        }

        /// <summary> 符文背包单次扩充数量  </summary>
        private bool isInit_petrunebagenlarge;
        private int _petrunebagenlarge;
        public int petrunebagenlarge
        {
            get
            {
                if (!isInit_petrunebagenlarge) { isInit_petrunebagenlarge = true; _petrunebagenlarge = GetInt("petrunebagenlarge"); }
                return _petrunebagenlarge;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "enlargetime":
					return enlargetime;
				default:
					return null;
			}
		}
    }
}
