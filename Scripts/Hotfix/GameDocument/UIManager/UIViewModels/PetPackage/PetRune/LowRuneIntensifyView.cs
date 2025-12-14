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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("LowRuneIntensifyView", EnumUIType.Window)]
    public partial class LowRuneIntensifyView : UIViewModelBase
    {
        Rune cacheRuneData;
        //List<int> consum;
        /// <summary>
        /// 当前符文数据
        /// </summary>
        Rune currentRune;
        protected override void OnAwake()
        {
            intensifyBtn_RepeatedButton.onClick.Add(OnClickIntensify);
            awakeUpBtn_ButtonEx.onClick.Add(OnAwakeUpView);
            oneKeyIntensifyBtn_ButtonEx.onClick.Add(OnOneKeyIntensify);
        }

        private void OnOneKeyIntensify()
        {
            //consum = GameDocument.Instance.PetViewManager.GetRuneLvlUpConsum(currentRune);
            //if (currentRune.HasBreakthrough())
            //{

            //}
            //else
            //{
            //    if (ResUtil.TryUseResNotShowTip(consum))
            //        GameDocument.Instance.PetViewManager.PetRuneIntensify(cacheRuneData.Id, null, null, true);
            //}


        }

        private void OnAwakeUpView()
        {
            GameDocument.Instance.UIManager.ShowUI<RuneIntensifyView>().InitRuneInfo(cacheRuneData);
            Hide();
        }

        protected override void OnClickMask()
        {
            base.OnClickMask();
            RuneIntensifyView.CloseViewAction?.Invoke();
        }
        private void OnPetRuneLvlUp(Rune rune)
        {
            if (rune.Id == cacheRuneData.Id)
            {
                PlayEffect(rune);
            }
        }
        public float effectTime = 1;
        Coroutine coroutine;
        public void PlayEffect(Rune rune)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
                SetInfo(currentRune);
            }

            coroutine = StartCoroutine(PlayEffectCor(rune));
            currentRune = rune;
        }
        IEnumerator PlayEffectCor(Rune rune)
        {
            if (rune.RuneLvl > cacheRuneData.RuneLvl)
            {
                LowRuneIntensifyItemVariant.PlayLvlChangeEffect();
            }
            List<int> indexs = cacheRuneData.GetIndexAdd(rune);
            AudioManager.PlaySound(8);
            if (indexs != null)
            {
                LowRuneIntensifyItemVariant.PlayPropertyEffect(indexs);
            }
            yield return new WaitForSeconds(effectTime);
            SetInfo(rune);

        }
        private void OnClickIntensify()
        {
            //consum = GameDocument.Instance.PetViewManager.GetRuneLvlUpConsum(currentRune);
            //if (currentRune.HasBreakthrough())
            //{

            //}
            //else
            //{
            //    if (ResUtil.TryUseResNotShowTip(consum))
            //        GameDocument.Instance.PetViewManager.PetRuneIntensify(cacheRuneData.Id, null);
            //}
        }

        protected override void OnShow()
        {
            GameDocument.Instance.RuneManager.OnPetRuneLvlUp += OnPetRuneLvlUp;
        }
        protected override void OnHide()
        {
            GameDocument.Instance.RuneManager.OnPetRuneLvlUp -= OnPetRuneLvlUp;
            if (coroutine != null)
                StopCoroutine(coroutine);
            coroutine = null;
            currentRune = null;
            //Debug.Log("Hide It --------" + Time.time);
        }
        public void SetInfo(Rune rune)
        {
            cacheRuneData = rune;
            Refresh();
        }
        public void InitRuneInfo(Rune rune)
        {
            currentRune = rune;
            cacheRuneData = rune;
            Refresh();
        }
        void Refresh()
        {
            if (cacheRuneData.HasBreakthrough())
            {
                consumeBar_ConsumeBar.Hide();
                oneKeyconsumeBar_ConsumeBar.Hide();
                UpperLimit.SetActive(true);
                LowRuneIntensifyItemVariant.SetInfo(cacheRuneData, cacheRuneData.RuneLvl, cacheRuneData.RuneLvl);
                LowRuneIntensifyItemVariant.SetLvl(cacheRuneData.RuneBookId, cacheRuneData.RuneLvl, cacheRuneData.RuneLvl);
                intensifys.gameObject.SetActive(false);
                return;
            }
            //consum = GameDocument.Instance.PetViewManager.GetRuneLvlUpConsum(cacheRuneData);
            //consumeBar_ConsumeBar.Show();
            oneKeyconsumeBar_ConsumeBar.Show();
            intensifys.gameObject.SetActive(true);
            UpperLimit.SetActive(false);
            LowRuneIntensifyItemVariant.SetInfo(cacheRuneData, cacheRuneData.RuneLvl + 1, cacheRuneData.RuneLvl);
            LowRuneIntensifyItemVariant.SetLvl(cacheRuneData.RuneBookId, cacheRuneData.RuneLvl, cacheRuneData.RuneLvl + 1);
            //consumeBar_ConsumeBar.SetCfgInfo(consum, true, true);


            //能够升到的等级
            int currentLvl = cacheRuneData.RuneLvl;
            int canLvl = currentLvl;
            bool isbreak = cacheRuneData.HasBreakthrough();
            //List<int> oneKeyConsume = new List<int>() { consum[0], consum[1], consum[2] };

            //屏蔽符文消耗
            //foreach (PetRuneUpConsume it in GameDocument.Instance.PetViewManager.PetRuneUpConsumes)
            //{
            //    if (it.runeid == cacheRuneData.RuneBookId)
            //    {
            //        if (it.runelvl > currentLvl && (!isbreak))
            //        {
            //            oneKeyConsume[2] += it.consume[2];
            //            if (ResUtil.EnoughRes(oneKeyConsume))
            //            {
            //                canLvl = it.runelvl;
            //            }
            //            else
            //            {
            //                oneKeyConsume[2] -= it.consume[2];
            //            }
            //        }
            //    }
            //}
            //oneKeyconsumeBar_ConsumeBar.SetCfgInfo(oneKeyConsume, true, true


        }

    }
}