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
    public partial class EquipVoidStoneItem : UIControllerBase
    {
        //[UIFieldInit("Icon")]
        //public UnityEngine.UI.Image Icon;
        //[UIFieldInit("Lock")]
        //public UnityEngine.UI.Image Lock;
        //[UIFieldInit("Lvl")]
        //public UnityEngine.UI.Text Lvl;
        //[UIFieldInit("EquipVoidStoneItem")]
        //public UnityEngine.UI.Image EquipVoidStoneItem_Image;
        //[UIFieldInit("EquipVoidStoneItem")]
        //public ButtonEx EquipVoidStoneItem_ButtonEx;
        //[UIFieldInit("Mask")]
        //public UnityEngine.UI.Image Mask;
        //[UIFieldInit("enableLock")]
        //public DG.Tweening.DOTweenAnimation enableLock_DOTweenAnimation;
        //[UIFieldInit("enableLock")]
        //public ETHotfix.AddImage enableLock_AddImage;
        //[UIFieldInit("enableLock")]
        //public UnityEngine.CanvasGroup enableLock_CanvasGroup;
        //[UIFieldInit("unLockEffect")]
        //public UnityEngine.GameObject unLockEffect;
        //[UIFieldInit("PetLevelStar")]
        //public ETHotfix.PetLevelStar PetLevelStar_PetLevelStar;
        //[UIFieldInit("PetLevelStar")]
        //public UnityEngine.UI.HorizontalLayoutGroup PetLevelStar_HorizontalLayoutGroup;
        //[UISerializable]
        //public bool IsSelef = true;


        //PetInfo petInfo;

        //int unlockLvl;
        //protected override void OnAwake()
        //{
        //    unlockLvl = GameDocument.Instance.GameConfig.voidstoneunlocklvl;
        //    EquipVoidStoneItem_ButtonEx.onClick.Add(OnClick);
        //}

        //private void OnClick()
        //{
        //    if (IsSelef)
        //    {
        //        if (unlockLvl > petInfo.Level)
        //        {//未解锁
        //            TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[1601], unlockLvl));
        //        }
        //        else
        //        {//已解锁
        //            if (petInfo.GemCfgId > 0)
        //            {
        //                Debug.Log("petInfo.petProto.VoidStoneId==>" + petInfo.GemCfgId);
        //                GameDocument.Instance.UIManager.ShowUI<GemstoneInfoView>().SetInfo(petInfo.InsId, petInfo.GemCfgId);
        //            }
        //            else
        //            {
        //                GameDocument.Instance.PetViewManager.ReqVoidStoneUnLock(petInfo.InsId);
        //            }
        //        }
        //    }
        //    else
        //    {
        //        if (petInfo.GemCfgId > 0)
        //        {
        //            GameDocument.Instance.UIManager.ShowUI<OhterGemstoneInfoView>().SetInfo(petInfo.InsId, petInfo.GemCfgId);
        //        }
        //    }
        //}

        //private void PetViewManager_PetStoneUpdateAction(int id)
        //{
        //    RefreshView();
        //}

        //Coroutine coroutine;
        //private void PetViewManager_UnLockAction(string petid, int id)
        //{
        //    if (coroutine != null)
        //        StopCoroutine(coroutine);
        //    coroutine = StartCoroutine(WatiforPlayEffect());
        //}
        //float effectTime = 0.5f;
        //IEnumerator WatiforPlayEffect()
        //{
        //    unLockEffect.gameObject.SetActive(true);
        //    Icon.gameObject.SetActive(false);
        //    Mask.gameObject.SetActive(true);
        //    Lock.gameObject.SetActive(false);
        //    enableLock_AddImage.gameObject.SetActive(false);
        //    yield return new WaitForSeconds(effectTime);
        //    CommGetView.Invoke(new List<RewardView>() { new RewardView(RewardTypeEnum.RteVoidStone, petInfo.GemCfgId, 1) });
        //    RefreshView();
        //}

        //protected override void OnShow()
        //{
        //    GameDocument.Instance.PetViewManager.StoneUnLockAction += PetViewManager_UnLockAction;
        //    GameDocument.Instance.PetViewManager.StoneConvertAction += PetViewManager_PetStoneUpdateAction;
        //    GameDocument.Instance.PetViewManager.StoneLvlUpAction += PetViewManager_PetStoneUpdateAction;

        //}
        //protected override void OnHide()
        //{
        //    GameDocument.Instance.PetViewManager.StoneUnLockAction -= PetViewManager_UnLockAction;
        //    GameDocument.Instance.PetViewManager.StoneConvertAction -= PetViewManager_PetStoneUpdateAction;
        //    GameDocument.Instance.PetViewManager.StoneLvlUpAction -= PetViewManager_PetStoneUpdateAction;
        //    if (coroutine != null)
        //    {
        //        StopCoroutine(coroutine);
        //        coroutine = null;
        //    }
        //}

        //private void RefreshView()
        //{
        //    unLockEffect.gameObject.SetActive(false);
        //    if (petInfo == null)
        //    {
        //        enableLock_AddImage.gameObject.SetActive(false);
        //        Icon.gameObject.SetActive(false);
        //        return;
        //    }
        //    enableLock_AddImage.gameObject.SetActive(false);
        //    if (petInfo.GemCfgId > 0)
        //    {
        //        var config = GameDocument.Instance.PetViewManager.FindVoidStoneConfig(petInfo.GemCfgId);
        //        Icon.SetSprite(config.icon);

        //        PetLevelStar_PetLevelStar.Show();
        //        PetLevelStar_PetLevelStar.SetStar(config.lv);
        //        Icon.gameObject.SetActive(true);
        //        Mask.gameObject.SetActive(false);
        //    }
        //    else
        //    {
        //        PetLevelStar_PetLevelStar.Hide();
        //        Icon.gameObject.SetActive(false);
        //        Mask.gameObject.SetActive(true);
        //    }
        //    if (unlockLvl > petInfo.Level)
        //    {
        //        Lock.gameObject.SetActive(true);
        //        Lvl.gameObject.SetActive(true);
        //        Lvl.text = CommonTools.GetLvlString(unlockLvl);
        //    }
        //    else
        //    {
        //        Lvl.gameObject.SetActive(false);
        //        Lock.gameObject.SetActive(false);
        //        if (petInfo.GemCfgId <= 0)
        //        {
        //            enableLock_AddImage.gameObject.SetActive(true);
        //        }
        //    }
        //    if (!IsSelef)
        //    {
        //        if (petInfo.GemCfgId == 0)
        //        {
        //            Lock.gameObject.SetActive(true);
        //            EquipVoidStoneItem_ButtonEx.enabled = false;
        //            Mask.gameObject.SetActive(true);
        //        }
        //        else
        //        {
        //            EquipVoidStoneItem_ButtonEx.enabled = true;
        //        }
        //    }
        //    else
        //    {
        //        EquipVoidStoneItem_ButtonEx.enabled = true;
        //    }

        //}

        //public void SetInfo(PetInfo petInfo)
        //{
        //    //this.petInfo = petInfo;
        //    //RefreshView();
        //}
    }
}