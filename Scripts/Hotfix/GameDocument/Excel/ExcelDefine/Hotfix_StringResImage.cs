using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_StringResImage : HotfixConfigBase
    {
        /// <summary> 編號 * </summary>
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

        /// <summary> 图片编号  </summary>
        private bool isInit_imagename;
        private string _imagename;
        public string imagename
        {
            get
            {
                if (!isInit_imagename) { isInit_imagename = true; _imagename = GetString("imagename"); }
                return _imagename;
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
