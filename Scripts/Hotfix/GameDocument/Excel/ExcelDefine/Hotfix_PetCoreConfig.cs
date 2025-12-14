using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetCoreConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 未选中的标签  </summary>
        private bool isInit_uncheckedlabel;
        private string _uncheckedlabel;
        public string uncheckedlabel
        {
            get
            {
                if (!isInit_uncheckedlabel) { isInit_uncheckedlabel = true; _uncheckedlabel = GetString("uncheckedlabel"); }
                return _uncheckedlabel;
            }
        }

        /// <summary> 选中的标签  </summary>
        private bool isInit_checkedlabel;
        private string _checkedlabel;
        public string checkedlabel
        {
            get
            {
                if (!isInit_checkedlabel) { isInit_checkedlabel = true; _checkedlabel = GetString("checkedlabel"); }
                return _checkedlabel;
            }
        }

        /// <summary> 名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 抽卡概率  </summary>
        private bool isInit_drawcardratetip;
        private int _drawcardratetip;
        public int drawcardratetip
        {
            get
            {
                if (!isInit_drawcardratetip) { isInit_drawcardratetip = true; _drawcardratetip = GetInt("drawcardratetip"); }
                return _drawcardratetip;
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
