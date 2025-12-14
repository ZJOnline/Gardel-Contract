using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using Excel;
using System;

namespace ETHotfix
{
    public class PetGemAdvancedNewViewSelectNode : UIControllerBase
    {
        [UIFieldInit("petGemItem")]
        public ETHotfix.PetGemItem petGemItem;
        [UIFieldInit("NeedpetGemItem")]
        public ETHotfix.PetGemItem NeedpetGemItem;
        [UIFieldInit("Btn_Ok")]
        public UnityEngine.UI.Image Btn_Ok_Image;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("consumeBar")]
        public SimpleRaycast consumeBar_SimpleRaycast;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.LayoutElement consumeBar_LayoutElement;
        [UIFieldInit("Name1")]
        public UnityEngine.UI.Text Name1;
        [UIFieldInit("Name2")]
        public UnityEngine.UI.Text Name2;
        [UIFieldInit("NeedAddNode")]
        public UnityEngine.UI.Image NeedAddNode_Image;
        [UIFieldInit("NeedAddNode")]
        public ButtonEx NeedAddNode_ButtonEx;
        [UIFieldInit("base")]
        public UnityEngine.UI.VerticalLayoutGroup base_VerticalLayoutGroup;
        [UIFieldInit("base")]
        public ETHotfix.UIControlPool base_UIControlPool;
        [UIFieldInit("PropertyParent")]
        public UnityEngine.UI.VerticalLayoutGroup PropertyParent_VerticalLayoutGroup;
        [UIFieldInit("PropertyParent")]
        public UnityEngine.UI.LayoutElement PropertyParent_LayoutElement;
        [UIFieldInit("PropertyParent")]
        public ETHotfix.UIControlPool PropertyParent_UIControlPool;
        [UIFieldInit("Newpropetyy")]
        public UnityEngine.UI.VerticalLayoutGroup Newpropetyy_VerticalLayoutGroup;
        [UIFieldInit("Newpropetyy")]
        public ETHotfix.UIControlPool Newpropetyy_UIControlPool;
        [UIFieldInit("Info")]
        public UnityEngine.GameObject Info;
        [UIFieldInit("NoItemTip")]
        public ETHotfix.NoItemTip NoItemTip;
        [UIFieldInit("NewPetGemItem")]
        public ETHotfix.PetGemItem NewPetGemItem;
        [UIFieldInit("Tip")]
        public GameClass.UI.LocalizationText Tip;
        [UIFieldInit("BtnGrid")]
        public GameObject BtnGrid;
        [UIFieldInit("ConsumeNode")]
        public UIControlPool ConsumePool;
        [UIFieldInit("SelectNode")]
        public RectTransform SelectNode;



        private List<string> selectId = new List<string>();
        List<PetGemAdvancedData> need = new List<PetGemAdvancedData>();
        public PetGemAdvancedData SelectpetGem;
        public PetGemAdvancedData needmaterial;
        private PetGemAdvancedNewView petGemAdvanced;
        protected override void OnAwake()
        {

            NeedAddNode_ButtonEx.onClick.Add(() =>
            {
                if (need.Count <= 1)
                {
                    GameDocument.Instance.UIManager.ShowUI<InsufficientView>().SetPetGemInfo(
                        needPetGemInfo);
                }
                else
                {
                    foreach (var item in need)
                    {
                        if (SelectpetGem != null)
                        {
                            if (!item.petgeminfo.Id.Equals(SelectpetGem.petgeminfo.Id))
                            {
                                item.Action?.Invoke();
                            }
                        }
                        else
                        {
                            break;
                        }
                    }
                }

            });

            petGemItem.clickAction = (it) =>
            {
                petGemAdvanced.CancelSelect(it.Id, false);
            };
            NeedpetGemItem.clickAction = (it) =>
            {
                petGemAdvanced.CancelSelect(it.Id, true);

            };

        }


        public void SetData(PetGemAdvancedData petGemInfo, PetGemAdvancedNewView view)
        {
            petGemAdvanced = view;
            selectId.Clear();
            SelectpetGem = petGemInfo;
            Info.SetActive(petGemInfo != null);
            //consumeBar_ConsumeBar.gameObject.SetActive(petGemInfo != null);
            ConsumePool.gameObject.SetActive(petGemInfo != null);
            NeedpetGemItem.gameObject.SetActive(false);
            Tip.gameObject.SetActive(false);
            BtnGrid.SetActive(false);
            NoItemTip.gameObject.SetActive(petGemInfo == null);

            if (petGemInfo != null)
            {
                //进阶材料是否需要同级宝石，若不需要则隐藏NeedpetGemItem
                bool needGemConsume = petGemInfo.petgeminfo.AdvancesConfig.advancegemconsume != null && petGemInfo.petgeminfo.AdvancesConfig.advancegemconsume.Count > 0;
                NeedpetGemItem.gameObject.SetActive(petGemInfo.petgeminfo.Star < PetGemManager.MaxStar && petGemInfo.petgeminfo.Rarity < PetGemManager.MaxRarity && needGemConsume);
                // MaxNode.gameObject.SetActive(petGemInfo.petgeminfo.Star >= PetGemManager.MaxStar && petGemInfo.petgeminfo.Rarity >= PetGemManager.MaxRarity);
                var needLv = petGemInfo.petgeminfo.petGemConfig.advanceneedplayerlv;
                Tip.gameObject.SetActive(GameDocument.Instance.PlayerManager.PlayerLv < needLv);
  
                if (GameDocument.Instance.PlayerManager.PlayerLv< needLv)
                {
                    Tip.text = string.Format(GameDocument.Instance.StrLib[1379], needLv);
                }
                BtnGrid.SetActive(GameDocument.Instance.PlayerManager.PlayerLv>= petGemInfo.petgeminfo.petGemConfig.advanceneedplayerlv);
            }
            if (needmaterial != null)
            {
                needmaterial.ismaterial = false;
            }
            if (petGemInfo != null)
            {
                needmaterial = null;
                petGemItem.gameObject.SetActive(true);
                petGemItem.SetData(SelectpetGem.petgeminfo);
                var next = GameDocument.Instance.PetGemManager.FindPetGemConfigByRarityStarNext(SelectpetGem.petgeminfo.Rarity, SelectpetGem.petgeminfo.Star, SelectpetGem.petgeminfo.GemType, SelectpetGem.petgeminfo.Level);
                if (next != null)
                {
                    var nextPetGemInfo = new PetGemInfo(new Gem() { Id= SelectpetGem.petgeminfo.gem.Id,GemConfigId = next.id });
                    NewPetGemItem.SetData(nextPetGemInfo);
                }
                selectId.Add(petGemInfo.petgeminfo.Id);
                need.Clear();
                if (petGemInfo != null && petGemInfo.petgeminfo.Star < PetGemManager.MaxStar ||
                petGemInfo != null && petGemInfo.petgeminfo.Rarity < PetGemManager.MaxRarity)
                {
                    //获取自己是否有做为进阶材料的宝石
                    foreach (var item in SelectpetGem.petgeminfo.AdvancesConfig.advancegemconsume)
                    {
                        if (item.Count == 2)
                        {
                            var needList = view.GetRarityStar(item[0], item[1]);
                            if (needList.Count > 0)
                            {
                                need.AddRange(needList);
                            }
                        }
                    }
                    bool flag = false;

                    var finds = need.FirstOrDefault(s => s.petgeminfo.Id != SelectpetGem.petgeminfo.Id && string.IsNullOrEmpty(s.petgeminfo.GemPet));

                    if (finds != null)
                    {
                        selectId.Add(finds.petgeminfo.Id);
                        flag = true;
                        NeedpetGemItem.SetData(finds.petgeminfo);
                        NeedAddNode_ButtonEx.gameObject.SetActive(false);
                        finds.ismaterial = true;
                        needmaterial = finds;
                    }

                    foreach (var item in need)
                    {
                        selectId.Add(item.petgeminfo.Id);
                    }

                    //自己没有做为进阶材料的宝石
                    if (flag == false)
                    {
                        NeedAddNode_ButtonEx.gameObject.SetActive(true);
                        NeedMaterial();
                    }


                    //consumeBar_ConsumeBar.gameObject.SetActive(petGemInfo.petgeminfo.Star < PetGemManager.MaxStar || petGemInfo.petgeminfo.Rarity < PetGemManager.MaxRarity);
                    ConsumePool.gameObject.SetActive(petGemInfo.petgeminfo.Star < PetGemManager.MaxStar || petGemInfo.petgeminfo.Rarity < PetGemManager.MaxRarity);
                    if (petGemInfo.petgeminfo.AdvancesConfig.advancesourceconsume.Count > 0)
                    {
                        //consumeBar_ConsumeBar.SetCfgInfo(petGemInfo.petgeminfo.AdvancesConfig.advancesourceconsume[0], true, true);
                        ConsumePool.UpdateList<List<int>, CommItemWithAmount>(petGemInfo.petgeminfo.AdvancesConfig.advancesourceconsume);
                    }

                }
                else
                {
                    petGemItem.gameObject.SetActive(false);
                    //consumeBar_ConsumeBar.gameObject.SetActive(petGemInfo.petgeminfo.Star < PetGemManager.MaxStar || petGemInfo.petgeminfo.Rarity < PetGemManager.MaxRarity);
                    ConsumePool.gameObject.SetActive(petGemInfo.petgeminfo.Star < PetGemManager.MaxStar || petGemInfo.petgeminfo.Rarity < PetGemManager.MaxRarity);
                }
            }
            foreach (var item in view.allPetGemItems)
            {
                if (item != null)
                {
                    if (selectId.Count > 0 && !selectId.Contains(item.petgeminfo.Id))
                    {
                        item.isLock = true;
                    }
                    else
                    {
                        item.isLock = false;
                    }
                }
            }

            if (petGemInfo != null && petGemInfo.petgeminfo != null)
            {
                Name1.text = $"{petGemInfo.petgeminfo.Star}{GameDocument.Instance.StrLib[876]}{petGemInfo.petgeminfo.Name}".SetNameByQuality(petGemInfo.petgeminfo.petGemConfig.rarity_hight);
                //基础属性
                var allbaseproperties = petGemInfo.petgeminfo.petGemConfig.baseproperties.GetPetPropertyData();
                List<PetPropertyData> nextPropaetryData = new List<PetPropertyData>();
                List<PetPropertyData> nextAdvanceproperties = new List<PetPropertyData>();
                var next = GameDocument.Instance.PetGemManager.FindPetGemConfigByRarityStarNext(petGemInfo.petgeminfo.Rarity, petGemInfo.petgeminfo.Star, petGemInfo.petgeminfo.GemType, petGemInfo.petgeminfo.Level);
                if (next != null)
                {
                    var nextPetGemInfo = new PetGemInfo(new Gem() { GemConfigId = next.id });
                    Name2.text = $"{nextPetGemInfo.Star}{GameDocument.Instance.StrLib[876]}{nextPetGemInfo.Name}".SetNameByQuality(next.rarity_hight);
                    nextPropaetryData = next.baseproperties.GetPetPropertyData();
                    nextAdvanceproperties = nextPetGemInfo.AdvancesConfig.advanceproperties.GetPetPropertyData();
                    var a = GameDocument.Instance.PetGemManager.GetRarityGemType(next);
                    Newpropetyy_UIControlPool.UpdateList<PetGemConfig, PetGemLockProperty>(a);
                }

                List<PetGemAttributesData> all = new List<PetGemAttributesData>();
                foreach (var item in allbaseproperties)
                {
                    var temp = nextPropaetryData.FirstOrDefault(s => s.PropertyType == item.PropertyType);
                    if (temp != null && temp.Number > 0)//新属性大于0的才显示
                    {
                        all.Add(new PetGemAttributesData() { OldpetProperty = item, NewpetProperty = temp });
                    }
                }

                base_UIControlPool.UpdateList<PetGemAttributesData, PetGemPropertyNameOldValue>(all);

                //进阶属性
                var advanceproperties = petGemInfo.petgeminfo.AdvancesConfig.advanceproperties.GetPetPropertyData();
                List<PetGemAttributesData> aaa = new List<PetGemAttributesData>();


                for (int i = 0; i < advanceproperties.Count; i++)
                {
                    if (i< nextAdvanceproperties.Count)
                    {
                        aaa.Add(new PetGemAttributesData() { OldpetProperty = advanceproperties[i], NewpetProperty = nextAdvanceproperties[i] });
                    }
                }

                //foreach (var item in nextAdvanceproperties)
                //{
                //    var temp = advanceproperties.FirstOrDefault(s => s.PropertyType == item.PropertyType);
                //    if (temp != null)
                //    {
                //        aaa.Add(new PetGemAttributesData() { OldpetProperty = temp, NewpetProperty = item });
                //    }
                //    else
                //    {
                //        aaa.Add(new PetGemAttributesData() { OldpetProperty = null, NewpetProperty = item });
                //    }
                //}
                PropertyParent_UIControlPool.UpdateList<PetGemAttributesData, PetGemPropertyNameOldValue>(aaa);
            }

        }




        public void SetMaterial(PetGemAdvancedData petGemInfo)
        {
            if (petGemInfo == null)
            {
                NeedAddNode_ButtonEx.gameObject.SetActive(true);
                needmaterial = null;
                NeedMaterial();
            }
            else
            {
                if (needmaterial != null)
                {
                    needmaterial.ismaterial = false;
                }
                needmaterial = null;
                if (SelectpetGem != null && SelectpetGem.petgeminfo != null)
                {
                    foreach (var item in SelectpetGem.petgeminfo.AdvancesConfig.advancegemconsume)
                    {
                        if (item.Count == 2)
                        {
                            if (item[0] == petGemInfo.petgeminfo.Rarity && item[1] == petGemInfo.petgeminfo.Star)
                            {
                                NeedpetGemItem.SetData(petGemInfo.petgeminfo);
                                NeedAddNode_ButtonEx.gameObject.SetActive(false);
                                petGemInfo.ismaterial = true;
                                needmaterial = petGemInfo;
                            }
                        }
                    }
                }
            }
        }

        private PetGemInfo needPetGemInfo;
        private void NeedMaterial()
        {
            if (SelectpetGem != null && SelectpetGem.petgeminfo != null)
            {
                foreach (var item in SelectpetGem.petgeminfo.AdvancesConfig.advancegemconsume)
                {
                    if (item.Count == 2)
                    {
                        var needResConfig = GameDocument.Instance.PetGemManager.FindPetGemConfigByRarityStar(item[0], item[1]);
                        if (needResConfig != null)
                        {
                            needPetGemInfo = new PetGemInfo(new Gem() { GemConfigId = needResConfig.id });
                            NeedpetGemItem.SetData(needPetGemInfo, true);
                            break;
                        }
                    }
                }
            }
        }
    }
}
