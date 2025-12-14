using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using SuperScrollView;
using System;
using GPCommon;
using System.Collections.Generic;
using Excel;
using DG.Tweening;

namespace ETHotfix
{
    public class RankActivityPage_RankValue : UIControllerBase
    {
        [UIFieldInit("BattlePowerNode")]
        public GameObject BattlePowerNode;
        [UIFieldInit("BattlePowerTxt")]
        public Text BattlePowerTxt;
        [UIFieldInit("NormalRankNode")]
        public GameObject NormalRankNode;
        [UIFieldInit("rankValue")]
        public Text NormalRankValue;
        [UIFieldInit("CommDiamondNode")]
        public GameObject DiamondRankNode;
        [UIFieldInit("diamondAmount")]
        public Text DiamondAmount;


        public void SetRankValue(EnumRankingType rankType, long rankValue, string prefix = null, string ArenaDan = null,int ranking = -1)
        {
            BattlePowerNode.SetActive(false);
            NormalRankNode.SetActive(false);
            DiamondRankNode.SetActive(false);

            switch (rankType)
            {
                case EnumRankingType.ErtPetAbility:
                case EnumRankingType.ErtTeam1Ability:
                case EnumRankingType.ErtAbyssPet:
                case EnumRankingType.ErtHellPet:
                case EnumRankingType.ErtNaturePet:
                case EnumRankingType.ErtWildPet:
                case EnumRankingType.ErtAbility:
                    BattlePowerNode.SetActive(true);
                    BattlePowerTxt.text = rankValue.ToKMString();
                    break;
                case EnumRankingType.ErtArenaScoreLocal: // 竞技场排行显示段位 + 分数
                    NormalRankNode.SetActive(true);
                    if (ranking <= 3)
                    {
                        NormalRankValue.text = $"{ArenaDan} {rankValue}";
                    }
                    else
                    {
                        NormalRankValue.text = $"{rankValue}";
                    }
                    break;
                case EnumRankingType.ErtRecharge:
                    DiamondRankNode.SetActive(true);
                    DiamondAmount.text = rankValue.ToKMString();
                    break;
                case EnumRankingType.ErtConsumeCoupon:
                    DiamondRankNode.SetActive(true);
                    DiamondAmount.text = rankValue.ToKMString();
                    break;
                default:
                    var rankValueTxt = prefix.IsNullOrEmpty() ? rankValue.ToKMString() : prefix + rankValue.ToKMString();
                    NormalRankNode.SetActive(true);
                    NormalRankValue.text = rankValueTxt;
                    break;
            }

        }
    }
}
