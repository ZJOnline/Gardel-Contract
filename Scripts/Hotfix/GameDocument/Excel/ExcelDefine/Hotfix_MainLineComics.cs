using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineComics : HotfixConfigBase
    {
        /// <summary> id * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 漫画预制件名称  </summary>
        private bool isInit_comicsnames;
        private List<string> _comicsnames;
        public List<string> comicsnames
        {
            get
            {
                if (!isInit_comicsnames) { isInit_comicsnames = true; _comicsnames = GetStringList("comicsnames"); }
                return _comicsnames;
            }
        }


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
