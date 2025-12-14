using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class NewForeignInvasionWaveConfig : ConfigBase
    {
        /// <summary> 建筑ID  </summary>
        public int linkbuildingid;
        /// <summary> 波次  </summary>
        public int wave;
        /// <summary> 波次奖励  </summary>
        public int battlerewards;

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
