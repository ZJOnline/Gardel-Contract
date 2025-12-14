using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarJobTileConfig : HotfixConfigBase
    {
        /// <summary> 职位等级 * </summary>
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

        /// <summary> 最大携带宠物数  </summary>
        private bool isInit_maxpetcount;
        private int _maxpetcount;
        public int maxpetcount
        {
            get
            {
                if (!isInit_maxpetcount) { isInit_maxpetcount = true; _maxpetcount = GetInt("maxpetcount"); }
                return _maxpetcount;
            }
        }

        /// <summary> 队伍最大宠物数  </summary>
        private bool isInit_teammaxpetcount;
        private int _teammaxpetcount;
        public int teammaxpetcount
        {
            get
            {
                if (!isInit_teammaxpetcount) { isInit_teammaxpetcount = true; _teammaxpetcount = GetInt("teammaxpetcount"); }
                return _teammaxpetcount;
            }
        }

        /// <summary> 最大占领格子数  </summary>
        private bool isInit_maxoccupygirdcount;
        private int _maxoccupygirdcount;
        public int maxoccupygirdcount
        {
            get
            {
                if (!isInit_maxoccupygirdcount) { isInit_maxoccupygirdcount = true; _maxoccupygirdcount = GetInt("maxoccupygirdcount"); }
                return _maxoccupygirdcount;
            }
        }

        /// <summary> 最大进阶等级  </summary>
        private bool isInit_maxtechlevel;
        private int _maxtechlevel;
        public int maxtechlevel
        {
            get
            {
                if (!isInit_maxtechlevel) { isInit_maxtechlevel = true; _maxtechlevel = GetInt("maxtechlevel"); }
                return _maxtechlevel;
            }
        }

        /// <summary> 达成条件  </summary>
        private bool isInit_achievecondition;
        private List<int> _achievecondition;
        public List<int> achievecondition
        {
            get
            {
                if (!isInit_achievecondition) { isInit_achievecondition = true; _achievecondition = GetIntList("achievecondition"); }
                return _achievecondition;
            }
        }

        /// <summary> 职位奖励  </summary>
        private bool isInit_jobtilereward;
        private List<List<int>> _jobtilereward;
        public List<List<int>> jobtilereward
        {
            get
            {
                if (!isInit_jobtilereward) { isInit_jobtilereward = true; _jobtilereward = GetIntList2("jobtilereward"); }
                return _jobtilereward;
            }
        }

        /// <summary> 职位名称  </summary>
        private bool isInit_jobtilename;
        private int _jobtilename;
        public int jobtilename
        {
            get
            {
                if (!isInit_jobtilename) { isInit_jobtilename = true; _jobtilename = GetInt("jobtilename"); }
                return _jobtilename;
            }
        }

        /// <summary> 职位图标  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }

        /// <summary> 聊天用的背景  </summary>
        private bool isInit_chaticon;
        private string _chaticon;
        public string chaticon
        {
            get
            {
                if (!isInit_chaticon) { isInit_chaticon = true; _chaticon = GetString("chaticon"); }
                return _chaticon;
            }
        }

        /// <summary> 聊天用的颜色  </summary>
        private bool isInit_chatcolor1;
        private string _chatcolor1;
        public string chatcolor1
        {
            get
            {
                if (!isInit_chatcolor1) { isInit_chatcolor1 = true; _chatcolor1 = GetString("chatcolor1"); }
                return _chatcolor1;
            }
        }

        /// <summary> 聊天用的颜色  </summary>
        private bool isInit_chatcolor2;
        private string _chatcolor2;
        public string chatcolor2
        {
            get
            {
                if (!isInit_chatcolor2) { isInit_chatcolor2 = true; _chatcolor2 = GetString("chatcolor2"); }
                return _chatcolor2;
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
