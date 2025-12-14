using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineComics : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 漫画预制件名称  </summary>
        public List<string> comicsnames;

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
