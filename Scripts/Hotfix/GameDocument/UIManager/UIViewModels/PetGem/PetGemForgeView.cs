using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("PetGemForgeView", EnumUIType.Window)]
    public partial class PetGemForgeView : UIViewModelBase
    {
        private PetGemInfo petGemInfo;
        private PetGemManager manager;

        public void SetData(PetGemInfo petGem)
        {
            this.petGemInfo = petGem;
            //设置新旧宝石
            PetGemConfig nextConfig = this.manager.FindPetGemConfigByRarityStarNext(petGem.Rarity, petGem.Star, petGem.GemType, petGem.Level);
            if (nextConfig == null)
                return;
            PetGemInfo nextPetGemInfo = new PetGemInfo(new Gem() { Id = petGem.gem.Id, GemConfigId = nextConfig.id });
            this.NewPetGemItem.SetData(nextPetGemInfo);
            this.OldPetGemItem.SetData(petGem);

            //设置消耗材料
            var forgeConsumes = petGem.AdvancesConfig.advancesourceconsume;
            for (int i = 0,count = forgeConsumes.Count; i < count; ++i)
            {
                var curComsumes = forgeConsumes[i];
                this.CommItemWithAmount[i].SetData(curComsumes);
            }

            //设置新旧属性
            List<PetPropertyData> oldBaseProperties = petGem.petGemConfig.baseproperties.GetPetPropertyData();//升级前基础属性
            List<PetPropertyData> newBaseProperties = nextConfig.baseproperties.GetPetPropertyData();//升级后基础属性
            List<PetGemAttributesData> baseProDatas = new List<PetGemAttributesData>();
            for (int i = 0, count = oldBaseProperties.Count; i < count; ++i)
            {
                PetPropertyData cur = oldBaseProperties[i];
                var temp = newBaseProperties.FirstOrDefault(data => data.PropertyType == cur.PropertyType);
                if (temp != null && temp.Number > 0)//新属性大于0才显示
                {
                    baseProDatas.Add(new PetGemAttributesData() { OldpetProperty = cur, NewpetProperty = temp });
                }
            }
            this.base_UIControlPool.UpdateList<PetGemAttributesData, PetGemPropertyNameOldValue>(baseProDatas);

            List<PetPropertyData> oldAdvanceProperties = petGem.AdvancesConfig.advanceproperties.GetPetPropertyData();//升级前附加属性
            List<PetPropertyData> newAdvanceProperties = nextPetGemInfo.AdvancesConfig.advanceproperties.GetPetPropertyData();//升级后附加属性
            List<PetGemAttributesData> advancedProDatas = new List<PetGemAttributesData>();
            for (int i = 0; i < oldAdvanceProperties.Count; ++i)
            {
                if (i < newAdvanceProperties.Count)
                {
                    advancedProDatas.Add(new PetGemAttributesData() { OldpetProperty = oldAdvanceProperties[i], NewpetProperty = newAdvanceProperties[i] });
                }
            }
            this.PropertyParent_UIControlPool.UpdateList<PetGemAttributesData, PetGemPropertyNameOldValue>(advancedProDatas);

            List<PetGemConfig> newGetProperties = this.manager.GetRarityGemType(nextConfig);//能新解锁的属性
            this.Newpropetyy_UIControlPool.UpdateList<PetGemConfig, PetGemLockProperty>(newGetProperties);

            this.NewGemName.text = petGem.Name;
        }

        protected override void OnAwake()
        {
            this.manager = GameDocument.Instance.PetGemManager;

            this.Button_ButtonEx.onClick.Add(() =>
            {
                if (this.petGemInfo != null)
                {
                    int needLv = this.petGemInfo.petGemConfig.advanceneedplayerlv;
                    if (GameDocument.Instance.PlayerManager.PlayerLv >= needLv)
                    {
                        this.manager.PetGemStarUp(this.petGemInfo.Id, new List<string>());
                    }
                    else
                    {
                        TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[1379], needLv));
                    }
                }
            });
        }
    }
}
