using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class SR_SkillInfo : UIControllerBase
    {
        [UIFieldInit("StoneRiftSkillItem")]
        public CImage StoneRiftSkillItem_Image;
        [UIFieldInit("StoneRiftSkillItem")]
        public ButtonEx StoneRiftSkillItem_ButtonEx;
        [UIFieldInit("StoneRiftSkillItem")]
        public ETHotfix.StoneRiftSkillItem StoneRiftSkillItem_StoneRiftSkillItem;
        [UIFieldInit("TextDesc")]
        public GameClass.UI.LocalizationTextEx TextDesc;
        [UIFieldInit("UnlockInfoParent")]
        public UnityEngine.GameObject UnlockInfoParent;
        [UIFieldInit("ImageInfoIcon")]
        public CImage ImageInfoIcon;
        [UIFieldInit("TextInfoDesc")]
        public GameClass.UI.LocalizationTextEx TextInfoDesc;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("consumeBar")]
        public SimpleRaycast consumeBar_SimpleRaycast;
        [UIFieldInit("ButtonLvUp")]
        public CImage ButtonLvUp_Image;
        [UIFieldInit("ButtonLvUp")]
        public ButtonEx ButtonLvUp_ButtonEx;
        [UIFieldInit("ButtonUnlock")]
        public CImage ButtonUnlock_Image;
        [UIFieldInit("ButtonUnlock")]
        public ButtonEx ButtonUnlock_ButtonEx;
        [UIFieldInit("ImageInfoProgress")]
        public CImage ImageInfoProgress;
        [UIFieldInit("TextStreng")]
        public List<GameClass.UI.LocalizationTextEx> TextStreng;
        [UIFieldInit("TextUnlock")]
        public GameClass.UI.LocalizationTextEx TextUnlock;

        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        StoneRiftSkillInfo info;

        protected override void OnAwake()
        {
            ButtonLvUp_ButtonEx.onClick.Add(OnClick_LvUp);
            ButtonUnlock_ButtonEx.onClick.Add(OnClick_UnLock);
        }

        protected override void OnShow()
        {
            manager.action_OneSkill += OnUpdateSkill;
        }

        protected override void OnHide()
        {
            manager.action_OneSkill -= OnUpdateSkill;
        }

        public void SetData(StoneRiftSkillInfo _info)
        {
            info = _info;
            StoneRiftSkillItem_StoneRiftSkillItem.SetData(info);
            TextDesc.text = GameDocument.Instance.StrLib[info.config.desc];
            TextStreng[0].text = manager.SkillUpDesc(info.config.skillupdesc1, info.config.skillupparm1, info.CurLevel);
            TextStreng[0].gameObject.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(TextStreng[0].text));
            TextStreng[1].text = manager.SkillUpDesc(info.config.skillupdesc2, info.config.skillupparm2, info.CurLevel);
            TextStreng[1].gameObject.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(TextStreng[1].text));
            //热更新增
            var cfg = GameDocument.Instance.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_StoneRiftScience>()["id"][info.config.id];
            TextStreng[2].text = manager.SkillUpDesc(cfg.skillupdesc3, cfg.skillupparm3, info.CurLevel);
            TextStreng[2].gameObject.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(TextStreng[2].text));
            //----//
            consumeBar_ConsumeBar.gameObject.SetActive(false);
            if (info.HasPrve)
            {
                var prveinfo = manager.SkillTree.SkillInfoDic[info.PrveId];
                ImageInfoProgress.fillAmount = (float)prveinfo.CurLevel / prveinfo.MaxLevel;
                ImageInfoIcon.SetSprite(prveinfo.config.res);
                TextInfoDesc.text = string.Format(GameDocument.Instance.StrLib[1001835]/*"达到{0}级后解锁"*/,info.PrveLevel);
                TextUnlock.text = GameDocument.Instance.StrLib[prveinfo.config.name];
                UnlockInfoParent.gameObject.SetActive(true);
            }
            else
            {
                UnlockInfoParent.gameObject.SetActive(false);
            }
            if (info.UnLock)
            {
                ButtonLvUp_ButtonEx.gameObject.SetActive(info.CurLevel < info.MaxLevel);
                ButtonUnlock_ButtonEx.gameObject.SetActive(false);
            }
            else if (info.HasPrve)
            {
                ButtonLvUp_ButtonEx.gameObject.SetActive(false);
                var prveinfo = manager.SkillTree.SkillInfoDic[info.PrveId];
                ButtonUnlock_ButtonEx.gameObject.SetActive(prveinfo.CurLevel >= info.PrveLevel);
            }
            else
            {
                ButtonLvUp_ButtonEx.gameObject.SetActive(false);
                RewardView rv = new RewardView(info.config.studyconsume);
                consumeBar_ConsumeBar.gameObject.SetActive(true);
                consumeBar_ConsumeBar.SetRewardView(rv, true, true);
                ButtonUnlock_ButtonEx.gameObject.SetActive(true);
            }
        }

        private async void OnClick_LvUp()
        {
            var b = await manager.Send_CS_StudyStoneRiftScience(info.Id);
            if (b)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1001836]/*"升级成功"*/);
            }
        }

        private async void OnClick_UnLock()
        {
            var b = await manager.Send_CS_StudyStoneRiftScience(info.Id);
            if (b)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1001837]/*"解锁成功"*/);
            }
        }

        private void OnUpdateSkill(StoneRiftSkillInfo _info)
        {
            if (info?.Id == _info.Id)
            {
                SetData(_info);
            }
        }
    }
}
