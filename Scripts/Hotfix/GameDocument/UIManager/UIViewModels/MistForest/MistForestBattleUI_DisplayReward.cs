using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Collections;
using DG.Tweening;
using GPCommon;

namespace ETHotfix
{
    public class MistForestBattleUI_DisplayReward : UIControllerBase
    {
        [UISerializable]
        public int LootAudioId;

        private List<CommItem> m_runtimeRewardItemUI = new List<CommItem>();

        protected override void OnShow()
        {
            GameDocument.Instance.MistBattleManager.OnRewardPeeked += MistBattleManager_OnRewardPeeked;
        }

        protected override void OnHide()
        {
            StopAllCoroutines();
            GameDocument.Instance.MistBattleManager.OnRewardPeeked -= MistBattleManager_OnRewardPeeked;
            foreach (var item in m_runtimeRewardItemUI)
                item.gameObject.SetActiveEx(false);
        }

        private void MistBattleManager_OnRewardPeeked(List<Reward> peekedRewards)
        {
            for (int i = 0; i < peekedRewards.Count; i++)
            {
                var peekedReward = peekedRewards[i];
                var uiItem = GetCommItem(peekedReward, out bool isTreasureBox);
                StartCoroutine(PlayRewardAnimation(uiItem, i, isTreasureBox ? 56 : LootAudioId));
            }
        }

        private CommItem GetCommItem(Reward rewardData, out bool isTreasureBox)
        {
            isTreasureBox = false;
            CommItem res = null;
            foreach (var itemUI in m_runtimeRewardItemUI)
            {
                if (!itemUI.gameObject.activeSelf)
                {
                    res = itemUI; break;
                }
            }
            if (res == null)
            {
                res = CreateChildController<CommItem>(UIControllerBase.AssetList.CommItem, gameObject.transform);
                (res.gameObject.transform as RectTransform).sizeDelta = new Vector2(40, 40);
                res.gameObject.AddComponent<CanvasGroup>().interactable = false;
                m_runtimeRewardItemUI.Add(res);
            }

            var reward = new RewardView(rewardData);
            isTreasureBox = reward.IsMistTreasureBox;
            res.SetData(reward);
            res.gameObject.SetActive(true);

            return res;
        }

        protected override void OnDispose()
        {
            StopAllCoroutines();
        }
        IEnumerator PlayRewardAnimation(CommItem res, int index, int lootAudioId)
        {
            if (lootAudioId != 0)
                AudioManager.PlaySound(lootAudioId);
            if (!TransObjUtil.IsUIObjectDispose(res))
            {
                var cg = res.gameObject.GetComponent<CanvasGroup>();
                if (!TransObjUtil.IsComponentNull(cg))
                {
                    var tf = cg.transform;
                    cg.gameObject.SetActive(true);
                    tf.localScale = Vector3.zero;
                    tf.localPosition = new Vector3(-40 + index * -10, -40, 0);

                    ILDotween.To(
                        () => !TransObjUtil.IsUIObjectDispose(res) ? tf.localScale : Vector3.zero,
                        (value) => { if (!TransObjUtil.IsUIObjectDispose(res)) tf.localScale = value; },
                        Vector3.one,
                        0.3f
                        ).SetEase(Ease.OutBack);
                    ILDotween.To(
                        () => !TransObjUtil.IsUIObjectDispose(res) ? cg.alpha : 0,
                        (value) => { if (!TransObjUtil.IsUIObjectDispose(res)) cg.alpha = value; },
                        1,
                        0.8f
                        );

                    yield return new WaitForSeconds(0.8f);
                    ILDotween.To(
                       () => !TransObjUtil.IsUIObjectDispose(res) ? tf.localPosition : Vector3.zero,
                        (value) => { if (!TransObjUtil.IsUIObjectDispose(res)) tf.localPosition = value; },
                        Vector3.zero,
                        0.5f
                        );
                    ILDotween.To(
                        () => !TransObjUtil.IsUIObjectDispose(res) ? cg.alpha : 0,
                        (value) => { if (!TransObjUtil.IsUIObjectDispose(res)) cg.alpha = value; },
                        0,
                        0.5f
                        );
                    ILDotween.To(
                        () => !TransObjUtil.IsUIObjectDispose(res) ? tf.localScale : Vector3.zero,
                        (value) => { if (!TransObjUtil.IsUIObjectDispose(res)) tf.localScale = value; },
                        Vector3.zero,
                        0.5f
                        );
                    yield return new WaitForSeconds(0.5f);
                    if (!TransObjUtil.IsUIObjectDispose(res))
                    {
                        cg.gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}
