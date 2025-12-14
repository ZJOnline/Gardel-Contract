using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_NewForeignInvasionBuildingsConfig : HotfixConfigBase
    {
        /// <summary> 建筑ID * </summary>
        private bool isInit_buildingid;
        private int _buildingid;
        public int buildingid
        {
            get
            {
                if (!isInit_buildingid) { isInit_buildingid = true; _buildingid = GetInt("buildingid"); }
                return _buildingid;
            }
        }

        /// <summary> 解放奖励  </summary>
        private bool isInit_freerewards;
        private List<List<int>> _freerewards;
        public List<List<int>> freerewards
        {
            get
            {
                if (!isInit_freerewards) { isInit_freerewards = true; _freerewards = GetIntList2("freerewards"); }
                return _freerewards;
            }
        }

        /// <summary> 战斗场景  </summary>
        private bool isInit_fightmake;
        private int _fightmake;
        public int fightmake
        {
            get
            {
                if (!isInit_fightmake) { isInit_fightmake = true; _fightmake = GetInt("fightmake"); }
                return _fightmake;
            }
        }

        /// <summary> 陨石大小  </summary>
        private bool isInit_stonesize;
        private float _stonesize;
        public float stonesize
        {
            get
            {
                if (!isInit_stonesize) { isInit_stonesize = true; _stonesize = GetFloat("stonesize"); }
                return _stonesize;
            }
        }

        /// <summary> 陨石延迟时间  </summary>
        private bool isInit_delaytime;
        private float _delaytime;
        public float delaytime
        {
            get
            {
                if (!isInit_delaytime) { isInit_delaytime = true; _delaytime = GetFloat("delaytime"); }
                return _delaytime;
            }
        }

        /// <summary> 陨石的爆炸位置  </summary>
        private bool isInit_y;
        private float _y;
        public float y
        {
            get
            {
                if (!isInit_y) { isInit_y = true; _y = GetFloat("y"); }
                return _y;
            }
        }

        /// <summary> 加载火的预制件名称  </summary>
        private bool isInit_firename;
        private string _firename;
        public string firename
        {
            get
            {
                if (!isInit_firename) { isInit_firename = true; _firename = GetString("firename"); }
                return _firename;
            }
        }

        /// <summary> 火的位置  </summary>
        private bool isInit_firey;
        private float _firey;
        public float firey
        {
            get
            {
                if (!isInit_firey) { isInit_firey = true; _firey = GetFloat("firey"); }
                return _firey;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "buildingid":
					return buildingid;
				default:
					return null;
			}
		}
    }
}
