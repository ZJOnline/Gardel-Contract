using Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class ResourceBattleBoxItem : UIControllerBase, ILoopListItem<CustomResourceCopy>, IHeedCallUI
    {

        [UIFieldInit("BuyImage")]
        public Image BuyImage;
        [UIFieldInit("SweepZuanshiText")]
        public GameClass.UI.LocalizationText SweepZuanshiText;
        [UIFieldInit("ChallengeText")]
        public Text ChallengeText;
        [UIFieldInit("Level")]
        public Text LevelText;
        [UIFieldInit("SweepingBtn")]
        public Button SweepingBtn;
        [UIFieldInit("ChallengeBtn")]
        public Button ChallengeBtn;
        [UIFieldInit("ChallengeBtn")]
        public Image ChallengeImg;
        [UIFieldInit("BattlePower")]
        public Text BattlePower;

        [UIFieldInit("CommItem")]
        public List<CommItem> CommItems;

        public Action<ResourceCopy> Sweepingaction;
        public Action<ResourceCopy> Challengeaction;
        private ResourceCopy resData;
        private CustomResourceCopy Customdata;



        protected override void OnAwake()
        {
            SweepingBtn.onClick.Add(() => { Sweepingaction?.Invoke(resData); });
            ChallengeBtn.onClick.Add(() => { Challengeaction?.Invoke(resData); });
        }

        //public 
        public void SetData(CustomResourceCopy data)
        {
            if (data != null && data.Copy != null)
            {
                Customdata = data;
                ChallengeBtn.interactable = data.resResCopy.UnlockProgress.Contains(data.Copy.typepassindex);
                if (data.resResCopy.UnlockProgress.Contains(data.Copy.typepassindex))
                {
                    //ChallengeImg.Recovery();
                    ChallengeText.text = GameDocument.Instance.StrLib[3032];
                }
                else
                {
                    ChallengeText.text = string.Format(GameDocument.Instance.StrLib[3031], data.Copy.unlocklv);
                    // ChallengeImg.SetUIGray();
                }
                ChallengeBtn.gameObject.SetActive(data.resResCopy.UnlockProgress.Contains(data.Copy.typepassindex));
                SweepingBtn.gameObject.SetActive(data.resResCopy.Progress.Contains(data.Copy.typepassindex));
                if (!data.resResCopy.UnlockProgress.Contains(data.Copy.typepassindex) && !data.resResCopy.Progress.Contains(data.Copy.typepassindex))
                {
                    ChallengeBtn.gameObject.SetActive(true);
                }
                resData = data.Copy;
                LevelText.text = string.Format(GameDocument.Instance.StrLib[3030], data.Copy.typepassindex);
                //BattlePower.text = FightPowerUtils.GetFightMakeSumFight(data.Copy.fightmakeid).ToKMString();
                BattlePower.text = GameDocument.Instance.FightConfigManager.GetFightMakeConfig(data.Copy.fightmakeid).needfightpower.ToKMString();
                var rewards = GameDocument.Instance.FightConfigManager.GetWinRewards(data.Copy.fightmakeid);
                rewards = rewards.OrderBy(s => s.Id).ToList();
                foreach (var item in rewards)
                {
                    item.Num = (int)(item.Num * (1 + GameDocument.Instance.PlayerManager.VipAddition.rescopyexaddtion / 100.0f));
                }
                for (int i = 0; i < CommItems.Count; i++)
                {
                    CommItems[i].gameObject.SetActive(i < rewards.Count);
                    if (i < rewards.Count)
                    {
                        CommItems[i].SetRewardView(rewards[i]);
                    }
                }
            }

        }

        public void SetCount(int count)
        {
            ChallengeBtn.interactable = Customdata.resResCopy.UnlockProgress.Contains(Customdata.Copy.typepassindex) && count > 0;
            SweepingBtn.interactable = Customdata.resResCopy.Progress.Contains(Customdata.Copy.typepassindex) && count > 0;
        }

        public void ShowZuanshi(bool show, long num, string name)
        {
            if (show && (ChallengeBtn.interactable || SweepingBtn.interactable))
            {
                BuyImage.gameObject.SetActive(true);
                SweepZuanshiText.text = num.ToString();
            }
            else
            {
                BuyImage.gameObject.SetActive(false);
            }
        }

       public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.ResourceBattle_ArtifactBattle_FirstChallengeBtn };

        public IPointerClickHandler InterableUI => ChallengeBtn;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.ResourceBattle_ArtifactBattle_FirstChallengeBtn)
            {
                return Customdata.Copy.id == 41;
            }

            return false;
        }
    }

}

