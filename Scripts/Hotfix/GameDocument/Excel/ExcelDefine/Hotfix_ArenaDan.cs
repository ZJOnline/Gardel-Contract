using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ArenaDan : HotfixConfigBase
    {
        /// <summary> 段位 * </summary>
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

        /// <summary> 段位名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 竞技场名字  </summary>
        private bool isInit_arenaname;
        private int _arenaname;
        public int arenaname
        {
            get
            {
                if (!isInit_arenaname) { isInit_arenaname = true; _arenaname = GetInt("arenaname"); }
                return _arenaname;
            }
        }

        /// <summary> 竞技场名字图片  </summary>
        private bool isInit_nameimg;
        private string _nameimg;
        public string nameimg
        {
            get
            {
                if (!isInit_nameimg) { isInit_nameimg = true; _nameimg = GetString("nameimg"); }
                return _nameimg;
            }
        }

        /// <summary> 竞技场名字地图  </summary>
        private bool isInit_namebgimg;
        private string _namebgimg;
        public string namebgimg
        {
            get
            {
                if (!isInit_namebgimg) { isInit_namebgimg = true; _namebgimg = GetString("namebgimg"); }
                return _namebgimg;
            }
        }

        /// <summary> 晋级到下一段位需要分数  </summary>
        private bool isInit_upgradescore;
        private int _upgradescore;
        public int upgradescore
        {
            get
            {
                if (!isInit_upgradescore) { isInit_upgradescore = true; _upgradescore = GetInt("upgradescore"); }
                return _upgradescore;
            }
        }

        /// <summary> 晋级到下一段位需要排名  </summary>
        private bool isInit_upgraderanking;
        private int _upgraderanking;
        public int upgraderanking
        {
            get
            {
                if (!isInit_upgraderanking) { isInit_upgraderanking = true; _upgraderanking = GetInt("upgraderanking"); }
                return _upgraderanking;
            }
        }

        /// <summary> 晋级需要击杀直升次数  </summary>
        private bool isInit_upgradedirectcount;
        private int _upgradedirectcount;
        public int upgradedirectcount
        {
            get
            {
                if (!isInit_upgradedirectcount) { isInit_upgradedirectcount = true; _upgradedirectcount = GetInt("upgradedirectcount"); }
                return _upgradedirectcount;
            }
        }

        /// <summary> 是否需要段位结算  </summary>
        private bool isInit_needsettledan;
        private bool _needsettledan;
        public bool needsettledan
        {
            get
            {
                if (!isInit_needsettledan) { isInit_needsettledan = true; _needsettledan = GetBool("needsettledan"); }
                return _needsettledan;
            }
        }

        /// <summary> 段位达到奖励  </summary>
        private bool isInit_danreachreward;
        private List<List<int>> _danreachreward;
        public List<List<int>> danreachreward
        {
            get
            {
                if (!isInit_danreachreward) { isInit_danreachreward = true; _danreachreward = GetIntList2("danreachreward"); }
                return _danreachreward;
            }
        }

        /// <summary> 称号id  </summary>
        private bool isInit_titleid;
        private int _titleid;
        public int titleid
        {
            get
            {
                if (!isInit_titleid) { isInit_titleid = true; _titleid = GetInt("titleid"); }
                return _titleid;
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
