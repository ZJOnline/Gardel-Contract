using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass.UI;
using System.Collections.Generic;
using System.Collections;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("PetTreasureView", EnumUIType.Window)]
    public partial class PetTreasureView : UIViewModelBase
    {
        private RewardView consume;
        protected override void OnAwake()
        {
            Close_Btn_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });

            btn_add_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetTreasureGetWayView>().SetData(GameDocument.Instance.ActivityManager.PetTreasureActivity.DailyMissionInfos);
            });

            OkButton_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.ActivityManager.PetTreasureActivity.RemainTimes <= 0)
                {
                    GameDocument.Instance.UIManager.ShowUI<PetTreasureGetWayView>().SetData(GameDocument.Instance.ActivityManager.PetTreasureActivity.DailyMissionInfos);
                }
                else if (ResUtil.TryUseResNotShowTip((int)consume.Type, consume.Id, consume.Num))//ÎïÆ·²»×ã
                {
                    GameDocument.Instance.ActivityManager.PetTreasureActivity.WorshipHads();
                }
            });
        }


        GPCommon.Timer timer;
        protected override void OnShow()
        {
            // GameDocument.Instance.ActivityManager.PetTreasureActivity.OnRecordMessageUpdated += OnRecordMessageUpdated;
            //GameDocument.Instance.ActivityManager.PetTreasureActivity.OnMissionUpdated += OnMissionUpdated;
            //GameDocument.Instance.ActivityManager.PetTreasureActivity.OnEffectUpdated += PetTreasureActivity_OnEffectUpdated;
            timer.TryKill();
            timer = GPCommon.Timer.EndlessRepeat(10f, RandSetActive);

            EventManager.Regist(HotfixEventId.OnRecordMessageUpdated, OnRecordMessageUpdated);
            EventManager.Regist(HotfixEventId.OnMissionUpdated, OnMissionUpdated);
            EventManager.Regist(HotfixEventId.OnEffectUpdated, PetTreasureActivity_OnEffectUpdated);

            Time_RemainTimeCounter.StartCount(GameDocument.Instance.ActivityManager.PetTreasureActivity.GetStateRelativeTimeSpan());
            OnMissionUpdated();
            OnRecordMessageUpdated();
            ContentNode.gameObject.SetActive(false);
        }

        private void PetTreasureActivity_OnEffectUpdated(object obj)
        {
            if (obj is bool flag)
            {
                StartCoroutine(PlayEffect(flag));
            }
        }

        private IEnumerator PlayEffect(bool isflag)
        {
            if (isflag)
            {
                ui_hadisi_kai_02.gameObject.SetActive(true);
                yield return new WaitForSeconds(1.3f);
                ui_hadisi_kai_02.gameObject.SetActive(false);
            }
            else
            {
                ui_hadisi_kai_01.gameObject.SetActive(true);
                yield return new WaitForSeconds(1.1f);
                ui_hadisi_kai_01.gameObject.SetActive(false);
            }
            GameDocument.Instance.ActivityManager.PetTreasureActivity.RecordMessageUpdata();
        }

        private void OnRecordMessageUpdated()
        {
            RecordScrollView_LoopListView.UpdateList<PetTreasureRecord, PetTreasureRecordItem>(this, GameDocument.Instance.ActivityManager.PetTreasureActivity.GetRecord());
        }

        private void RandSetActive()
        {
            var details = GameDocument.Instance.ActivityManager.PetTreasureActivity.ActivityDetails;
            ContentNode.gameObject.SetActive(!string.IsNullOrEmpty(details) &&!ContentNode.gameObject.activeSelf);
        }

        private void OnMissionUpdated()
        {
            times_Text.text = GameDocument.Instance.ActivityManager.PetTreasureActivity.RemainTimes.ToString();
            consume = GameDocument.Instance.ActivityManager.PetTreasureActivity.GetConsumeByCount();
            TipsLocalText.text = string.Format(GameDocument.Instance.StrLib[697], GameDocument.Instance.ActivityManager.PetTreasureActivity.minMultiple, GameDocument.Instance.ActivityManager.PetTreasureActivity.maxMultiple);
            consumeBar_ConsumeBar.SetRewardView(consume);
            Content.text = GameDocument.Instance.ActivityManager.PetTreasureActivity.ActivityDetails;
        }
        protected override void OnHide()
        {
            timer.TryKill();
            //GameDocument.Instance.ActivityManager.PetTreasureActivity.OnRecordMessageUpdated -= OnRecordMessageUpdated;
            //GameDocument.Instance.ActivityManager.PetTreasureActivity.OnMissionUpdated -= OnMissionUpdated;
            //GameDocument.Instance.ActivityManager.PetTreasureActivity.OnEffectUpdated -= PetTreasureActivity_OnEffectUpdated;
            EventManager.UnRegist(HotfixEventId.OnRecordMessageUpdated, OnRecordMessageUpdated);
            EventManager.UnRegist(HotfixEventId.OnMissionUpdated, OnMissionUpdated);
            EventManager.UnRegist(HotfixEventId.OnEffectUpdated, PetTreasureActivity_OnEffectUpdated);
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.PETTREASURENEW_LEAF);
        }
    }
}
