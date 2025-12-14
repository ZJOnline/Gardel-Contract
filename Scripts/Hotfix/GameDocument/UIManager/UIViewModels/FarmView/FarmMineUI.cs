using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System;

namespace ETHotfix
{
    public class FarmMineUI : UIControllerBase
    {
        [UIFieldInit("MineUI")]
        public CImage MineUI_Image;
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("Text_Name")]
        public UnityEngine.UI.Text Text_Name_Text;
        [UIFieldInit("Text_Name")]
        public UnityEngine.UI.ContentSizeFitter Text_Name_ContentSizeFitter;
        [UIFieldInit("Text_Num")]
        public UnityEngine.UI.Text Text_Num_Text;
        [UIFieldInit("Text_Num")]
        public UnityEngine.UI.ContentSizeFitter Text_Num_ContentSizeFitter;
        [UIFieldInit("Text_Price")]
        public UnityEngine.UI.Text Text_Price_Text;
        [UIFieldInit("Text_Price")]
        public UnityEngine.UI.ContentSizeFitter Text_Price_ContentSizeFitter;
        [UIFieldInit("Image_Hot")]
        public UnityEngine.UI.Image Image_Hot;
        //进度条
        [UIFieldInit("Image_Progress")]
        public CImage Image_Progress_Image;
        [UIFieldInit("Image_Progress")]
        public UnityEngine.UI.Mask Image_Progress_Mask;
        [UIFieldInit("Text_Time")]
        public GameClass.UI.LocalizationText Text_Time;
        //感叹号
        [UIFieldInit("Desc")]
        public CImage Desc_Image;
        [UIFieldInit("Desc")]
        public ButtonEx Desc_ButtonEx;

        FarmMineOneInfo MineInfo;

        protected override void OnAwake()
        {
            if (Desc_ButtonEx)
            {
                Desc_ButtonEx.onClick.Add(() =>
                {
                    FarmTipView.Invoke(FarmTipView.FramTipType.TEXTONLY, Desc_ButtonEx.transform.GetChild(0).position, GameDocument.Instance.StrLib[8937]/*"参考价格: 上周价格/平均价格"*/);
                });
            }
        }

        /// <summary>
        /// 数据处理，如有感叹号 点击里处理类型
        /// </summary>
        public void SetData(FarmMineOneInfo info)
        {
            MineInfo = info;
            UpdateMineInfo();
        }

        /// <summary>
        /// 显示倒计时处理
        /// </summary>
        public void SetData_TimeOut(FarmMineMyInfo info)
        {
            MineInfo = GameDocument.Instance.FarmManager.MineDic[info.Idx];
            UpdateMineInfo();
            //进度条处理
            Text_Time.text = string.Format(GameDocument.Instance.StrLib[3490], GameDocument.Instance.FarmManager.MineConfig.harvesttimemax);
            TimeSpan ts_max = new TimeSpan(GameDocument.Instance.FarmManager.MineConfig.harvesttimemax, 0, 0);
            TimeSpan ts_currentUse = CommonTools.ServerTime - CommonTools.TimestampToDateTime(info.LastHarvestTime);
            var progress = Convert.ToSingle(ts_currentUse.TotalSeconds / ts_max.TotalSeconds);
            Image_Progress_Image.fillAmount = Mathf.Clamp01(progress);
        }

        private void UpdateMineInfo()
        {
            FarmMineAward config = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineAward>()["id"][MineInfo.BaseProduceId];
            MineUI_Image.SetSprite(CommonTools.Farm_QualityBorder(config.quality));
            Icon.SetSprite(CommonTools.Farm_MineIcon(config.quality, config.minetype));
            Text_Name_Text.text = CommonTools.Farm_MineName(config.quality, config.minetype, MineInfo.Idx);
            Text_Num_Text.text = GameDocument.Instance.StrLib[8907] + ": " + MineInfo.Idx;
            if (Image_Hot)
            {
                Image_Hot.gameObject.SetActive(GameDocument.Instance.FarmManager.Hot(MineInfo.OfferPriceNum));
            }

            if (Text_Price_Text)
            {
                if (string.IsNullOrEmpty(MineInfo.PlayerIdx))
                {
                    Text_Price_Text.text = GameDocument.Instance.StrLib[8908] + ": <color=#FFF3E1>" + MineInfo.AveragePrice + "/" + MineInfo.LastPrice + "</color>";
                }
                else
                {
                    Text_Price_Text.text = GameDocument.Instance.StrLib[8909] + ": <color=#FFF3E1>" + MineInfo.GetPrice + "</color>";
                }
            }
        }
    }
}
