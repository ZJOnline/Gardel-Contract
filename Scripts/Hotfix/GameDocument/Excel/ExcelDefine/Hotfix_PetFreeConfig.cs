using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetFreeConfig : HotfixConfigBase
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

        /// <summary> 放生类型  </summary>
        private bool isInit_freetype;
        private int _freetype;
        public int freetype
        {
            get
            {
                if (!isInit_freetype) { isInit_freetype = true; _freetype = GetInt("freetype"); }
                return _freetype;
            }
        }

        /// <summary> 宠物等级  </summary>
        private bool isInit_lvl;
        private int _lvl;
        public int lvl
        {
            get
            {
                if (!isInit_lvl) { isInit_lvl = true; _lvl = GetInt("lvl"); }
                return _lvl;
            }
        }

        /// <summary> 解除契约奖励  </summary>
        private bool isInit_rewardbylvl;
        private List<List<int>> _rewardbylvl;
        public List<List<int>> rewardbylvl
        {
            get
            {
                if (!isInit_rewardbylvl) { isInit_rewardbylvl = true; _rewardbylvl = GetIntList2("rewardbylvl"); }
                return _rewardbylvl;
            }
        }

        /// <summary> 重订契约奖励  </summary>
        private bool isInit_reorderbylvl;
        private List<List<int>> _reorderbylvl;
        public List<List<int>> reorderbylvl
        {
            get
            {
                if (!isInit_reorderbylvl) { isInit_reorderbylvl = true; _reorderbylvl = GetIntList2("reorderbylvl"); }
                return _reorderbylvl;
            }
        }

        /// <summary> 核心魔灵解除契约奖励  </summary>
        private bool isInit_petcorereward;
        private List<List<int>> _petcorereward;
        public List<List<int>> petcorereward
        {
            get
            {
                if (!isInit_petcorereward) { isInit_petcorereward = true; _petcorereward = GetIntList2("petcorereward"); }
                return _petcorereward;
            }
        }

        /// <summary> 核心魔灵重订契约奖励  </summary>
        private bool isInit_petcorereorder;
        private List<List<int>> _petcorereorder;
        public List<List<int>> petcorereorder
        {
            get
            {
                if (!isInit_petcorereorder) { isInit_petcorereorder = true; _petcorereorder = GetIntList2("petcorereorder"); }
                return _petcorereorder;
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
