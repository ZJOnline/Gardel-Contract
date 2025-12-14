using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistBuffConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 名称  </summary>
        public int name;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> buff持续时间  </summary>
        public int lifetime;
        /// <summary> 最大堆叠数  </summary>
        public int maxstackcount;
        /// <summary> 是否是读条buff  </summary>
        public bool isprogressbuff;
        /// <summary> 是否是Debuff  </summary>
        public bool isdebuff;
        /// <summary> buff特效  </summary>
        public string effect;
        /// <summary> buff出现特效  </summary>
        public string showeffect;
        /// <summary> buff出现音效  </summary>
        public int showsound;
        /// <summary> buff出现动作  </summary>
        public string showanimation;
        /// <summary> 是否展示在buff栏位  </summary>
        public bool showinbuffbar;
        /// <summary> buff出现时是否弹出文字提示  </summary>
        public bool showtext;
        /// <summary> buff描述  </summary>
        public int buffdescribe;
        /// <summary> buff图标  </summary>
        public string bufficon;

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
