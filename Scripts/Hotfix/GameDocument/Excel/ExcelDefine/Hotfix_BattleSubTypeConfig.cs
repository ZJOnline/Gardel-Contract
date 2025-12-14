using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BattleSubTypeConfig : HotfixConfigBase
    {
        /// <summary> 战斗子类型 * </summary>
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

        /// <summary> 战力天平介入类型（-1为永不介入）  </summary>
        private bool isInit_fightbalancetype;
        private int _fightbalancetype;
        public int fightbalancetype
        {
            get
            {
                if (!isInit_fightbalancetype) { isInit_fightbalancetype = true; _fightbalancetype = GetInt("fightbalancetype"); }
                return _fightbalancetype;
            }
        }

        /// <summary> 战力天平介入时机  </summary>
        private bool isInit_fightbalanceratio;
        private float _fightbalanceratio;
        public float fightbalanceratio
        {
            get
            {
                if (!isInit_fightbalanceratio) { isInit_fightbalanceratio = true; _fightbalanceratio = GetFloat("fightbalanceratio"); }
                return _fightbalanceratio;
            }
        }

        /// <summary> 失败是否显示再次挑战按钮  </summary>
        private bool isInit_enabletryagain;
        private bool _enabletryagain;
        public bool enabletryagain
        {
            get
            {
                if (!isInit_enabletryagain) { isInit_enabletryagain = true; _enabletryagain = GetBool("enabletryagain"); }
                return _enabletryagain;
            }
        }

        /// <summary> PVE敌方是否计算羁绊buff  </summary>
        private bool isInit_hasmonsterbondbuff;
        private bool _hasmonsterbondbuff;
        public bool hasmonsterbondbuff
        {
            get
            {
                if (!isInit_hasmonsterbondbuff) { isInit_hasmonsterbondbuff = true; _hasmonsterbondbuff = GetBool("hasmonsterbondbuff"); }
                return _hasmonsterbondbuff;
            }
        }

        /// <summary> 是否可以跳过战斗  </summary>
        private bool isInit_isjumpbattle;
        private bool _isjumpbattle;
        public bool isjumpbattle
        {
            get
            {
                if (!isInit_isjumpbattle) { isInit_isjumpbattle = true; _isjumpbattle = GetBool("isjumpbattle"); }
                return _isjumpbattle;
            }
        }

        /// <summary> 初始是否跳过  </summary>
        private bool isInit_isinitjumpbattle;
        private bool _isinitjumpbattle;
        public bool isinitjumpbattle
        {
            get
            {
                if (!isInit_isinitjumpbattle) { isInit_isinitjumpbattle = true; _isinitjumpbattle = GetBool("isinitjumpbattle"); }
                return _isinitjumpbattle;
            }
        }

        /// <summary> 战斗失败后再次跳过提示  </summary>
        private bool isInit_jumpbattletip;
        private int _jumpbattletip;
        public int jumpbattletip
        {
            get
            {
                if (!isInit_jumpbattletip) { isInit_jumpbattletip = true; _jumpbattletip = GetInt("jumpbattletip"); }
                return _jumpbattletip;
            }
        }

        /// <summary> 是否需要支持回放  </summary>
        private bool isInit_supportedplayback;
        private bool _supportedplayback;
        public bool supportedplayback
        {
            get
            {
                if (!isInit_supportedplayback) { isInit_supportedplayback = true; _supportedplayback = GetBool("supportedplayback"); }
                return _supportedplayback;
            }
        }

        /// <summary> 自动战斗开关共享组Id  </summary>
        private bool isInit_autofightswitchgroup;
        private int _autofightswitchgroup;
        public int autofightswitchgroup
        {
            get
            {
                if (!isInit_autofightswitchgroup) { isInit_autofightswitchgroup = true; _autofightswitchgroup = GetInt("autofightswitchgroup"); }
                return _autofightswitchgroup;
            }
        }

        /// <summary> 战斗宠物场上数量上限  </summary>
        private bool isInit_battlepetlimit;
        private int _battlepetlimit;
        public int battlepetlimit
        {
            get
            {
                if (!isInit_battlepetlimit) { isInit_battlepetlimit = true; _battlepetlimit = GetInt("battlepetlimit"); }
                return _battlepetlimit;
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
