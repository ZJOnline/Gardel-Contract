using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightSpecialState : HotfixConfigBase
    {
        /// <summary> 特殊效果Id * </summary>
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

        /// <summary> 是否战斗飘字  </summary>
        private bool isInit_isshowhud;
        private bool _isshowhud;
        public bool isshowhud
        {
            get
            {
                if (!isInit_isshowhud) { isInit_isshowhud = true; _isshowhud = GetBool("isshowhud"); }
                return _isshowhud;
            }
        }

        /// <summary> 是否可寻路  </summary>
        private bool isInit_canpath;
        private bool _canpath;
        public bool canpath
        {
            get
            {
                if (!isInit_canpath) { isInit_canpath = true; _canpath = GetBool("canpath"); }
                return _canpath;
            }
        }

        /// <summary> 是否可放普攻  </summary>
        private bool isInit_canusenormalattack;
        private bool _canusenormalattack;
        public bool canusenormalattack
        {
            get
            {
                if (!isInit_canusenormalattack) { isInit_canusenormalattack = true; _canusenormalattack = GetBool("canusenormalattack"); }
                return _canusenormalattack;
            }
        }

        /// <summary> 是否可放技能  </summary>
        private bool isInit_canuseskill;
        private bool _canuseskill;
        public bool canuseskill
        {
            get
            {
                if (!isInit_canuseskill) { isInit_canuseskill = true; _canuseskill = GetBool("canuseskill"); }
                return _canuseskill;
            }
        }

        /// <summary> 是否可被技能选中  </summary>
        private bool isInit_canbeselected;
        private bool _canbeselected;
        public bool canbeselected
        {
            get
            {
                if (!isInit_canbeselected) { isInit_canbeselected = true; _canbeselected = GetBool("canbeselected"); }
                return _canbeselected;
            }
        }

        /// <summary> 是否会受到伤害  </summary>
        private bool isInit_canbedmged;
        private bool _canbedmged;
        public bool canbedmged
        {
            get
            {
                if (!isInit_canbedmged) { isInit_canbedmged = true; _canbedmged = GetBool("canbedmged"); }
                return _canbedmged;
            }
        }

        /// <summary> 是否暂停动作  </summary>
        private bool isInit_ispauseanimation;
        private bool _ispauseanimation;
        public bool ispauseanimation
        {
            get
            {
                if (!isInit_ispauseanimation) { isInit_ispauseanimation = true; _ispauseanimation = GetBool("ispauseanimation"); }
                return _ispauseanimation;
            }
        }

        /// <summary> 是否暂停技能CD  </summary>
        private bool isInit_ispauseskillcd;
        private bool _ispauseskillcd;
        public bool ispauseskillcd
        {
            get
            {
                if (!isInit_ispauseskillcd) { isInit_ispauseskillcd = true; _ispauseskillcd = GetBool("ispauseskillcd"); }
                return _ispauseskillcd;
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
