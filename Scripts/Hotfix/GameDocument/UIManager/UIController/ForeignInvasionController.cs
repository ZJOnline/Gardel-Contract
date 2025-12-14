using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Excel;

namespace ETHotfix
{
    public class ForeignInvasionController : UIControllerBase
    {
        [UIFieldInit("progressSlider_1")]
        public UnityEngine.UI.Slider progressSlider_1;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Text Num_Text;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Outline Num_Outline;
        [UIFieldInit("Effect")]
        public UnityEngine.GameObject Effect;
        [UIFieldInit("Node")]
        public SimpleRaycast Node_SimpleRaycast;
        [UIFieldInit("Node")]
        public ButtonEx Node_ButtonEx;
        [UIFieldInit("RewardImage")]
        public UnityEngine.UI.Image RewardImage_Image;
        [UIFieldInit("RewardImage")]
        public FloatTipInvoker RewardImage_FloatTipInvoker;

        bool animaOver;
        public BuildInfo buildInfo;
        private NewForeignInvasionBuildingsConfig newForeignInvasionBuildingsConfig;
        protected override void OnAwake()
        {
            Node_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.ForeignInvasionManager.AttackBuildInfo.ContainsKey(buildInfo.BuildId))
                {
                    var attackInfo = GameDocument.Instance.ForeignInvasionManager.AttackBuildInfo[buildInfo.BuildId];
                    {
                        var reward = GameDocument.Instance.ForeignInvasionManager.FindWaveReward(attackInfo.BuildId, attackInfo.CurWave);
                        GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetServerData(BattleSubTypeEnum.BsteNewForeignInvasion, attackInfo.monsterbattlePets, reward, string.Empty, buildInfo.BuildId.ToString());
                    }
                }
            });

        }

        protected override void OnShow()
        {
            GameDocument.Instance.ForeignInvasionManager.OnBuildInfoChange += ForeignInvasionManager_OnBuildInfoChange;
        }

        private async void ForeignInvasionManager_OnBuildInfoChange()
        {
            if (GameDocument.Instance.ForeignInvasionManager.BuildInfoDic.ContainsKey(buildInfo.BuildId))
            {
                buildInfo = GameDocument.Instance.ForeignInvasionManager.BuildInfoDic[buildInfo.BuildId];
                Debug.Log($"remainId:{buildInfo.BuildId} remainWave:{buildInfo.remainWave}lastwave:{buildInfo.lastwave}");
                if (buildInfo.remainWave > 0)
                {
                    Num_Text.text = buildInfo.remainWave.ToString();
                    progressSlider_1.value = buildInfo.remainWave * 1.0f / buildInfo.totalWave;
                    buildInfo = GameDocument.Instance.ForeignInvasionManager.BuildInfoDic[buildInfo.BuildId];
                }
                else if (buildInfo.remainWave != buildInfo.lastwave)
                {
                    Node_ButtonEx.gameObject.SetActive(false);
                    var temp = CreateUIEffect(UIEffectloader.ui_gwrq_guangqiu_02, Effect.transform);
                    await new WaitForSeconds(0.5f);
                    ReleaseUIEffect(temp);
                    gameObject.SetActive(false);
                }
                else
                {
                    gameObject.SetActive(false);
                }
            }
        }

        protected override void OnHide()
        {
            ReleaseUIEffect(firee);
            firee = null;
            GameDocument.Instance.ForeignInvasionManager.OnBuildInfoChange -= ForeignInvasionManager_OnBuildInfoChange;
        }

        public async void PlayEffect(BuildInfo ibuildInfo, Transform effectTf, bool isEffect, MainView main)
        {
            buildInfo = ibuildInfo;
            gameObject.SetActive(true);
            newForeignInvasionBuildingsConfig = GameDocument.Instance.ForeignInvasionManager.FindBuildConfigById(buildInfo.BuildId);
            animaOver = false;
            main.effectCount++;
            if (isEffect)
            {
                Node_ButtonEx.gameObject.SetActive(false);
                await newForeignInvasionBuildingsConfig.delaytime;
                var effect = CreateUIEffect(UIEffectloader.ui_wdrq_yunshi_01, Effect.transform);
                effect.gameObject.transform.localScale = new Vector3(newForeignInvasionBuildingsConfig.stonesize, newForeignInvasionBuildingsConfig.stonesize);
                effect.gameObject.transform.localPosition = new Vector3(0, newForeignInvasionBuildingsConfig.y);
                await 0.7f;
                firee = CreateUIEffect(newForeignInvasionBuildingsConfig.firename, Effect.transform);
                firee.gameObject.transform.localPosition = new Vector3(0, newForeignInvasionBuildingsConfig.firey);
                firee.gameObject.transform.SetSiblingIndex(0);
                main.RearGoScrollView_ShakeBehaviour.Shake();
                await 1.0f;
                ReleaseUIEffect(effect);
            }
            main.effectCount--;
            animaOver = true;
        }
        private UIEffectObject firee;

        public void SetData()
        {
            gameObject.SetActive(true);
            Node_ButtonEx.gameObject.SetActive(true);
            Num_Text.text = buildInfo.remainWave.ToString();
            progressSlider_1.value = buildInfo.remainWave * 1.0f / buildInfo.totalWave;
            if (newForeignInvasionBuildingsConfig == null)
            {
                newForeignInvasionBuildingsConfig = GameDocument.Instance.ForeignInvasionManager.FindBuildConfigById(buildInfo.BuildId);
            }
            if (newForeignInvasionBuildingsConfig != null)
            {
                var rewards = CommonTools.GetRewardView(newForeignInvasionBuildingsConfig.freerewards);
                if (rewards.Count > 0)
                {
                    CommItem_CommItem.SetData(rewards[0]);
                    RewardImage_Image.SetSprite(rewards[0].Icon);
                    RewardImage_FloatTipInvoker.ContentStrID = rewards[0].TipId;
                }
            }

            if (firee==null)
            {
                firee = CreateUIEffect(newForeignInvasionBuildingsConfig.firename, Effect.transform);
                firee.gameObject.transform.localPosition = new Vector3(0, newForeignInvasionBuildingsConfig.firey);
                firee.gameObject.transform.SetSiblingIndex(0);
            }

        }


        public async void DisableEffect(Transform effectTf)
        {

            Node_ButtonEx.gameObject.SetActive(false);
            var effect = CreateUIEffect(UIEffectloader.ui_gwrq_guangqiu_01, effectTf.transform);
            effect.gameObject.SetActive(false);
            effect.gameObject.transform.position = gameObject.transform.position;
            effect.gameObject.transform.localRotation = Quaternion.FromToRotation(Vector3.left, (effectTf.position - effect.gameObject.transform.position));
            effect.gameObject.SetActive(true);
            var tween = effect.gameObject.transform.DOMove(effectTf.position, 0.5f).SetEase(Ease.InSine);

            await new WaitForSeconds(0.5f);
            ReleaseUIEffect(effect);

        }


    }
}
