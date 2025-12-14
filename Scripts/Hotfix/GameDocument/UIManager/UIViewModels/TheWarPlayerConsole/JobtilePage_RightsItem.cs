using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using Excel;
using GPCommon;

namespace ETHotfix
{
    public class JobtilePage_RightsItem : UIControllerBase
    {
        [UIFieldInit("arrow")]
        public GameObject arrow;
        [UIFieldInit("nextValue")]
        public Text nextValueTxt;
        [UIFieldInit("sourceValue")]
        public Text sourceValueTxt;

        [UISerializable]
        public RightTypeEnum RightType;

        public void UpdateValue(TheWarJobTileManul jobTileManul, TheWarJobTileConfig currentConf, TheWarJobTileConfig nextConf)
        {
            int currentValue = 0;
            int nextValue = 0;

            switch (RightType)
            {
                case RightTypeEnum.MaxPetTake:
                    currentValue = currentConf.maxpetcount;
                    nextValue = nextConf.maxpetcount;
                    break;
                case RightTypeEnum.MaxCellOcc:
                    currentValue = currentConf.maxoccupygirdcount;
                    nextValue = nextConf.maxoccupygirdcount;
                    break;
                case RightTypeEnum.MaxTechLevel:
                    currentValue = currentConf.maxtechlevel;
                    nextValue = nextConf.maxtechlevel;
                    break;
            }

            sourceValueTxt.text = currentValue.ToString();
            nextValueTxt.text = nextValue.ToString();

            if (currentConf == nextConf) //最大等级
            {
                sourceValueTxt.gameObject.SetActiveEx(false);
                arrow.gameObject.SetActiveEx(false);
            }
            else
            {
                sourceValueTxt.gameObject.SetActiveEx(true);
                arrow.gameObject.SetActiveEx(true);
            }
        }
    }

    public enum RightTypeEnum
    {
        MaxPetTake,
        MaxTechLevel,
        MaxCellOcc
    }
}

