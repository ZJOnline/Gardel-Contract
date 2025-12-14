using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TrainingLuckPoolLittle : HotfixConfigBase
    {
        /// <summary> 池子 * </summary>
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

        /// <summary> 品质  </summary>
        private bool isInit_grade;
        private int _grade;
        public int grade
        {
            get
            {
                if (!isInit_grade) { isInit_grade = true; _grade = GetInt("grade"); }
                return _grade;
            }
        }

        /// <summary> 祝福卡(祝福卡ID,权重|...)  </summary>
        private bool isInit_cards;
        private List<List<int>> _cards;
        public List<List<int>> cards
        {
            get
            {
                if (!isInit_cards) { isInit_cards = true; _cards = GetIntList2("cards"); }
                return _cards;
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
