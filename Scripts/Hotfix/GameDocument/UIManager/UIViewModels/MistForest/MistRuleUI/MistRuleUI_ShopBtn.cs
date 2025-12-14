using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;

namespace ETHotfix
{
    public class MistRuleUI_ShopBtn : UIControllerBase, IUIUpdator, IMistRuleUI
    {
        [UIFieldInit("OpenShopBtn")]
        public Button OpenShopBtn;
        [UIFieldInit("shopCellClickRegion")]
        public Button ShopCellClickRegion;

        PlayerUnit LocalPlayer => GameDocument.Instance.MistBattleManager.MistEnv?.LocalPlayer;

        protected override void OnAwake()
        {
            OpenShopBtn.onClick.Add(OnOpenShopBtnClicked);
            ShopCellClickRegion.onClick.Add(OnOpenShopBtnClicked);
        }

        private void OnOpenShopBtnClicked()
        {
            if (LocalPlayer == null) return;
            if (LocalPlayer.ItemBag.OpenableShop == null) return;

            GameDocument.Instance.UIManager.ShowUI<MistItemShopView>().SetShopContent(LocalPlayer.ItemBag.OpenableShop);
        }

        public void OnUpdate()
        {
            UpdateShopState();
        }

        private void UpdateShopState()
        {
            var localPlayer = LocalPlayer;
            if (localPlayer != null && localPlayer.ItemBag != null)
            {
                if (localPlayer.ItemBag.OpenableShop != null && !OpenShopBtn.gameObject.activeSelf)
                {
                    OpenShopBtn.gameObject.SetActive(true);
                    ShopCellClickRegion.gameObject.SetActive(true);
                }
                else if (localPlayer.ItemBag.OpenableShop == null && OpenShopBtn.gameObject.activeSelf)
                {
                    OpenShopBtn.gameObject.SetActive(false);
                    ShopCellClickRegion.gameObject.SetActive(false);
                    var shopView = GameDocument.Instance.UIManager.GetUIViewModel<MistItemShopView>();
                    if (shopView != null) shopView.Hide();
                }

                if (OpenShopBtn.gameObject.activeSelf && localPlayer.ItemBag.OpenableShop != null)
                {
                    var worldCamera = MistBattleEnvironment.MistCamera;
                    var uiCamera = MistBattleEnvironment.UICamera;
                    var position = localPlayer.ItemBag.OpenableShop.UnityPosition + Vector2.one / 2f;
                    Vector2 world2ScreenPos = worldCamera.WorldToScreenPoint(position);
                    Vector2 uiPos = new Vector2();
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(ShopCellClickRegion.transform.parent as RectTransform, world2ScreenPos, uiCamera, out uiPos);
                    ShopCellClickRegion.transform.localPosition = uiPos;
                }
            }
        }

        public void Refresh()
        {
            if (GameDocument.Instance.MistBattleManager.MistEnv == null) return;
        }
    }
}
