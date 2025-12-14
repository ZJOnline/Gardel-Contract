using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETHotfix.GameManager;
using ETModel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetFight_RoleController : UIControllerBase
    {
        [UIFieldInit("ChatTipBorder")]
        GameObject UI_ChatTipGo;
        [UIFieldInit("ChatTipText")]
        Text UI_ChatTipText;
        [UIFieldInit("LifeBar")]
        Image UI_LifeBar;
        [UIFieldInit("BossModeLifebar")]
        PetFight_BossLifebar UI_BossLifeBar;
        [UIFieldInit("RoleLevel")]
        Text UI_RoleLevel;
        [UIFieldInit("RoleName")]
        Text UI_RoleName;
        [UIFieldInit("RoleHead")]
        AvatarController UI_RoleHead;
        //[UIFieldInit("BuffGrid")]
        //PetFight_BuffGrid UI_BuffGrid;
        [UIFieldInit("playerInfoItem")]
        public UnityEngine.GameObject playerInfoItem;
        [UIFieldInit("GoIntoBattlePetPool")]
        public ETHotfix.PetFight_GoIntoBattlePetPool GoIntoBattlePetPool;

        private TweenerCore<float, float, FloatOptions> m_lifeBarTween;
        /// <summary> 设置角色血量百分比 </summary>
        public float LifeBarPerValue
        {
            set
            {
                m_lifeBarTween?.Kill();
                ILDotween.To(
                    () => UI_LifeBar.fillAmount,
                    (x) => UI_LifeBar.fillAmount = x,
                    value,
                    0.2f
                    ).SetEase(Ease.InOutQuad);
            }
        }

        internal void SetData(C_PlayerBaseInfo selfPlayerBaseInfo, float lifePer, bool isBossMode, CampEnum camp)
        {
            m_isBossMode = isBossMode;

            UI_LifeBar.gameObject.SetActive(!isBossMode);

            if (UI_BossLifeBar != null)
                UI_BossLifeBar.gameObject.SetActive(isBossMode);

            UI_RoleName.text = GameDocument.Instance.FightManager.GetPlayerName(selfPlayerBaseInfo);
            UI_RoleLevel.text = CommonTools.GetLvlString(selfPlayerBaseInfo.level);

            UI_RoleHead.SetData(selfPlayerBaseInfo.avatarBorder, selfPlayerBaseInfo.avatar, selfPlayerBaseInfo.avatarBorderRank);
            LifeBarPerValue = lifePer;

            //UI_BuffGrid.SetData(camp);
            bool isSelf = GameDocument.Instance.FightManager.SelfCamp == camp;
            if (isSelf)
            {
                playerInfoItem.gameObject.SetActive(false);
                GoIntoBattlePetPool.Show();
                GoIntoBattlePetPool.SetCamp(camp);
            }
            else
            {
                switch (GameDocument.Instance.FightManager.BattleType)
                {
                    case C_BattleTypeEnum.Null:
                        break;
                    case C_BattleTypeEnum.PVE:
                        playerInfoItem.gameObject.SetActive(true);
                        GoIntoBattlePetPool.Hide();
                        //var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Head>()["id"][selfPlayerBaseInfo.avatar];
                        //var avatarRes = conf != null ? conf.icon : null;
                        //UI_RoleHead.SetData(UISpriteLoader.PetFightView._zhandou_di_difang, avatarRes);
                        break;
                    case C_BattleTypeEnum.PVP:
                        playerInfoItem.gameObject.SetActive(false);
                        GoIntoBattlePetPool.Show();
                        GoIntoBattlePetPool.SetCamp(camp);
                        break;
                    default:
                        break;
                }
            }
        }

        private Coroutine aniRoutin;
        private TweenerCore<Vector3, Vector3, VectorOptions> openTween;
        private TweenerCore<Vector3, Vector3, VectorOptions> closeTween;
        private bool m_isBossMode;

        protected override void OnAwake()
        {
            UI_ChatTipGo.SetActive(false);
        }

        public void ShowChatTip(string tipContent)
        {
            UI_ChatTipText.text = tipContent;

            if (aniRoutin != null) StopCoroutine(aniRoutin);
            openTween?.Kill();
            closeTween?.Kill();

            aniRoutin = StartCoroutine(tipAnimationHandle());
        }

        IEnumerator tipAnimationHandle()
        {
            UI_ChatTipGo.SetActive(true);
            UI_ChatTipGo.transform.localScale = Vector3.zero;

            openTween = ILDotween.To(
                () => UI_ChatTipGo.transform.localScale,
                (value) => UI_ChatTipGo.transform.localScale = value,
                Vector3.one,
                0.2f
                ).SetEase(Ease.OutBack);

            yield return new WaitForSeconds(3f);

            closeTween = ILDotween.To(
                () => UI_ChatTipGo.transform.localScale,
                (value) => UI_ChatTipGo.transform.localScale = value,
                Vector3.zero,
                0.2f
                ).SetEase(Ease.InBack);

            yield return new WaitForSeconds(0.2f);

            UI_ChatTipGo.transform.localScale = Vector3.one;
            UI_ChatTipGo.SetActive(false);
        }
    }
}

