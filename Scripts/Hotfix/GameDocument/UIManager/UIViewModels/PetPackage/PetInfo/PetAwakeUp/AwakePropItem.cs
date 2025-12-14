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

namespace ETHotfix
{
    public enum AwakeType { 
        Attack=1,
        Defense,
        Health
    }
    public  class AwakePropItem : UIControllerBase
    {
        [UIFieldInit("NumberText")]
        public GameClass.UI.LocalizationText NumberText;
        [UIFieldInit("maxAwake")]
        public UnityEngine.GameObject maxAwake;
        [UIFieldInit("PropregressNumber")]
        public GameClass.UI.LocalizationText PropregressNumber;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("SelectImg")]
        public CImage SelectImg;
        [UIFieldInit("AwakePropItem")]
        public ButtonEx AwakePropItem_ButtonEx;
        [UIFieldInit("AwakePropItem")]
        public SimpleRaycast AwakePropItem_SimpleRaycast;
        [UIFieldInit("upLvlEffect")]
        public UnityEngine.GameObject upLvlEffect;
        [UIFieldInit("AwakePropProcessItem")]
        public ETHotfix.BallProgressItem AwakePropProcessItem;



        [UISerializable]
        public AwakeType type;


        PetViewManager manager;
        public AwakePropData data = new AwakePropData();
        public System.Action<AwakePropData> ClickAction;
        PetAwakenConfig config;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            Name.text = GameDocument.Instance.StrLib[PropertyUtil.GetPropertyConfig((int)type).name];
            AwakePropItem_ButtonEx.onClick.Add(OnClick);
            data.type = type;
        }

        private void OnClick()
        {
            ClickAction?.Invoke(data);
        }

        protected override void OnShow()
        {
            upLvlEffect.gameObject.SetActive(false);
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(PetInfo petInfo)
        {
            int awakeMaxLvl = manager.PetAwakenLogic.GetAwakeMaxLvl((int)type, petInfo.PetConfig.propertymodel);

            int currentLvl = 0;
            int exp = 0;
            foreach (var it in petInfo.petProto.Awake)
            {
                if ((AwakeType)it.Type == type)
                {
                    currentLvl = it.Level;
                    exp = it.CurExp;
                }
            }
            config = manager.PetAwakenLogic.GetAwakeCfg((int)type, currentLvl, petInfo.PetConfig.propertymodel);
            //maxAwake.gameObject.SetActive(currentLvl >= awakeMaxLvl);
            NumberText.text = string.Format(GameDocument.Instance.StrLib[1688], currentLvl);
     
            data.maxLvl = awakeMaxLvl;
            data.currentLvl = currentLvl;
            data.needPetLvl = config.petlvl;
            SetProgress(exp);
        }

        public void SelectIt(AwakeType type)
        {
            SelectImg.gameObject.SetActive(this.type == type);
        }
        public void SetProgress(int exp) {
            if (data.currentLvl >= data.maxLvl)
            {//最大等级
                PropregressNumber.text = "Max";
                AwakePropProcessItem.SetProgress(1);
            }
            else
            {

                PropregressNumber.text = exp.ToKMString() + "/" + config.needexp.ToKMString();
                float progress= (float)exp / config.needexp;
                AwakePropProcessItem.SetProgress(progress);
            }
        }
        public async void PlayEffect() {
            upLvlEffect.gameObject.SetActive(true);
            await 1f;
            upLvlEffect.gameObject.SetActive(false);
        }
    }
    public class AwakePropData
    {
        public AwakeType type;
        public int needPetLvl;
        public int currentLvl;
        public int maxLvl;
    }
}
