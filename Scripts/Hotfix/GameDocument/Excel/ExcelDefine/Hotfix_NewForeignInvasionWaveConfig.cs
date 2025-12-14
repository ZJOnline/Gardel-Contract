using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_NewForeignInvasionWaveConfig : HotfixConfigBase
    {
        /// <summary> 建筑ID  </summary>
        private bool isInit_linkbuildingid;
        private int _linkbuildingid;
        public int linkbuildingid
        {
            get
            {
                if (!isInit_linkbuildingid) { isInit_linkbuildingid = true; _linkbuildingid = GetInt("linkbuildingid"); }
                return _linkbuildingid;
            }
        }

        /// <summary> 波次  </summary>
        private bool isInit_wave;
        private int _wave;
        public int wave
        {
            get
            {
                if (!isInit_wave) { isInit_wave = true; _wave = GetInt("wave"); }
                return _wave;
            }
        }

        /// <summary> 波次奖励  </summary>
        private bool isInit_battlerewards;
        private int _battlerewards;
        public int battlerewards
        {
            get
            {
                if (!isInit_battlerewards) { isInit_battlerewards = true; _battlerewards = GetInt("battlerewards"); }
                return _battlerewards;
            }
        }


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
