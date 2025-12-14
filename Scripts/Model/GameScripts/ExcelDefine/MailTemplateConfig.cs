using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MailTemplateConfig : ConfigBase
    {
        /// <summary> 範本ID * </summary>
        public int templateid;
        /// <summary> 郵件類型  </summary>
        public int mailtype;
        /// <summary> 寄件者  </summary>
        public int sender;
        /// <summary> 標題  </summary>
        public int title_tipids;
        /// <summary> 正文  </summary>
        public int body_tipsid;
        /// <summary> 附件  </summary>
        public List<List<int>> attachment;
        /// <summary> 有效期（天）  </summary>
        public int expiretime;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "templateid":
					return templateid;
				default:
					return null;
			}
		}
    }
}
