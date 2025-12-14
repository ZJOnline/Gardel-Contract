using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using manager = ETHotfix.ResonanceManager;

namespace ETHotfix
{
    public class PetResonanceInfoData
    {
        /// <summary>
        /// 共鸣id
        /// </summary>
        public PetResonanceCfg Cfg;
        /// <summary>
        /// 索引
        /// </summary>
        public int Index;
        /// <summary>
        /// 该宠物数据
        /// </summary>
        public PetInfo PetInfo;
        /// <summary>
        /// 是否解锁
        /// </summary>
        public bool IsUnLock;
        public List<ResonanceNeedPet> NeedPets;
    }
    public partial class PetResonanceCenter : UIControllerBase, IPetCenterComp
    {
        [UIFieldInit("Content")]
        public ETHotfix.UIControlPool Content_UIControlPool;
        [UIFieldInit("Content")]
        public UnityEngine.UI.VerticalLayoutGroup Content_VerticalLayoutGroup;
        [UIFieldInit("Content")]
        public UnityEngine.UI.ContentSizeFitter Content_ContentSizeFitter;
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView;
        [UIFieldInit("NoItemTip")]
        public ETHotfix.NoItemTip NoItemTip;
        [UIFieldInit("window")]
        public UnityEngine.GameObject window;



        private PetViewManager petManager;
        List<PetResonanceInfoData> petResonanceInfoDatas = new List<PetResonanceInfoData>();
        protected override void OnAwake()
        {
            petManager = GameDocument.Instance.PetViewManager;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        private void SetInfo(PetInfo petInfo)
        {
            ScrollView.verticalNormalizedPosition = 1;
            petResonanceInfoDatas.Clear();
            Dictionary<PetResonanceCfg, List<ResonanceNeedPet>> dic = null;
            if (petInfo.IsMap)
            {
                dic = manager.Ins.GetMapResonancesOfPet(petInfo.Id);
            }
            else
            {
                dic = manager.Ins.GetAllResonancesOfPet(petInfo);
            }
            if (dic.Count == 0)
            {
                NoItemTip.gameObject.SetActive(true);
                window.gameObject.SetActive(false);
                return;
            }

            NoItemTip.gameObject.SetActive(false);
            window.gameObject.SetActive(true);
            foreach (var it in dic)
            {
                PetResonanceInfoData data = new PetResonanceInfoData();
                data.PetInfo = petInfo;
                data.Cfg = it.Key;
                data.NeedPets = it.Value;
                data.IsUnLock = true;
                foreach (var pet in it.Value)
                {
                    if (string.IsNullOrEmpty(pet.InsId))
                    {
                        data.IsUnLock = false;
                        break;
                    }
                }
                petResonanceInfoDatas.Add(data);
            }
            petResonanceInfoDatas = petResonanceInfoDatas.OrderByDescending((it) => it.Cfg.groupid).ToList();
            for (int i = 0; i < petResonanceInfoDatas.Count; i++)
            {
                petResonanceInfoDatas[i].Index = i + 1;
            }
            Content_UIControlPool.UpdateList<PetResonanceInfoData, PetResonanceItem>(petResonanceInfoDatas);
        }

        public void ShowAndSetData(PetCommonData petCommonData)
        {
            SetInfo(petCommonData.GetPetInfo());
            Show();
        }


        public void HideComp()
        {
            Hide();
        }
    }
}