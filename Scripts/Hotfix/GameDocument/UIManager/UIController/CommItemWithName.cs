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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public partial class CommItemWithName : UIControllerBase, ICommItemWithDecorator
    {
        [UIFieldInit("CommItem")]
        public CommItemWithDecorator commItem;
        [UIFieldInit("Name")]
        Text Name;
        [UISerializable]
        private int nameWidth = 80;
        private bool isInitScale = false;
        private RectTransform rectTransform;

        public bool HasOrnament { get; set; }
        public RewardView data;
        public void SetRes(Reward reward, bool showColor = true)
        {
            var view = new RewardView(reward);
            SetRewardView(view, showColor);
        }
        public void SetRewardView(RewardView view, bool showColor = true)
        {
            data = view;
            commItem.SetRewardView(view);

            if (view.Type == RewardTypeEnum.RtePetFragment)
            {
                var config = GameDocument.Instance.PetViewManager.PetDebrisFindById(view.Id);
                if (config != null)
                {
                    if (showColor == true)
                    {
                        Name.SetStripLength(GameDocument.Instance.StrLib[config.name].SetPetNameByQuality(view.Quality), nameWidth);
                    }
                    else
                    {
                        Name.SetStripLength(GameDocument.Instance.StrLib[config.name], nameWidth);
                    }
                }
            }
            else if (view.Type == RewardTypeEnum.RtePet)
            {
                var petConfig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(view.Id);
                if (petConfig != null)
                {
                    if (Name != null)
                    {
                        int rarity = petConfig.startrarity;
                        int evolveLv = 0;
                        if (view.ExtraParameter is IPetDisplay petInfo)
                        {
                            rarity = petInfo.Rarity;
                            evolveLv = petInfo.EvolveLv;
                        }
                        var petName = GameDocument.Instance.StrLib[petConfig.petname];
                        if (showColor)
                        {
                            Name.SetStripLength(petName.AddEvolveLvString(evolveLv).SetPetNameByQuality(rarity), nameWidth);
                        }
                        else
                        {
                            Name.SetStripLength(petName.AddEvolveLvString(evolveLv), nameWidth);
                        }
                    }
                }
            }
            else if (view.Type == RewardTypeEnum.RteRune)
            {
                if (showColor == true)
                {
                    Name.SetStripLength(view.Name.SetPetNameByQuality(view.Quality), nameWidth);
                }
                else
                {
                    Name.SetStripLength(view.Name, nameWidth);
                }
            }
            else
            {
                if (showColor == true)
                {
                    Name.SetStripLength(view.Name.SetNameByQuality(view.Quality), nameWidth);
                }
                else
                {
                    Name.SetStripLength(view.Name, nameWidth);
                }
            }

        }

        public void SetData(RewardView data)
        {
            SetRewardView(data, true);
        }

        public void SetRewardView(RewardView view)
        {
            SetRewardView(view, true);
        }

        public void PoolSetData(Reward data)
        {
            SetRes(data, true);
        }

        public void PoolSetData(RewardView data)
        {
            SetRewardView(data, true);
        }

        public void SetDecorator(bool hasDecorator)
        {
            commItem.SetDecorator(hasDecorator);
        }

        public void SetUIGray()
        {
            commItem.CommItem_CommItem.SetUIGray();
        }
        public void Recovery()
        {
            commItem.CommItem_CommItem.Recovery();
        }
    }
}