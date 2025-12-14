using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StringResImage : ConfigBase
    {
        /// <summary> 編號 * </summary>
        public int id;
        /// <summary> 图片编号  </summary>
        public string imagename;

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
