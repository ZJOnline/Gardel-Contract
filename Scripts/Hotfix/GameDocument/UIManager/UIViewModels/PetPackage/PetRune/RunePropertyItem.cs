using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.Proto;
using ETHotfix.GameManager;
using UnityEngine.UI;
using Excel;
using System.Linq;
using System.Text;
using ETHotfix.PetUtils;
using ETModel;

namespace ETHotfix
{
    public class RunePropertyItem : UIControllerBase
    {
        [UIFieldInit("lock")]
        public ETHotfix.RuneLockItem lockItem;
        [UIFieldInit("suitProperty")]
        private List<RuneSuitPropertyItem> suitProperty;
        [UIFieldInit("intensifyLv")]
        private Text intensifyLv;
        [UIFieldInit("lv")]
        private Text lv;
        [UIFieldInit("runeName")]
        private Text runeName;
        [UIFieldInit("suitName")]
        public Text suitName;
        [UIFieldInit("suitCount")]
        public Text suitCount;
        [UIFieldInit("runeProperty")]
        ScrollRect scrollRect;
        [UIFieldInit("AdditionalAttributes")]
        UIControlPool AdditionalAttributes;
        [UIFieldInit("lockToggle")]
        public Toggle lockToggle;
        [UIFieldInit("copyBtn")]
        public Button copyBtn;
        [UIFieldInit("QualityItem")]
        SimpleRuneItem qualityItem;
        [UIFieldInit("content")]
        Text content;
        [UIFieldInit("basePropertys")]
        public ETHotfix.UIControlPool basePropertys_UIControlPool;
        [UIFieldInit("totalRating")]
        public GameClass.UI.LocalizationText totalRating;
        [UIFieldInit("EquipPetItem")]
        public ETHotfix.EquipPetItem EquipPetItem_EquipPetItem;

        private RuneManager manager;
        private StrLib strLib;
        List<RuneExPropertyData> runeLockDatas = new List<RuneExPropertyData>();
        List<RuneBasePropertyData> baseRuneDatas = new List<RuneBasePropertyData>();
        private Rune runeInfo;
        private string sendRuneInfo;
        private Vector3 startPos;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
            strLib = GameDocument.Instance.StrLib;
            if (scrollRect != null)
            {
                startPos = scrollRect.content.localPosition;
            }
            lockToggle.onValueChanged.Add(OnLockToggle);
            copyBtn.onClick.Add(OnCopy);
        }
        /// <summary>
        /// 播放属性变化
        /// </summary>
        public void PlayPropertyEffect(List<int> indexs)
        {
            if (indexs != null)
            {
                foreach (int index in indexs)
                {
                    var runeLock = AdditionalAttributes.GetItemByIndex<RuneLockItem>(index);
                    if (runeLock != null)
                    {
                        runeLock.PlayEffect();
                    }
                    else
                    {
                        Debug.LogError("PlayPropertyEffect Error : index was out of range");
                    }
                }
            }
        }

        private void OnCopy()
        {
            GameDocument.Instance.ChatManager.SetCopy(1, runeInfo.GetRuneNameCopyStr(), manager.PetRuneBaseFindId(runeInfo.RuneBookId).runerarity.GetQualityColorStr(), sendRuneInfo);
            TipsView.ShowTipsView(strLib[922]);
        }

        private void OnLockToggle(bool arg0)
        {
            manager.PetRuneLock(runeInfo.Id, arg0 ? 1 : 0);
        }
        private void OnLockChange(int obj)
        {
            lockToggle.isOn = obj == 1;
        }
        protected override void OnShow()
        {
            PropertyInit();
            manager.PetRuneLockChange += OnLockChange;
        }

        protected override void OnHide()
        {
            manager.PetRuneLockChange -= OnLockChange;
        }

        private void SetBaseProperties(ETHotfix.Proto.Rune rune)
        {
            if (basePropertys_UIControlPool != null)
            {
                baseRuneDatas.Clear();
                int baseAddtion = rune.GetBlessBasePermillageAddition();

                for (int i = 0; i < rune.RuneBaseProperty.Property.count; i++)
                {
                    baseRuneDatas.Add(new RuneBasePropertyData(rune, i, baseAddtion));
                }
                basePropertys_UIControlPool.UpdateList<RuneBasePropertyData, RuneBasePropertyItem>(baseRuneDatas);
            }
        }

        public void LoadPackageRuneInfo(ETHotfix.Proto.Rune rune, int realLvl, List<Proto.Rune> runeSave = null)
        {
            if (rune == null)
            {
                Debug.Log("rune is null");
                return;
            }
            if (rune.RuneBaseProperty == null)
            {
                Debug.Log("rune.RuneBaseProperty  is null");
                return;
            }
            if (rune.RuneBaseProperty.Property == null)
            {
                Debug.Log("rune.RuneBaseProperty.Property  is null");
                return;
            }
            SetBaseProperties(rune);

            var runeProperty = manager.PetRuneBaseFindId(rune.RuneBookId);
            if (runeProperty != null)
            {
                runeName.text = strLib[runeProperty.runename].SetPetNameByQuality(runeProperty.runerarity);
                qualityItem.SetRuneData(rune);
            }
            RuneData(rune, realLvl, runeSave);
        }




        /// <summary>
        /// 给界面赋值
        /// </summary>
        /// <param name="rune"></param>
        private void RuneData(ETHotfix.Proto.Rune rune, int realLvl, List<Proto.Rune> runeSave)
        {
            SetRuneInfo(rune, realLvl);
            int suitCount = 0;
            if (runeSave != null)
            {
                for (int i = 0; i < runeSave.Count; i++)
                {
                    if (manager.PetRuneBaseFindId(runeSave[i].RuneBookId).runesuit == manager.PetRuneBaseFindId(rune.RuneBookId).runesuit && runeSave[i].Id != rune.Id)
                    {
                        suitCount++;
                    }
                }
            }
            SetSuitInfo(rune, suitCount);
            // number.text = rune.RuneLvl.ToString();
        }


        private void SetExProperty(ETHotfix.Proto.Rune rune, int realLvl)
        {
            runeLockDatas.Clear();

            if (rune.RuneExProperty != null)
            {
                if (rune.RuneExProperty.Property.Count > 0)
                {
                    for (int i = 0; i < rune.RuneExProperty.Property.Count; i++)
                    {
                        runeLockDatas.Add(new RuneExPropertyData(rune, i));
                    }
                }
            }
            List<int> runeNewProperty = manager.GetRuneNewProperty(runeInfo.RuneBookId);
            foreach (int lvl in runeNewProperty)
            {
                if (realLvl <= lvl)
                {
                    runeLockDatas.Add(new RuneExPropertyData() { lvl = lvl + 1, isLock = true });
                }
            }
            AdditionalAttributes.UpdateList<RuneExPropertyData, RuneLockItem>(runeLockDatas);
        }

        private void SetTotalBlessRating(Rune rune)
        {
            if (totalRating == null)
                return;
            string tip = rune.GetTotalBlessRatingTip();
            if (!string.IsNullOrEmpty(tip))
            {
                totalRating.text = tip;
                totalRating.gameObject.SetActive(true);
            }
            else
            {
                totalRating.gameObject.SetActive(false);
            }
        }
        private void SetRuneInfo(ETHotfix.Proto.Rune rune, int realLvl)
        {
            this.runeInfo = rune;
            SetRuneLvl(rune);
            SetTotalBlessRating(rune);
            sendRuneInfo = rune.ToRuneString();
            lockToggle.isOn = rune.RuneLockStatus == 1;
            SetExProperty(rune, realLvl);
            EquipPetItem_EquipPetItem.SetPetIdx(rune.RunePet);
        }
        StringBuilder stringBuilder = new StringBuilder();
        public void SetSuitInfo(Rune rune, int suitNumber)
        {
            PetRuneProperties runeCfg = manager.PetRuneBaseFindId(rune.RuneBookId);
            PetRuneSuitProperties petRuneSuitProperties = manager.PetRuneSuitById(runeCfg.runesuit);
            int suitSum = suitNumber + 1;
            suitName.text = $"{strLib[914]}:   {strLib[petRuneSuitProperties.suitname]} ({suitSum}/4)";

            //for (int i = 0; i < suitNumber; i++)
            //{
            //    suitProperty[i].SetInfo(i, true, petRuneSuitProperties.suitproperties);

            //}
            //if (suitProperty.Count - suitNumber != 0)
            //{
            //    for (int i = suitNumber; i < suitProperty.Count; i++)
            //    {
            //        suitProperty[i].SetInfo(i, false, petRuneSuitProperties.suitproperties);
            //    }
            //}
            stringBuilder.Clear();
            var buffIds = manager.GetRuneBuffid(runeCfg.runesuit);
            for (int i = 0; i < buffIds.Count; i++)
            {
                List<int> list = buffIds[i];
                BuffDisplayCfg buffDisplay = GameDocument.Instance.ExcelLoader.GetExcelData<BuffDisplayCfg>()["id"][list[1]];
                var str = string.Format(GameDocument.Instance.StrLib[1611], list[0], buffDisplay.GetBuffDesc());
                string colorCode = triggerColorCode;
                if (suitSum >= list[0])
                {
                    colorCode = triggerColorCode;
                }
                else
                {
                    colorCode = nottriggerColorCode;
                }
                str = str.SetColorByForamt(colorCode);
                stringBuilder.AppendLine(str);
            }
            content.text = stringBuilder.ToString();
        }
        const string triggerColorCode = "#07A807";//触发套装属性
        const string nottriggerColorCode = "#6f6f6f";//没有触发套装属性
        public void AnalyticUrl(string url)
        {
            int suitCount = 0;
            Rune rune = url.ToRuneWithSuit((it) =>
            {
                suitCount = it;
            });
            SetUrlRune(rune, suitCount);
        }
        public void SetUrlRune(Rune rune, int suitCount)
        {
            SetBaseProperties(rune);
            var runeProperty = manager.PetRuneBaseFindId(rune.RuneBookId);
            if (runeProperty != null)
            {
                runeName.text = strLib[runeProperty.runename].SetPetNameByQuality(runeProperty.runerarity);
                qualityItem.SetRuneData(rune);
            }
            SetRuneInfo(rune, rune.RuneLvl);
            SetSuitInfo(rune, suitCount);
        }
        public void SetRuneLvl(Rune rune)
        {
            intensifyLv.text = rune.GetRuneLvlUpStr();
            lv.text = rune.GetRuneLvlStrWithMax();
        }
        private void PropertyInit()
        {
            if (scrollRect != null)
            {
                scrollRect.content.localPosition = startPos;
            }
            for (int i = 0; i < suitProperty.Count; i++)
            {
                suitProperty[i].Hide();
                //suitProperty[i].addNumber.text = string.Empty;
            }
        }


    }
}