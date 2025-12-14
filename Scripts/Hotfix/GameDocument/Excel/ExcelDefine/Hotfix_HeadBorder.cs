using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_HeadBorder : HotfixConfigBase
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

        /// <summary> 头像框资源名  </summary>
        private bool isInit_borderres;
        private string _borderres;
        public string borderres
        {
            get
            {
                if (!isInit_borderres) { isInit_borderres = true; _borderres = GetString("borderres"); }
                return _borderres;
            }
        }

        /// <summary> 默认头像框  </summary>
        private bool isInit_isdefault;
        private bool _isdefault;
        public bool isdefault
        {
            get
            {
                if (!isInit_isdefault) { isInit_isdefault = true; _isdefault = GetBool("isdefault"); }
                return _isdefault;
            }
        }

        /// <summary> 获取后到期时间  </summary>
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

        /// <summary> 支持竞技场排名显示的资源  </summary>
        private bool isInit_showarenarankres;
        private string _showarenarankres;
        public string showarenarankres
        {
            get
            {
                if (!isInit_showarenarankres) { isInit_showarenarankres = true; _showarenarankres = GetString("showarenarankres"); }
                return _showarenarankres;
            }
        }

        /// <summary> 解锁条件提示  </summary>
        private bool isInit_unlockadditiontip;
        private int _unlockadditiontip;
        public int unlockadditiontip
        {
            get
            {
                if (!isInit_unlockadditiontip) { isInit_unlockadditiontip = true; _unlockadditiontip = GetInt("unlockadditiontip"); }
                return _unlockadditiontip;
            }
        }

        /// <summary> 品质  </summary>
        private bool isInit_rarity;
        private int _rarity;
        public int rarity
        {
            get
            {
                if (!isInit_rarity) { isInit_rarity = true; _rarity = GetInt("rarity"); }
                return _rarity;
            }
        }

        /// <summary>   </summary>
        private bool isInit_title;
        private int _title;
        public int title
        {
            get
            {
                if (!isInit_title) { isInit_title = true; _title = GetInt("title"); }
                return _title;
            }
        }

        /// <summary> 描述  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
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
