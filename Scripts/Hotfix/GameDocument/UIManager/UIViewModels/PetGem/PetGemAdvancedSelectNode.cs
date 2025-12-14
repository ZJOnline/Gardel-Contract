using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using System;
using System.Linq;

namespace ETHotfix
{

    public class PetGemAdvancedSelectNode : UIControllerBase
    {
        [UIFieldInit("petGemItem")]
        public ETHotfix.PetGemItem petGemItem;
        [UIFieldInit("NeedpetGemItem")]
        public ETHotfix.PetGemItem NeedpetGemItem;
        [UIFieldInit("NeedAddNode")]
        public UnityEngine.UI.Image NeedAddNode_Image;
        [UIFieldInit("NeedAddNode")]
        public ButtonEx NeedAddNode_ButtonEx;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("consumeBar")]
        public SimpleRaycast consumeBar_SimpleRaycast;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.LayoutElement consumeBar_LayoutElement;
        [UIFieldInit("MaxNode")]
        public UnityEngine.GameObject MaxNode;

        public PetGemAdvancedData SelectpetGem;
        public PetGemAdvancedData needmaterial;

        private List<string> selectId = new List<string>();
        List<PetGemAdvancedData> need = new List<PetGemAdvancedData>();
        protected override void OnAwake()
        {
          
            NeedAddNode_ButtonEx.onClick.Add(() =>
            {
                if (need.Count <=1)
                {
                    GameDocument.Instance.UIManager.ShowUI<InsufficientView>().SetPetGemInfo(NeedpetGemItem.itemData);
                }
                else
                {
                    foreach (var item in need)
                    {
                        if (SelectpetGem!=null)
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


        private PetGemAdvancedView petGemAdvanced;
        public void SetData(PetGemAdvancedData petGemInfo, PetGemAdvancedView view)
        {
            petGemAdvanced = view;
            selectId.Clear();
            SelectpetGem = petGemInfo;
            gameObject.SetActive(petGemInfo != null);
            consumeBar_ConsumeBar.gameObject.SetActive(petGemInfo != null);
            NeedpetGemItem.gameObject.SetActive(false);
            MaxNode.gameObject.SetActive(false);
            if (petGemInfo != null)
            {
                NeedpetGemItem.gameObject.SetActive(!(petGemInfo.petgeminfo.Star >= PetGemManager.MaxStar && petGemInfo.petgeminfo.Rarity >= PetGemManager.MaxRarity));
                MaxNode.gameObject.SetActive(petGemInfo.petgeminfo.Star >= PetGemManager.MaxStar && petGemInfo.petgeminfo.Rarity >= PetGemManager.MaxRarity);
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


                    consumeBar_ConsumeBar.gameObject.SetActive(petGemInfo.petgeminfo.Star < PetGemManager.MaxStar || petGemInfo.petgeminfo.Rarity < PetGemManager.MaxRarity);
                    if (petGemInfo.petgeminfo.AdvancesConfig.advancesourceconsume.Count > 0)
                    {
                        consumeBar_ConsumeBar.SetCfgInfo(petGemInfo.petgeminfo.AdvancesConfig.advancesourceconsume[0], true, true);
                    }

                }
                else
                {
                    petGemItem.gameObject.SetActive(false);
                    consumeBar_ConsumeBar.gameObject.SetActive(petGemInfo.petgeminfo.Star < PetGemManager.MaxStar || petGemInfo.petgeminfo.Rarity < PetGemManager.MaxRarity);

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
                            NeedpetGemItem.SetData(new PetGemInfo(new Gem() { GemConfigId = needResConfig.id }));
                            break;
                        }
                    }
                }
            }
        }
    }
}
