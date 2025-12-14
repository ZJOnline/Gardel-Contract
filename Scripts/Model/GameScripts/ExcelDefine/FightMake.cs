using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightMake : ConfigBase
    {
        /// <summary> 副本id * </summary>
        public int id;
        /// <summary> 名字  </summary>
        public int name;
        /// <summary> 名字参数  </summary>
        public List<string> nameargs;
        /// <summary> 副本地图Id  </summary>
        public int mapid;
        /// <summary> 副本时间（单位秒）  </summary>
        public int duration;
        /// <summary> 通关奖励  </summary>
        public int rewardid;
        /// <summary>
        ///所需战斗力阈值
        ///(动态战力填-1)
        /// </summary>
        public int needfightpower;
        /// <summary> Boss属性千分比修正  </summary>
        public List<List<int>> bosspropertyext;
        /// <summary> 怪物属性千分比修正（包括Boss)  </summary>
        public List<List<int>> monsterpropertyext;
        /// <summary> PVE基地血量  </summary>
        public int basementhp;
        /// <summary> 胜利条件  </summary>
        public List<int> winconditions;
        /// <summary> 时间到处理类型  </summary>
        public int timeouttype;
        /// <summary> 胜利条件描述  </summary>
        public int winconditiondes;
        /// <summary> 随机Loading界面背景图(从LoadingBgRandom读取)  </summary>
        public int loadingbgid;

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
