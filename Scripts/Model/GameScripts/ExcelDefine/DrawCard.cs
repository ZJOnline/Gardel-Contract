using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class DrawCard : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 抽卡最高品质  </summary>
        public int highestquality;
        /// <summary> 抽卡自选单个种族选择个数限制  </summary>
        public int selectedeachpettypelimit;
        /// <summary> 友情抽卡消耗  </summary>
        public List<int> frienddrawcardconsume;
        /// <summary> 单次友情增长经验值  </summary>
        public int eachfriendexp;
        /// <summary> 普通抽卡保底抽卡次数  </summary>
        public int commonmustdrawcount;
        /// <summary> 普通抽卡单次消耗道具  </summary>
        public int commomdrawcardconsumeitem;
        /// <summary> 普通抽卡单次消耗钻石数量  </summary>
        public int commondrawcarddiamond;
        /// <summary> 普通抽卡单次增加的经验值  </summary>
        public int eachcommonexp;
        /// <summary> 普通抽卡钻石折扣  </summary>
        public int drawcommondiamonddiscount;
        /// <summary> 开启高级抽卡需要的经验值  </summary>
        public List<int> openhighcardneedexp;
        /// <summary> 高级单抽累积概率增长  </summary>
        public int singlehightcardrateincrease;
        /// <summary> 低级召唤书配置Id  </summary>
        public int lowbookcfgid;
        /// <summary> 高级召唤书配置Id  </summary>
        public int highbookcfgid;
        /// <summary> 高级抽卡中途重置消耗1  </summary>
        public List<int> unfinishedresetfirst;
        /// <summary> 高级抽卡中途重置消耗2  </summary>
        public List<int> unfinishedresetseconed;
        /// <summary> 高级抽卡花费  </summary>
        public List<int> drawhighcardconsume;
        /// <summary> 高级抽卡固定品质权重  </summary>
        public List<List<int>> highcardqualityweight;
        /// <summary> 展示资源  </summary>
        public List<List<int>> showres;
        /// <summary> 友情抽卡概率（客户端显示）  </summary>
        public List<List<int>> friendview;
        /// <summary> 普通抽卡概率（客户端显示）  </summary>
        public List<List<int>> commonview;
        /// <summary> 高级抽卡概率（客户端显示）  </summary>
        public List<List<int>> highview;
        /// <summary> 高级抽卡图片引导  </summary>
        public List<string> superguideimgs;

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
