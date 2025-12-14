using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TrainingLuckPoolLittle : ConfigBase
    {
        /// <summary> 池子 * </summary>
        public int id;
        /// <summary> 品质  </summary>
        public int grade;
        /// <summary> 祝福卡(祝福卡ID,权重|...)  </summary>
        public List<List<int>> cards;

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
