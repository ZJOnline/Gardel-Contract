using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MailTemplateConfig : HotfixConfigBase
    {
        /// <summary> 範本ID * </summary>
        private bool isInit_templateid;
        private int _templateid;
        public int templateid
        {
            get
            {
                if (!isInit_templateid) { isInit_templateid = true; _templateid = GetInt("templateid"); }
                return _templateid;
            }
        }

        /// <summary> 郵件類型  </summary>
        private bool isInit_mailtype;
        private int _mailtype;
        public int mailtype
        {
            get
            {
                if (!isInit_mailtype) { isInit_mailtype = true; _mailtype = GetInt("mailtype"); }
                return _mailtype;
            }
        }

        /// <summary> 寄件者  </summary>
        private bool isInit_sender;
        private int _sender;
        public int sender
        {
            get
            {
                if (!isInit_sender) { isInit_sender = true; _sender = GetInt("sender"); }
                return _sender;
            }
        }

        /// <summary> 標題  </summary>
        private bool isInit_title_tipids;
        private int _title_tipids;
        public int title_tipids
        {
            get
            {
                if (!isInit_title_tipids) { isInit_title_tipids = true; _title_tipids = GetInt("title_tipids"); }
                return _title_tipids;
            }
        }

        /// <summary> 正文  </summary>
        private bool isInit_body_tipsid;
        private int _body_tipsid;
        public int body_tipsid
        {
            get
            {
                if (!isInit_body_tipsid) { isInit_body_tipsid = true; _body_tipsid = GetInt("body_tipsid"); }
                return _body_tipsid;
            }
        }

        /// <summary> 附件  </summary>
        private bool isInit_attachment;
        private List<List<int>> _attachment;
        public List<List<int>> attachment
        {
            get
            {
                if (!isInit_attachment) { isInit_attachment = true; _attachment = GetIntList2("attachment"); }
                return _attachment;
            }
        }

        /// <summary> 有效期（天）  </summary>
        private bool isInit_expiretime;
        private int _expiretime;
        public int expiretime
        {
            get
            {
                if (!isInit_expiretime) { isInit_expiretime = true; _expiretime = GetInt("expiretime"); }
                return _expiretime;
            }
        }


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
