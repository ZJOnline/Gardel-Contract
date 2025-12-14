using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_EmojiConfig : HotfixConfigBase
    {
        /// <summary> 表情资源 * </summary>
        private bool isInit_emojires;
        private string _emojires;
        public string emojires
        {
            get
            {
                if (!isInit_emojires) { isInit_emojires = true; _emojires = GetString("emojires"); }
                return _emojires;
            }
        }

        /// <summary> 表情描述  </summary>
        private bool isInit_emojides;
        private int _emojides;
        public int emojides
        {
            get
            {
                if (!isInit_emojides) { isInit_emojides = true; _emojides = GetInt("emojides"); }
                return _emojides;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "emojires":
					return emojires;
				default:
					return null;
			}
		}
    }
}
