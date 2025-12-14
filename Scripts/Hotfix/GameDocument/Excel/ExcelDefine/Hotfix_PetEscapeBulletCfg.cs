using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetEscapeBulletCfg : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> icon  </summary>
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

        /// <summary> 子弹类型  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 碰撞盒大小  </summary>
        private bool isInit_collidersize;
        private List<int> _collidersize;
        public List<int> collidersize
        {
            get
            {
                if (!isInit_collidersize) { isInit_collidersize = true; _collidersize = GetIntList("collidersize"); }
                return _collidersize;
            }
        }

        /// <summary> 图片大小  </summary>
        private bool isInit_iconsize;
        private List<int> _iconsize;
        public List<int> iconsize
        {
            get
            {
                if (!isInit_iconsize) { isInit_iconsize = true; _iconsize = GetIntList("iconsize"); }
                return _iconsize;
            }
        }

        /// <summary> 增加血量  </summary>
        private bool isInit_addblood;
        private int _addblood;
        public int addblood
        {
            get
            {
                if (!isInit_addblood) { isInit_addblood = true; _addblood = GetInt("addblood"); }
                return _addblood;
            }
        }

        /// <summary> 增加积分  </summary>
        private bool isInit_addscore;
        private int _addscore;
        public int addscore
        {
            get
            {
                if (!isInit_addscore) { isInit_addscore = true; _addscore = GetInt("addscore"); }
                return _addscore;
            }
        }

        /// <summary> 速度  </summary>
        private bool isInit_speed;
        private int _speed;
        public int speed
        {
            get
            {
                if (!isInit_speed) { isInit_speed = true; _speed = GetInt("speed"); }
                return _speed;
            }
        }

        /// <summary> 音效  </summary>
        private bool isInit_aduio;
        private int _aduio;
        public int aduio
        {
            get
            {
                if (!isInit_aduio) { isInit_aduio = true; _aduio = GetInt("aduio"); }
                return _aduio;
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
