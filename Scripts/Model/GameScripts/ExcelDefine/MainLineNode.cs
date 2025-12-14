using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineNode : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 显示的名称  </summary>
        public int showname;
        /// <summary> 名称参数  </summary>
        public List<string> nameargs;
        /// <summary> 节点类型  </summary>
        public int nodetype;
        /// <summary> 奖励  </summary>
        public List<List<int>> reward;
        /// <summary> 图片资源  </summary>
        public int noderes;
        /// <summary> 图片资源  </summary>
        public int nodeoperatres;
        /// <summary> 阵容  </summary>
        public int fightmakeid;
        /// <summary> 前置节点  </summary>
        public List<int> prevnodeid;
        /// <summary> 后置节点  </summary>
        public List<int> afternodeid;
        /// <summary> 前剧情  </summary>
        public List<int> beforeplot;
        /// <summary> 后剧情  </summary>
        public List<int> laterplot;
        /// <summary> 节点简介  </summary>
        public List<int> nodedesc;
        /// <summary> 挂机资源产出  </summary>
        public List<List<int>> onhookresourceoutput;
        /// <summary> 挂机随机奖励池  </summary>
        public List<List<int>> onhookrandompool;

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
