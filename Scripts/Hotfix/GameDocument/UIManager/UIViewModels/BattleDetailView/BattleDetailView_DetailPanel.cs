using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using Coffee.UIExtensions;
using SuperScrollView;
using System.Collections.Generic;
using GameClass.UI;

namespace ETHotfix
{
    public class BattleDetailView_DetailPanel : UIControllerBase
    {
        [UIFieldInit("BgWin")]
        public Image BgWin;
        [UIFieldInit("BgLose")]
        public Image BgLose;
        [UIFieldInit("head")]
        public AvatarController Avatar;
        [UIFieldInit("NameTxt")]
        public Text NameTxt;
        [UIFieldInit("LvlTxt")]
        public Text LvlTxt;
        [UIFieldInit("ResultImage")]
        public LocalizationImage ResultImage;
        [UIFieldInit("DataListView")]
        public LoopListView DataList;

        public void SetData(PlayerStatisticData player, BattleResultEnum result, bool isLeft, long maxDamage, long maxCure, long maxDamaged)
        {
            if (result == BattleResultEnum.Draw)
            {
                BgWin.gameObject.SetActive(isLeft);
                BgLose.gameObject.SetActive(!isLeft);
            }
            else
            {
                BgWin.gameObject.SetActive(result == BattleResultEnum.Win);
                BgLose.gameObject.SetActive(result == BattleResultEnum.Lose);
            }

            Avatar.SetData(player.PlayerBaseInfo.AvatarBorder, player.PlayerBaseInfo.Avatar, player.PlayerBaseInfo.AvatarBorderRank);

            NameTxt.text = player.PlayerBaseInfo.PlayerName;

            LvlTxt.text = CommonTools.GetLvlString(player.PlayerBaseInfo.Level);

            switch (result)
            {
                case BattleResultEnum.Win:
                    ResultImage.SetSprite(UISpriteLoader.BattleDetailView._jiesuan_win); break;
                case BattleResultEnum.Lose:
                    ResultImage.SetSprite(UISpriteLoader.BattleDetailView._jiesuan_lose); break;
                case BattleResultEnum.Draw:
                    ResultImage.SetSprite(UISpriteLoader.PetFightSettleView._jiesuan_text_ping); break;
            }

            List<PetBattleDetailData> listData = new List<PetBattleDetailData>();
            if (player.PetDataList != null)
            {
                foreach (var petData in player.PetDataList)
                {
                    long damage = petData.StatisticData.Damage;
                    long cure = petData.StatisticData.Cure;
                    long damaged = petData.StatisticData.Damaged;
                    listData.Add(new PetBattleDetailData
                    {
                        isLeft = isLeft,
                        WinnerResult = result,
                        PlayerId = player.PlayerBaseInfo.PlayerId,
                        PetStatisticData = petData,
                    });
                }
                foreach (var detailData in listData)
                {
                    detailData.MaxDamageValue = maxDamage;
                    detailData.MaxCureValue = maxCure;
                    detailData.MaxDamagedValue = maxDamaged;
                }
            }

            DataList.UpdateList<PetBattleDetailData, BattleDetailView_DetailItem>(this, listData, (item) =>
            {
                item.IsWinner = result == BattleResultEnum.Win;
            });
        }
    }
}
