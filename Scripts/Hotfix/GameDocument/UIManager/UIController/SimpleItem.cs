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
    public partial class SimpleItem : UIControllerBase, ViewItem
    {
        [UIFieldInit("QualityItem")]
        QualityItem QualityItem;
        [UIFieldInit("Num")]
        Text Num;
        [UIFieldInit("ItemNumImage")]
        Image ItemNumImage;
        [UIFieldInit("tip")]
        Text tip;
        [UIFieldInit("tipBg")]
        GameObject tipBg;
        [UIFieldInit("AvatarBorderExpireNode")]
        public UnityEngine.UI.Image AvatarBorderExpireNode;
        [UIFieldInit("LayerBg")]
        public CImage LayerBg;
        [UIFieldInit("layer")]
        public GameClass.UI.LocalizationText layer_LocalizationText;
        [UIFieldInit("layer")]
        public UnityEngine.UI.Outline layer_Outline;

        public GameObject GameObject => gameObject;

        public bool IsShowNumber { get; set; }

        public void SetInfo(RewardView view)
        {
            SetNumber(view.Num);
            tipBg.SetActive(false);
            bool isUseCor = false;
            AvatarBorderExpireNode.gameObject.SetActive(false);
            LayerBg.gameObject.SetActive(false);
            if (view.Type == RewardTypeEnum.RteItem)
            {
                var config = GameDocument.Instance.BagManager.GetBagItemConfigById(view.Id);
                if (config != null)
                {
                    isUseCor = config.isusecorner;
                    if (config.desc_time > 0)
                    {
                        tipBg.SetActive(true);
                        tip.text = GameDocument.Instance.StrLib[config.desc_time];
                    }
                    if (config.layer > 0)
                    {
                        LayerBg.gameObject.SetActive(true);
                        layer_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[6633], config.layer);
                    }
                }
                if (config == null)
                {
                    Debug.Log($"Item表未找到{view.Id}");
                }
            }
            else if (view.Type == RewardTypeEnum.RteAvatarBorder)
            {
                var config = GameDocument.Instance.PlayerManager.FindheadBorderConfig(view.Id);
                AvatarBorderExpireNode.gameObject.SetActive(config != null && config.expiretime != -1);
            }
            else if (view.Type == RewardTypeEnum.RteNewTitleSystem)
            {
                SetNumber(0);//隐藏数字显示
                var config = GameDocument.Instance.ExcelLoader.GetExcelData<NewTitleSytemConfig>()["id"][view.Id];
                AvatarBorderExpireNode.gameObject.SetActive(config != null && config.limittime > 0);
                
            }
            QualityItem.SetInfo(view.Icon, view.Quality, isUseCor);
        }
        public void SetNumber(long number)
        {
            if (!IsShowNumber)
            {
                ItemNumImage.gameObject.SetActive(false);
                return;
            }
            if (number < 0 && (number != -1))
                Debug.Log("溢出");
            Num.text = number == -1 ? "???" : number.ToKMString();
            Num.gameObject.SetActive(number != 0);
            ItemNumImage.gameObject.SetActive(number != 0);
        }
        public void SetUIGray()
        {
            QualityItem.SetUIGray();
        }

        public void Recovery()
        {
            QualityItem.Recovery();
        }

        public void SetInfo(object data)
        {
            SetInfo((RewardView)data);
        }
        public void SetShowRarity(bool isShow)
        {
            QualityItem.SetShowRarity(isShow);
        }
    }
}