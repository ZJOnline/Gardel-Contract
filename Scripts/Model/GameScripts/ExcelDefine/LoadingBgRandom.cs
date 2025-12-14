using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class LoadingBgRandom : ConfigBase
    {
        /// <summary> Id * </summary>
        public int id;
        /// <summary> 随机图片  </summary>
        public List<string> loadingbg;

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
