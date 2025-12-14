//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using ETModel;
//using GameClass;
//using Excel;
//using ETHotfix.GameManager;
//using ETHotfix.Proto;
//using System.Linq;
//using FightLogic_Hotfix.Scripts.Skill;
//using System;

//namespace ETHotfix
//{
//    /// <summary>
//    /// 宠物进化(6-10星升星)
//    /// </summary>
//    [UIViewModel("AdvancedEvolutionView", EnumUIType.Window)]
//    public partial class AdvancedEvolutionView : UIViewModelBase
//    {

//        PetUpConsume savePetUpConsume;
//        private List<ConsumePetItem> consumePetItem;
//        private PetViewManager manager;
//        private StrLib strLib;
//        private int consumePetItemIndex;
//        private List<string>[] petinfoSave;
//        private Dictionary<int, bool> enoughPet = new Dictionary<int, bool>();
//        private string petId;
//        private int petStar;
//        PetInfo petInfo;
//        PetInfo cachePetInfo;
//        List<SelectPetItem.ISelectPetItem> petItems = new List<SelectPetItem.ISelectPetItem>();
//        List<SelectPetItem.ISelectPetItem> cacheSelectedPets = new List<SelectPetItem.ISelectPetItem>();
//        protected override void OnAwake()
//        {
//            manager = GameDocument.Instance.PetViewManager;
//            strLib = GameDocument.Instance.StrLib;
//            consumePetItem = new List<ConsumePetItem>();
//            petinfoSave = new List<string>[4] { new List<string>(), new List<string>(), new List<string>(), new List<string>() };
//            savePetUpConsume = new PetUpConsume();
//            consumePetItem.Add(consumePetItem1_ConsumePetItem);
//            consumePetItem.Add(consumePetItem2_ConsumePetItem);
//            consumePetItem.Add(consumePetItem3_ConsumePetItem);
//            consumePetItem.Add(consumePetItem4_ConsumePetItem);
//            Btn_Close.onClick.Add(() => Hide());
//            evolve_ButtonEx.onClick.Add(() =>
//            {

//                bool isEnough = true;
//                enoughPet.ToList().ForEach((KeyValuePair<int, bool> it) =>
//                {
//                    if (!it.Value)
//                        isEnough = false;
//                });
//                if (isEnough)
//                {
//                    List<string> tempList = new List<string>();
//                    for (int i = 0; i < petinfoSave.Length; i++)
//                    {
//                        tempList.AddRange(petinfoSave[i]);
//                    }
//                    foreach (var it in tempList)
//                    {
//                        var p = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(it);
//                        Debug.Log($"ID; {p.petProto.Id} id: {p.PetConfig.petid} star:{p.petProto.PetStar}");
//                    }
//                    manager.PetLvlUp(petId, 1, petStar, tempList);
//                    Hide();
//                }
//                else
//                {
//                    TipsView.ShowTipsView(strLib[566]);
//                }
//            });
//            consumePetItem1_ButtonEx.onClick.Add(OnConsumPet1);
//            consumePetItem2_ButtonEx.onClick.Add(OnConsumPet2);
//            consumePetItem3_ButtonEx.onClick.Add(OnConsumPet3);
//            consumePetItem4_ButtonEx.onClick.Add(OnConsumPet4);
//        }
//        private void OnConsumPet1()
//        {
//            ConsumPet(0);
//        }
//        private void OnConsumPet2()
//        {
//            ConsumPet(1);
//        }
//        private void OnConsumPet3()
//        {
//            ConsumPet(2);
//        }
//        private void OnConsumPet4()
//        {
//            ConsumPet(3);
//        }
//        public void ConsumPet(int consumIndex)
//        {
//            petItems.Clear();
//            cacheSelectedPets.Clear();
//            consumePetItemIndex = consumIndex;
//            int type = savePetUpConsume.upconsume[consumePetItemIndex][0];
//            int number1 = savePetUpConsume.upconsume[consumePetItemIndex][1];
//            int number2 = savePetUpConsume.upconsume[consumePetItemIndex][2];
//            int count = savePetUpConsume.upconsume[consumePetItemIndex][3];
//            int petType = savePetUpConsume.upconsume[consumePetItemIndex].Count > 4 ? savePetUpConsume.upconsume[consumePetItemIndex][4] : 0;
//            foreach (var it in manager.PetQualitySortList)
//            {
//                cachePetInfo = manager.FindPetInfoByIdx(it.insId);
//                if (cachePetInfo.petProto.Id == petId)
//                    continue;

//                if (type == PetConst.SPECIFIED_PET)//指定宠物
//                {
//                    if (it.GetPetInfo().petProto.PetLockStatus == 0 && (number1 == cachePetInfo.petProto.PetBookId) && (number2 <= cachePetInfo.petProto.PetStar))
//                        petItems.Add(new PetSelectItemContext { Petinfo = cachePetInfo, IsShowInTeam = true });
//                }
//                else if (type == PetConst.CONDITON_PET)//符合条件宠物
//                {
//                    if (it.GetPetInfo().petProto.PetLockStatus == 0 && (petType == 0 || petType == cachePetInfo.PetConfig.pettype) && (number1 <= cachePetInfo.PetConfig.petrarity) && (number2 <= cachePetInfo.petProto.PetStar))
//                    {
//                        petItems.Add(new PetSelectItemContext { Petinfo = cachePetInfo, IsShowInTeam = true });
//                    }
//                }
//            }

//            for (int key = 0; key < petinfoSave.Length; key++)
//            {
//                List<string> ids = petinfoSave[key];
//                foreach (string id in ids)
//                {
//                    for (int i = petItems.Count - 1; i >= 0; i--)
//                    {
//                        if (petItems[i].Petinfo.petProto.Id == id)
//                        {
//                            if (key == consumIndex)//该槽位已经有宠物被选择
//                            {
//                                cacheSelectedPets.Add(petItems[i]);
//                            }
//                            else//过滤掉已经被其他槽位选择的宠物
//                            {
//                                petItems.RemoveAt(i);
//                            }
//                            break;
//                        }
//                    }
//                }
//            }
//            GameDocument.Instance.UIManager.ShowUI<SelectPet>().LoadPet(petItems, count, consumIndex, cacheSelectedPets, OnLoadPet);
//        }
//        public void Init(PetInfo petInfo)
//        {
//            for (int key = 0; key < petinfoSave.Length; key++)
//            {
//                petinfoSave[key].Clear();
//            }
//            this.petInfo = petInfo;
//            List<PetUpConsume> petUpConsume = new List<PetUpConsume>();
//            List<PetUpProperties> petUpProperty = new List<PetUpProperties>();



//            petId = petInfo.petProto.Id;
//            petStar = petInfo.petProto.PetStar;

//            manager.PetUpConfig.TryGetValue(PetUpType.star, out petUpConsume);
//            manager.PetUpPropertirs.TryGetValue(PetUpType.star, out petUpProperty);

//            for (int i = 0; i < petUpConsume.Count; i++)
//            {
//                if (petUpConsume[i].uplvl == petInfo.petProto.PetStar && petUpConsume[i].petcfgid == petInfo.petProto.PetBookId)
//                {
//                    savePetUpConsume = petUpConsume[i];
//                    break;
//                }
//            }

//            lvlUpNumber.text = petUpProperty.FirstOrDefault(s => s.lvl == petStar + 1).maxlvl.ToString();
//            propertyUpNumber.text = (petUpProperty.FirstOrDefault(s => s.lvl == petStar + 1).upproperty / PropertyUtil.PROPERTY_PERSENT_RATE) + "%";


//            skill1Icon.transform.parent.gameObject.SetActive(false);
//            skill2Icon.transform.parent.gameObject.SetActive(false);

//            bool hasNewSkill = false;
//            for (int i = 0; i < petInfo.PetConfig.skill.Count; i++)
//            {
//                int lvlUp = GameDocument.Instance.PetViewManager.GetSkillLvl(petInfo.PetConfig.skill[i], petStar + 1);
//                int lvl = GameDocument.Instance.PetViewManager.GetSkillLvl(petInfo.PetConfig.skill[i], petStar);
//                if (lvlUp > lvl)
//                {
//                    skill1Icon.transform.parent.gameObject.SetActive(true);
//                    skill2Icon.transform.parent.gameObject.SetActive(true);
//                    skill1Icon.SetSprite(PetConfigUtil.GetSkillConfig(petInfo.PetConfig.skill[i]).icon);
//                    skill2Icon.SetSprite(PetConfigUtil.GetSkillConfig(petInfo.PetConfig.skill[i]).icon);
//                    skill1Lvl.text = CommonTools.GetLvlString(lvl);
//                    skill2Lvl.text = CommonTools.GetLvlString(lvlUp);
//                    hasNewSkill = true;
//                    break;//只显示一个技能
//                }
//            }
//            jianTou.gameObject.SetActive(hasNewSkill);
//            PetLevelStar1_PetLevelStarWithBalck.SetStar(petInfo.petProto.PetStar, petInfo.PetConfig.maxstar);
//            PetLevelStar2_PetLevelStarWithBalck.SetStar(petInfo.petProto.PetStar + 1, petInfo.PetConfig.maxstar);

//            for (int i = 0; i < consumePetItem.Count; i++)
//            {
//                consumePetItem[i].gameObject.SetActive(false);
//                if (savePetUpConsume.upconsume.Count <= i)
//                {
//                    enoughPet[i] = true;
//                    continue;
//                }
//                consumePetItem[i].gameObject.SetActive(true);
//                enoughPet[i] = false;
//                int type = savePetUpConsume.upconsume[i][0];
//                int petBookId = 0;
//                if (type == PetConst.SPECIFIED_PET)//id指定宠物
//                {
//                    petBookId = savePetUpConsume.upconsume[i][1];
//                }
//                else if (type == PetConst.CONDITON_PET)
//                {
//                    //符合条件宠物
//                }
//                if (petBookId != 0)
//                {
//                    consumePetItem[i].commPetItem.SetUpConsumePet(manager.PetFindById(petBookId), savePetUpConsume.upconsume[i][2]);
//                }
//                else
//                {
//                    consumePetItem[i].commPetItem.SetUnknownPet(savePetUpConsume.upconsume[i][1], savePetUpConsume.upconsume[i][2], savePetUpConsume.upconsume[i][4]);
//                }
//                consumePetItem[i].number.text = $"<color=#FF0404>{0}</color>/{ savePetUpConsume.upconsume[i][3]}";//数量
//            }
//            for (int i = 0; i < consums_ConsumeBar.Count; i++)
//            {
//                if (savePetUpConsume.extraconsume.Count > i)
//                {
//                    consums_ConsumeBar[i].Show();
//                    consums_ConsumeBar[i].SetCfgInfo(savePetUpConsume.extraconsume[i], true, true);
//                }
//                else
//                {
//                    consums_ConsumeBar[i].Hide();
//                }
//            }

//        }
//        public void OnLoadPet(int index, List<PetInfo> petInfo)
//        {
//            List<string> ids = petInfo.Select((it) => it.petProto.Id).ToList();
//            petinfoSave[index] = ids;
//            int count = savePetUpConsume.upconsume[consumePetItemIndex][3];

//            if (petInfo.Count >= count)
//            {
//                enoughPet[index] = true;
//                consumePetItem[consumePetItemIndex].number.text = $"<color=#04FF0C>{count}</color>/{count}";
//            }
//            else
//            {
//                enoughPet[index] = false;
//                consumePetItem[consumePetItemIndex].number.text = $"<color=#FF0404>{petInfo.Count}</color>/{count}";
//            }

//        }
//    }
//}