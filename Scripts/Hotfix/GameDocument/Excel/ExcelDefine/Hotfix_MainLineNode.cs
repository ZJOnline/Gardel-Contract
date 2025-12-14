using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineNode : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 显示的名称  </summary>
        private bool isInit_showname;
        private int _showname;
        public int showname
        {
            get
            {
                if (!isInit_showname) { isInit_showname = true; _showname = GetInt("showname"); }
                return _showname;
            }
        }

        /// <summary> 名称参数  </summary>
        private bool isInit_nameargs;
        private List<string> _nameargs;
        public List<string> nameargs
        {
            get
            {
                if (!isInit_nameargs) { isInit_nameargs = true; _nameargs = GetStringList("nameargs"); }
                return _nameargs;
            }
        }

        /// <summary> 节点类型  </summary>
        private bool isInit_nodetype;
        private int _nodetype;
        public int nodetype
        {
            get
            {
                if (!isInit_nodetype) { isInit_nodetype = true; _nodetype = GetInt("nodetype"); }
                return _nodetype;
            }
        }

        /// <summary> 奖励  </summary>
        private bool isInit_reward;
        private List<List<int>> _reward;
        public List<List<int>> reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetIntList2("reward"); }
                return _reward;
            }
        }

        /// <summary> 图片资源  </summary>
        private bool isInit_noderes;
        private int _noderes;
        public int noderes
        {
            get
            {
                if (!isInit_noderes) { isInit_noderes = true; _noderes = GetInt("noderes"); }
                return _noderes;
            }
        }

        /// <summary> 图片资源  </summary>
        private bool isInit_nodeoperatres;
        private int _nodeoperatres;
        public int nodeoperatres
        {
            get
            {
                if (!isInit_nodeoperatres) { isInit_nodeoperatres = true; _nodeoperatres = GetInt("nodeoperatres"); }
                return _nodeoperatres;
            }
        }

        /// <summary> 阵容  </summary>
        private bool isInit_fightmakeid;
        private int _fightmakeid;
        public int fightmakeid
        {
            get
            {
                if (!isInit_fightmakeid) { isInit_fightmakeid = true; _fightmakeid = GetInt("fightmakeid"); }
                return _fightmakeid;
            }
        }

        /// <summary> 前置节点  </summary>
        private bool isInit_prevnodeid;
        private List<int> _prevnodeid;
        public List<int> prevnodeid
        {
            get
            {
                if (!isInit_prevnodeid) { isInit_prevnodeid = true; _prevnodeid = GetIntList("prevnodeid"); }
                return _prevnodeid;
            }
        }

        /// <summary> 后置节点  </summary>
        private bool isInit_afternodeid;
        private List<int> _afternodeid;
        public List<int> afternodeid
        {
            get
            {
                if (!isInit_afternodeid) { isInit_afternodeid = true; _afternodeid = GetIntList("afternodeid"); }
                return _afternodeid;
            }
        }

        /// <summary> 前剧情  </summary>
        private bool isInit_beforeplot;
        private List<int> _beforeplot;
        public List<int> beforeplot
        {
            get
            {
                if (!isInit_beforeplot) { isInit_beforeplot = true; _beforeplot = GetIntList("beforeplot"); }
                return _beforeplot;
            }
        }

        /// <summary> 后剧情  </summary>
        private bool isInit_laterplot;
        private List<int> _laterplot;
        public List<int> laterplot
        {
            get
            {
                if (!isInit_laterplot) { isInit_laterplot = true; _laterplot = GetIntList("laterplot"); }
                return _laterplot;
            }
        }

        /// <summary> 节点简介  </summary>
        private bool isInit_nodedesc;
        private List<int> _nodedesc;
        public List<int> nodedesc
        {
            get
            {
                if (!isInit_nodedesc) { isInit_nodedesc = true; _nodedesc = GetIntList("nodedesc"); }
                return _nodedesc;
            }
        }

        /// <summary> 挂机资源产出  </summary>
        private bool isInit_onhookresourceoutput;
        private List<List<int>> _onhookresourceoutput;
        public List<List<int>> onhookresourceoutput
        {
            get
            {
                if (!isInit_onhookresourceoutput) { isInit_onhookresourceoutput = true; _onhookresourceoutput = GetIntList2("onhookresourceoutput"); }
                return _onhookresourceoutput;
            }
        }

        /// <summary> 挂机随机奖励池  </summary>
        private bool isInit_onhookrandompool;
        private List<List<int>> _onhookrandompool;
        public List<List<int>> onhookrandompool
        {
            get
            {
                if (!isInit_onhookrandompool) { isInit_onhookrandompool = true; _onhookrandompool = GetIntList2("onhookrandompool"); }
                return _onhookrandompool;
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
