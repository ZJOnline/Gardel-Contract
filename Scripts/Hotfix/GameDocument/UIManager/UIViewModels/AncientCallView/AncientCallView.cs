using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using GameClass;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using ETHotfix.PetUtils;
using DG.Tweening;
using static ETHotfix.UIControllerBase;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("AncientCallView", EnumUIType.Page)]
    public partial class AncientCallView : UIViewModelBase, IUIUpdator
    {
        AncientCallManager manager;
        private int altarId;

        public enum AltarType
        {
            /// <summary>
            /// 自然
            /// </summary>
            Nature = 1,
            /// <summary>
            /// 蛮荒
            /// </summary>
            Jungle,
            /// <summary>
            /// 深渊
            /// </summary>
            Abyss,
            /// <summary>
            /// 地狱
            /// </summary>
            Hell
        }
        AltarType defaultId = AltarType.Nature;
        /// <summary>
        /// 初始位置
        /// </summary>
        const string restClip = "ui_yuangujitai_00";
        /// <summary>
        /// 左移
        /// </summary>
        const string leftClip = "ui_yuangujitai_01";
        /// <summary>
        /// 右移
        /// </summary>
        const string rightClip = "ui_yuangujitai_02";
        /// <summary>
        /// 对调
        /// </summary>
        const string exchangeClip = "ui_yuangujitai_03";
        /// <summary>
        /// 当前转盘所处的位置
        /// </summary>
        int currentPosIndex = 0;
        int itemCount = 4;
        /// <summary>
        /// 动画播放旋转的帧数
        /// </summary>
        const int turnFragment = 28;
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_AncientAltar;
        List<string> itemName = new List<string> { };
        protected override void OnAwake()
        {
            back_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });
            probabilityTipBtn_ButtonEx.onClick.Add(OnProbabilty);
            transfer_ButtonEx.onClick.Add(ShowTransferPanle);
            ancientContract.SetType(MoneyType.Item, null, (int)ItemIDEnum.AncientContract);
            ancientEssence.SetType(MoneyType.Item, null, (int)ItemIDEnum.AncientEssence);
            manager = GameDocument.Instance.AncientCallManager;
            callBtn_ButtonEx.onClick.Add(OnCall);
            foreach (var it in altarItems_ButtonEx)
            {
                it.onClick.Add(() =>
                {
                    OnChoseGrad(it.gameObject.transform.parent.parent.GetSiblingIndex());
                });
            }
            AnimationEventUtil eventUtil = animation.AddAnimationEventUtil();
            eventUtil.PlayeEnd = OnAnimationEnd;
            foreach (AnimationState it in animation)
            {
                it.clip.AddPlayEndEvent();
            }
            animation.AddClipByFrameEvent(animation.GetClip(leftClip), turnFragment, leftClip, OnTurnEnd);
            animation.AddClipByFrameEvent(animation.GetClip(rightClip), turnFragment, rightClip, OnTurnEnd);
            itemCount = grades_ButtonEx.Count;
            scrollView.onValueChanged.AddListener(OnValueChange);
            var list = GameDocument.Instance.AncientCallManager.AltarConfigs["id"][1].probabilitydesc;
            layout_UIControlPool.UpdateList<List<int>, DrawProbabilityItem>(list);
            guaranteed.gameObject.SetActive(GameDocument.Instance.GameConfig.ancientguaranteed);
            MapBtn_ButtonEx.onClick.Add(OnMapBtn);

            ancientCallToggle_ButtonEx.onClick.Add(() => { SwitchView(1); });
            ancientTempleToggle_ButtonEx.onClick.Add(() => { SwitchView(2); });
            ancientTempleToggle_FunctionType.onClick.Add(() => { CommonTools.FunctionUnLcokTips(ancientTempleToggle_FunctionType.enumType); });
        }

        /// <summary>
        /// 1为远古祭坛 2为上古神庙
        /// </summary>
        /// <param name="view"></param>
        private void SwitchView(int view)
        {
            switch (view)
            {
                case 1:
                    ancientCallToggle_AncientCallToggleBtn.SetChoosen();
                    ancientTempleToggle_AncientCallToggleBtn.SetNotChoosen();
                    ancientCall.SetActiveEx(true);
                    ancientTemple.SetActiveEx(false);
                    break;
                case 2:
                    ancientCallToggle_AncientCallToggleBtn.SetNotChoosen();
                    ancientTempleToggle_AncientCallToggleBtn.SetChoosen();
                    ancientCall.SetActiveEx(false);
                    ancientTemple.SetActiveEx(true);
                    break;
            }
        }


        private async void OnMapBtn()
        {
            if (isReqing)
                return;
            isReqing = true;
            await GameDocument.Instance.ThatCardManager.ReqDrawRateInfo();
            isReqing = false;
            GameDocument.Instance.UIManager.ShowUI<DrawcardMapView>().SetData();
        }

        bool isNeedRestPos = false;
        bool isTurned = true;
        private void OnTurnEnd(string arg1, string arg2)
        {
            isNeedRestPos = true;
            isTurned = true;
            //Debug.Log("TurnEnd"+arg1);
        }

        /// <summary>
        /// 通过scroll的位置决定动画状态
        /// </summary>
        private void UpdateAnimationByScrollPos()
        {
            float pos = scrollView.horizontalNormalizedPosition;
            float value = (pos - 0.5f);
            value *= 2;
            SetAnimationProcess(value);
        }

        private void OnValueChange(Vector2 arg0)
        {
            if (!isMouseDown || !scrollView.horizontal)//脱动时不能运动
            {
                return;
            }
            //Debug.Log("onvalueChange=>>" + scrollView.horizontalNormalizedPosition);
            isSlide = true;
            UpdateAnimationByScrollPos();

        }
        float currentProcess;
        public void SetAnimationProcess(float number)
        {
            currentProcess = number;
            float value = 0;
            int frame = 0;
            AnimationClip clip = null;
            if (currentProcess < 0)
            {
                value = -currentProcess;
                clip = animation.GetClip(rightClip);
                frame = (int)(clip.length * clip.frameRate * value);
                animation.StopAnimationInFrament(frame, rightClip);
                lastPlayClip = rightClip;
            }
            else
            {
                value = currentProcess;
                clip = animation.GetClip(leftClip);
                frame = (int)(clip.length * clip.frameRate * value);
                animation.StopAnimationInFrament(frame, leftClip);
                lastPlayClip = leftClip;
            }
            if (frame >= turnFragment)
            {
                isNeedRestPos = true;
            }
        }
        private void OnAnimationEnd(string obj)
        {
            AnimationEnd(obj, true);
        }

        private void AnimationEnd(string clipName, bool needRest)
        {
            int number = 0;
            switch (clipName)
            {
                case leftClip:
                    number = -1;
                    //Debug.Log("<<<<<");
                    break;
                case rightClip:
                    number = 1;
                    //Debug.Log(">>>>>");
                    break;
                case exchangeClip:
                    number = 2;
                    //Debug.Log("^^^^");
                    break;
                case restClip:
                    scrollView.horizontal = true;
                    isTurned = true;
                    //Debug.Log("------");
                    break;
            }
            if (number != 0)
            {
                //Debug.Log("currentPosIndex start=>" + currentPosIndex);
                //Debug.Log("number=>" + number);
                currentPosIndex += number;
                currentPosIndex = GetNormalizationIndex(currentPosIndex);
                //Debug.Log("currentPosIndex end=>" + currentPosIndex);
                RestPos();
                if (needRest)
                {
                    animation.Play(restClip);
                    lastPlayClip = restClip;
                }
            }
            isNeedRestPos = false;//重置
        }
        string lastPlayClip;
        public void OnChoseGrad(int index)
        {
            //Debug.Log("click ->" + index);
            if (isSlide)
            {
                //Debug.Log("-------还在拖动中------------");
                return;
            }
            if (!isTurned)
            {
                //Debug.Log("-------还未cd------------");
                return;
            }
            if (isTurned)
            {
                isTurned = false;
                if (animation.isPlaying)
                {
                    animation.Stop();
                    if (!string.IsNullOrEmpty(lastPlayClip))//没完成上次播放，强制完成
                    {
                        switch (lastPlayClip)
                        {
                            case leftClip:
                                switch (index)
                                {
                                    case 0:
                                        index = 2;
                                        break;
                                    case 1:
                                        index = 0;
                                        break;
                                    case 2:
                                        index = 1;
                                        break;
                                    case 3:
                                        index = 3;
                                        break;
                                }
                                break;
                            case rightClip:
                                switch (index)
                                {
                                    case 0:
                                        index = 1;
                                        break;
                                    case 1:
                                        index = 0;
                                        break;
                                    case 2:
                                        index = 2;
                                        break;
                                    case 3:
                                        index = 3;
                                        break;
                                }
                                break;
                        }
                        AnimationEnd(lastPlayClip, true);
                    }
                }
                if (index == 3)
                {
                    isTurned = true;
                    lastPlayClip = null;
                    return;
                }
                switch (index)
                {
                    case 0:
                        lastPlayClip = exchangeClip;
                        animation.Play(exchangeClip);
                        break;
                    case 1:
                        lastPlayClip = rightClip;
                        animation.Play(rightClip);
                        break;
                    case 2:
                        lastPlayClip = leftClip;
                        animation.Play(leftClip);
                        break;
                }
            }
        }

        public void RestPos()
        {
            isSlide = false;
            scrollView.horizontalNormalizedPosition = 0.5f;
            int index = 0;
            grades_ButtonEx[0].gameObject.transform.SetSiblingIndex(0);
            grades_ButtonEx[1].gameObject.transform.SetSiblingIndex(1);
            grades_ButtonEx[2].gameObject.transform.SetSiblingIndex(3);
            grades_ButtonEx[3].gameObject.transform.SetSiblingIndex(2);
            for (int i = 0; i < altarItems_ButtonEx.Count; i++)
            {
                Transform trans = altarItems_ButtonEx[i].gameObject.transform;
                index = GetNormalizationIndex(i + currentPosIndex);
                trans.SetParent(grades_ButtonEx[index].transform.Find("target"));
                trans.Rest();
            }
            SetAltarId();
            AltarConfig config = manager.GetAltarConfig(altarId);
            consumeBar_ConsumeBar.SetCfgInfo(config.price);
        }
        private void OnProbabilty()
        {
            GameDocument.Instance.UIManager.ShowUI<AncientCallProbabilityDescView>();
        }

        private void OnCall()
        {
            if (!animation.isPlaying)
                GameDocument.Instance.AncientCallManager.TryReqCallAncient(altarId);
        }

        private void UpdateMustGetDrawTimes()
        {
            var it = manager.AncientMustGetDrawTimes.FirstOrDefault((s) => s.AltarType == altarId);
            int currentNumber = 0;
            if (it != null)
            {
                currentNumber = it.CurTimes;
            }
            var sum = manager.GetAltarConfig(altarId).mustgetdrawtimes;
            MinGuaranteeProgressSlider.value = (float)currentNumber / sum;
            MinGuaranteeProgressTip.text = string.Format(GameDocument.Instance.StrLib[1678], sum - currentNumber);
        }

        void SetAltarId()
        {
            switch (itemCount - currentPosIndex)
            {
                case 1:
                    altarId = 3;
                    break;
                case 2:
                    altarId = 1;
                    break;
                case 3:
                    altarId = 2;
                    break;
                case 4:
                    altarId = 4;
                    break;
            }
            UpdateMustGetDrawTimes();
        }


        public int GetNormalizationIndex(int index)
        {
            index = index % itemCount;
            index = index < 0 ? index + itemCount : index;
            return index;
        }

        private void OnGetAncientAwardAction(List<Reward> obj)
        {
            bool hasNew = false;
            bool hasHighRarity = false;
            int newFragmentID = 0;
            foreach (var it in obj)
            {
                PetFragmentConfig config = GameDocument.Instance.PetViewManager.PetDebrisFindById(it.Id);
                if (config != null)
                {
                    if (config.debrisrarity >= 5)
                    {
                        hasHighRarity = true;
                        if (GameDocument.Instance.PetViewManager.IsCompoundNewPet(it.Id))
                        {
                            newFragmentID = it.Id;
                            hasNew = true;
                            break;
                        }
                    }
                }
            }
            if (hasNew)
            {
                CommGetView.DisableAudio();
                AudioManager.PlaySound(51);
                if (hasHighRarity)
                {
                    PetFragmentConfig petFragment = GameDocument.Instance.PetViewManager.PetDebrisFindById(newFragmentID);
                    if (petFragment != null)
                    {
                        PetBriefIinformation view = GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>();
                        view.SetInfo(petFragment.petid);
                    }
                    return;
                }
            }
            else if (hasHighRarity)
            {
                CommGetView.DisableAudio();
                AudioManager.PlaySound(50);
            }

            CommGetView.Invoke(obj);
        }

        protected override void OnShow()
        {
            animation.Play(restClip);
            RestPos();
            manager.GetAncientAwardAction += OnGetAncientAwardAction;
            manager.GetDrawTimesUpdateAction += Manager_GetDrawTimesUpdateAction;
            ancientTempleToggle_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(ancientTempleToggle_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            SwitchView(1);
        }
        protected override ETTask OnWillHide()
        {
            SwitchView(1);
            return base.OnWillHide();
        }
        protected override void OnHide()
        {
            manager.GetAncientAwardAction -= OnGetAncientAwardAction;
            manager.GetDrawTimesUpdateAction -= Manager_GetDrawTimesUpdateAction;
            if (tweener != null)
            {
                tweener.Kill();
                tweener = null;
            }
            isTurned = true;
        }
        bool isMouseDown = false;
        bool isSlide = false;
        public void OnUpdate()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (!isMouseDown)
                {
                    if (isNeedRestPos && isSlide)
                    {
                        if (!string.IsNullOrEmpty(lastPlayClip))
                        {
                            AnimationEnd(lastPlayClip, true);
                        }
                    }
                    if (tweener != null)
                    {
                        tweener.Kill();
                        tweener = null;
                    }
                }
                isMouseDown = true;
            }
            if (Input.GetMouseButtonUp(0))
            {
                //scrollView.horizontalNormalizedPosition = 0.5f;
                isMouseDown = false;
                TryMoveEnd();

            }
        }
        Tweener tweener;
        private bool isReqing;

        void TryMoveEnd()
        {
            isNeedRestPos = false;
            if (!isSlide)
                return;
            scrollView.horizontal = false;
            float value = 0;
            float endValue = 0;
            float remainTime = 0;
            string clip = string.Empty;
            if (currentProcess < 0)//try right
            {
                clip = rightClip;
                value = -currentProcess;
                float length = animation.GetClip(rightClip).length;
                float nowTime = length * value;
                remainTime = length - nowTime;
                endValue = 0;
            }
            else//try left
            {
                clip = leftClip;
                value = currentProcess;
                float length = animation.GetClip(rightClip).length;
                float nowTime = length * value;
                remainTime = length - nowTime;
                endValue = 1;
            }
            if (tweener != null)
            {
                tweener.Kill();
                tweener = null;
            }
            else
            {
                tweener = ILDotween.To(() => scrollView.horizontalNormalizedPosition, (s) =>
                {
                    scrollView.horizontalNormalizedPosition = s;
                    UpdateAnimationByScrollPos();
                }, endValue, remainTime);
                tweener.OnCompleteEx(() =>
                {
                    AnimationEnd(clip, true);
                });
            }
        }
        //void TryMoveEnd()
        //{
        //    if (!isSlide)
        //        return;
        //    float value = 0;
        //    float time = 0;
        //    if (currentProcess < 0)
        //    {
        //        value = -currentProcess;
        //        time = animation.GetClip(rightClip).length * value;
        //        animation.StopAnimationInTime(time, rightClip);
        //        animation.Play(rightClip);
        //    }
        //    else
        //    {
        //        value = currentProcess;
        //        time = animation.GetClip(leftClip).length * value;
        //        animation.StopAnimationInTime(time, leftClip);
        //        animation.Play(leftClip);
        //    }
        //}


        private void Manager_GetDrawTimesUpdateAction()
        {
            UpdateMustGetDrawTimes();
        }
        void ShowTransferPanle()
        {
            GameDocument.Instance.UIManager.ShowUI<TransferPanel>();
        }
    }
}