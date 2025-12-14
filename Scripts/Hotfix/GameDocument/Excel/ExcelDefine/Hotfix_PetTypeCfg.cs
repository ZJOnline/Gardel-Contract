using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetTypeCfg : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
        private bool isInit_pettype;
        private int _pettype;
        public int pettype
        {
            get
            {
                if (!isInit_pettype) { isInit_pettype = true; _pettype = GetInt("pettype"); }
                return _pettype;
            }
        }

        /// <summary> 属性背景预制  </summary>
        private bool isInit_propertybgprefab;
        private string _propertybgprefab;
        public string propertybgprefab
        {
            get
            {
                if (!isInit_propertybgprefab) { isInit_propertybgprefab = true; _propertybgprefab = GetString("propertybgprefab"); }
                return _propertybgprefab;
            }
        }

        /// <summary> 预览背景展示  </summary>
        private bool isInit_viewbgprefab;
        private string _viewbgprefab;
        public string viewbgprefab
        {
            get
            {
                if (!isInit_viewbgprefab) { isInit_viewbgprefab = true; _viewbgprefab = GetString("viewbgprefab"); }
                return _viewbgprefab;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "pettype":
					return pettype;
				default:
					return null;
			}
		}
    }
}
