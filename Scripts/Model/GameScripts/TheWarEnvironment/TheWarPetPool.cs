using ETModel;
using ETModel.Proto;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETModel
{
    public class TheWarPetPool
    {
        /// <summary> 玩家宠物库 </summary>
        public List<TheWarPetInfo> m_petInfoList;
        public TheWarEnvironment m_env;
        /// <summary> 禁止上阵宠物信息 </summary>
        public Dictionary<long, DateTime> m_banishedPetIdx = new Dictionary<long, DateTime>();

        /// <summary> 禁止上阵宠物CD(分钟) </summary>
        public int BanishTime => m_env.ConstConfig.rechargepettime;

        /// <summary> 获得指定宠物的禁止上阵CD </summary>
        /// <param name="petIdx"></param>
        /// <returns></returns>
        public float GetPetAddCoolDown(long petIdx)
        {
            if (m_banishedPetIdx.TryGetValue(petIdx, out DateTime banTime))
            {
                var remainTs = banTime - m_env.ServerTime;
                return Mathf.Max(0, (float)remainTs.TotalSeconds);
            }
            else
            {
                return 0f;
            }
        }

        public void UpdateProp(RepeatedField<WarPetPropInfo> petPropList)
        {
            foreach (var petProp in petPropList)
            {
                GetPetInfoByPetIdx(petProp.PetIdx)?.UpdateProp(petProp.NewPropDict);
            }
        }

        /// <summary> 获取玩家远征宠物池 </summary>
        public List<TheWarPetInfo> GetPetPoolInfo()
        {
            return m_petInfoList;
        }

        public void UpdatePetHasSlotRedPoint()
        {
            TheWarEnvironment.UpdateRedNotice_PetLib_HasEmptySLot();
        }

        /// <summary> 设置宠物禁止上阵CD </summary>
        /// <param name="petIdx"></param>
        public void SetPetAddCoolDown(long petIdx)
        {
            m_banishedPetIdx[petIdx] = m_env.ServerTime.AddMinutes(BanishTime);
        }

        public TheWarPetPool(TheWarEnvironment env)
        {
            m_env = env;
        }

        /// <summary>
        /// 获得指定宠物在宠物库中的位置
        /// </summary>
        /// <param name="dataContext"></param>
        /// <returns></returns>
        public int GetPetIndex(TheWarPetInfo dataContext)
        {
            return m_petInfoList.IndexOf(dataContext);
        }

        /// <summary> 更新宠物信息 </summary>
        /// <param name="petList"></param>
        public void UpdatePetData(IList<WarPetData> petList)
        {
            if (m_petInfoList == null) return;

            foreach (var data in petList)
            {
                m_petInfoList[data.IndexOfList].FillPetData(data);
            }

            UpdatePetHasSlotRedPoint();
        }

        /// <summary> 根据宠物idx获得指定宠物 </summary>
        /// <param name="petIdx"></param>
        /// <returns></returns>
        public TheWarPetInfo GetPetInfoByPetIdx(string petIdx)
        {
            if (m_petInfoList == null) return null;

            foreach (var pet in m_petInfoList)
            {
                if (!pet.HasPetData) continue;
                if (pet.InsId == petIdx) return pet;
            }

            return default;
        }

        public struct PoolEditInfo
        {
            public string addpetIdx;
            public int index;
        }


    }
}
