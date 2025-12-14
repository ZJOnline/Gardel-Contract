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

namespace ETHotfix
{
    [UIViewModel("GemstoneLvlUpView", EnumUIType.Window)]
    public partial class GemstoneLvlUpView : UIViewModelBase
    {
        //PetViewManager manager;
        //bool isLvlUp;
        //int id;
        //bool isLock;
        //string petId;
        //List<List<int>> consums = new List<List<int>>();
        //protected override void OnAwake()
        //{
        //    manager = GameDocument.Instance.PetViewManager;
        //    LockToggle.onValueChanged.Add(OnValueChange);
        //    evolve_ButtonEx.onClick.Add(OnClick);
        //    Btn_Close.onClick.Add(Hide);
        //    Btn_GiveUp_ButtonEx.onClick.Add(OnGiveUp);
        //    Btn_Save_ButtonEx.onClick.Add(OnSave);
        //}

        //private void OnSave()
        //{
        //    manager.ReqVoidStoneConvertSave(petId);
        //}

        //private void OnGiveUp()
        //{
        //    id = manager.FindPetInfoByIdx(petId).GemCfgId;
        //    RefreshView();
        //}

        //private void OnClick()
        //{
        //    if (!canClick)
        //    {
        //        return;
        //    }
        //    if (isLvlUp)
        //    {
        //        if (ResUtil.TryUseResNotShowTips(consums))
        //            manager.ReqVoidStoneLvUp(petId, isLock);
        //    }
        //    else
        //    {
        //        if (ResUtil.TryUseResNotShowTips(consums))
        //            manager.ReqVoidStoneConvert(petId);
        //    }
        //}

        //private void OnValueChange(bool obj)
        //{
        //    if (isLock != obj)
        //    {
        //        isLock = obj;
        //        RefreshView();
        //    }
        //}

        //protected override void OnShow()
        //{
        //    manager.StoneLvlUpAction += Manager_PetStoneUpdateAction;
        //    manager.StoneConvertAction += Manager_PetStoneUpdateAction;
        //    manager.StoneUpdateAction += Manager_StoneUpdateAction;
        //}

        //private void Manager_StoneUpdateAction()
        //{
        //    id = manager.FindPetInfoByIdx(petId).GemCfgId;
        //    RefreshView();
        //}

        //protected override void OnHide()
        //{
        //    canClick = true;
        //    manager.StoneLvlUpAction -= Manager_PetStoneUpdateAction;
        //    manager.StoneConvertAction -= Manager_PetStoneUpdateAction;
        //    manager.StoneUpdateAction -= Manager_StoneUpdateAction;
        //    if (coroutine != null)
        //        StopCoroutine(coroutine);
        //    coroutine = null;
        //}

        //Coroutine coroutine;
        //private void Manager_PetStoneUpdateAction(int stoneId)
        //{
        //    id = stoneId;
        //    if (coroutine != null)
        //        StopCoroutine(coroutine);
        //    coroutine = StartCoroutine(WatiforPlayEffect());
        //}
        //private bool canClick = true;

        //IEnumerator WatiforPlayEffect()
        //{
        //    canClick = false;
        //    changeEffect.SetActive(false);
        //    AudioManager.PlaySound(39);
        //    yield return new WaitForSeconds(0.02f);
        //    changeEffect.SetActive(true);
        //    yield return new WaitForSeconds(0.5f);
        //    NextStone.Show();
        //    NextStone.SetInfo(id);
        //    UnknownStone.gameObject.SetActive(false);
        //    yield return new WaitForSeconds(0.3f);
        //    if (!isLvlUp)
        //    {
        //        saveBtns.gameObject.gameObject.SetActive(true);
        //        evolve_ButtonEx.gameObject.SetActive(false);
        //        yield return new WaitForSeconds(0.2f);
        //        canClick = true;
        //    }
        //    else {
        //        CommGetView.Invoke(new List<RewardView>() { new RewardView(RewardTypeEnum.RteVoidStone, id, 1) });
        //        yield return new WaitForSeconds(0.2f);
        //        RefreshView();
        //        canClick = true;
        //    }

        //}
        //private void RefreshView()
        //{
        //    saveBtns.gameObject.SetActive(false);
        //    changeEffect.SetActive(false);
        //    var config = manager.FindVoidStoneConfig(id);
        //    CurrentStone.SetInfo(config.id);
        //    if (isLvlUp)//升级
        //    {
        //        Title_LocalizationText.text = GameDocument.Instance.StrLib[1466];
        //        BtnText.text = GameDocument.Instance.StrLib[1466];
        //        if (isLock)
        //        {
        //            UnknownStone.SetActive(false);
        //            NextStone.Show();
        //            var it = manager.GetNextVoidStone(id);
        //            if (it == null)
        //            {
        //                Debug.LogError("找不到下一级配置");
        //                NextStone.Hide();
        //            }
        //            else
        //            {
        //                NextStone.Show();
        //                NextStone.SetInfo(it.id);
        //            }
        //        }
        //        else
        //        {
        //            UnknownStone.SetActive(true);
        //            NextStone.Hide();
        //        }
        //        consums.Clear();
        //        consums.AddRange(config.upconsume);
        //        if (isLock)
        //        {
        //            consums.AddRange(config.lockconsume);
        //        }
        //        consumes_UIControlPool.UpdateList<List<int>, ConsumeBar>(consums);
        //        LockToggle.gameObject.SetActive(true);
        //        if (config.rarity >= manager.MaxVoidStoneCfg.rarity && config.lv >= manager.MaxVoidStoneCfg.lv)
        //        {//已达最大等级
        //            evolve_ButtonEx.interactable = false;
        //        }
        //        else
        //        {
        //            evolve_ButtonEx.interactable = true;
        //        }

        //        var petInfo = manager.FindPetInfoByIdx(petId);
        //        evolve_ButtonEx.gameObject.SetActive(petInfo.Level >= config.needpetlv);
        //        lvlLimit.gameObject.SetActive(petInfo.Level < config.needpetlv);
        //        lvlLimitText.text = string.Format(GameDocument.Instance.StrLib[1663], config.needpetlv);
        //    }
        //    else
        //    {//转化
        //        Title_LocalizationText.text = GameDocument.Instance.StrLib[1467];
        //        BtnText.text = GameDocument.Instance.StrLib[1467];
        //        consums.Clear();
        //        consums.AddRange(config.changeconsume);
        //        consumes_UIControlPool.UpdateList<List<int>, ConsumeBar>(consums);
        //        UnknownStone.SetActive(true);
        //        NextStone.Hide();
        //        LockToggle.gameObject.SetActive(false);
        //        evolve_ButtonEx.interactable = true;
        //        lvlLimit.gameObject.SetActive(false);
        //        evolve_ButtonEx.gameObject.SetActive(true);
        //    }
         
        //}

        //public void SetInfo(string petId, bool isLvlUp, int id)
        //{
        //    this.petId = petId;
        //    this.isLvlUp = isLvlUp;
        //    this.id = id;
        //    LockToggle.isOn = false;
        //    RefreshView();
        //}
    }
}