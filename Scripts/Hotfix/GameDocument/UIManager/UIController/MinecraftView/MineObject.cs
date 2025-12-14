using ETHotfix.GameManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using Excel;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class MineObject : UIControllerBase, IUIUpdator
    {
        static readonly Color COLOR_BARREN = ((uint)0xff481cff).HexToColor();
        static readonly Color COLOR_OWNEN = ((uint)0x58ff24ff).HexToColor();
        static readonly Color COLOR_OTHER = ((uint)0xffffffff).HexToColor();

        [UIFieldInit("MineImage")]
        public Image MineImage;
        [UIFieldInit("nameTxt")]
        public Text NameText;
        [UIFieldInit("StateTxt")]
        public Text StateText;
        [UIFieldInit("CountDownTxt")]
        public Text StateTime;
        [UIFieldInit("Progress")]
        public Slider StateProgress;
        [UIFieldInit("TipEffectNode")]
        public Transform TipEffectNode;
        [UIFieldInit("ClickButton")]
        public Button ClickButton;
        [UIFieldInit("OwnerName")]
        public Text OwnerName;
        [UIFieldInit("CountDownNode")]
        public GameObject CountDownNode;
        [UIFieldInit("MineEffectNode")]
        public Transform MineEffectNode;
        [UIFieldInit("ProductIcon")]
        public Image ProductIcon;
        [UIFieldInit("ChangeConfigRemainTimeNode")]
        public GameObject ChangeConfigRemainTimeNode;
        [UIFieldInit("changeConfigtime")]
        public Text ChangeConfigtime;
        [UIFieldInit("PetFormHPBar")]
        public Slider FormHPBar;
        [UIFieldInit("TitleIdentifyControl")]
        public ETHotfix.TitleIdentifyControl TitleIdentifyControl_TitleIdentifyControl;

        public Mine DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickButton.onClick.Add(OnClickMine);
        }

        protected override void OnDispose()
        {
            if (DataContext != null)
                DataContext.OnMineDataChanged -= UpdateUI;
            DataContext = null;
        }

        public void SetData(Mine dataContext)
        {
            if (DataContext != null)
                DataContext.OnMineDataChanged -= UpdateUI;

            DataContext = dataContext;

            if (DataContext != null)
                DataContext.OnMineDataChanged += UpdateUI;

            lastStateTimeCache = -1;
            lastRemainChangeConfigTimeCache = -1;

            UpdateUI();
        }

        public void OnUpdate()
        {
            UpdateStateTime();
            UpdateChangeConfigRemainTime();
        }

        private void UpdateUI()
        {
            if (DataContext == null) return;

            SetMineImage();
            SetMineName();
            SetStateText();
            UpdateStateTime();
            SetMineEffect();
            SetMineFormHP();
            if (OwnerName != null)
            {
                if (string.IsNullOrWhiteSpace(DataContext.OwnerName))
                {
                    OwnerName.text = GameDocument.Instance.StrLib[2293];
                }
                else
                {
                    OwnerName.text = DataContext.OwnerName;
                }
            }
            if (DataContext.State == EnumMineState.EmsInitial)
            {
                TitleIdentifyControl_TitleIdentifyControl.SetTitle(0);
            }
            else
            {
                TitleIdentifyControl_TitleIdentifyControl.SetTitle(DataContext.PlayerTitleId);
            }

            if (DataContext.RewardOptions.Count > 0)
            {
                ProductIcon?.gameObject.SetActive(true);
                ProductIcon?.SetSprite(DataContext.RewardOptions[0].Icon);
            }
            else
                ProductIcon?.gameObject.SetActive(false);
        }

        private void SetMineFormHP()
        {
            if (FormHPBar == null) return;

            if (DataContext.State == EnumMineState.EmsProducting ||
                DataContext.State == EnumMineState.EmsUnderAttack ||
                DataContext.State == EnumMineState.EmsChallenging
                )
            {
                FormHPBar.gameObject.SetActive(true);
                FormHPBar.value = DataContext.MinePetFormHPTotalPer;
            }
            else
            {
                FormHPBar.gameObject.SetActive(false);
            }
        }

        private string lastEffectName;
        private UIEffectObject mineEffect;
        private void SetMineEffect()
        {
            if (MineEffectNode == null) return;

            var effectName = CommonTools.GetMineEffect(DataContext.Quality, DataContext.Level);
            if (effectName == lastEffectName) return;

            if (mineEffect != null)
            {
                ReleaseUIEffect(mineEffect);
                mineEffect = null;
            }

            if (effectName != null)
            {
                lastEffectName = effectName;
                mineEffect = CreateUIEffect(lastEffectName, MineEffectNode);
            }
        }

        private int lastStateTimeCache = -1;
        private int lastRemainChangeConfigTimeCache = -1;
        private UIEffectObject battleEffect;
        private UIEffectObject producingEffect;

        private void UpdateStateTime()
        {
            if (DataContext != null)
            {
                int second = (int)DataContext.RemainMineTime;
                if (lastStateTimeCache != second)
                {
                    var ts = new TimeSpan(0, 0, second);
                    StateTime.text = string.Format("{0:00}:{1:00}", (int)ts.Minutes, ts.Seconds);
                    StateProgress.value = DataContext.RemainMineTime / DataContext.ExploitTotalTime;
                }
            }
        }

        private void UpdateChangeConfigRemainTime()
        {
            if (DataContext != null && ChangeConfigtime != null)
            {
                int second = (int)DataContext.RemainChangeConfigTime;
                if (lastRemainChangeConfigTimeCache != second)
                {
                    var ts = new TimeSpan(0, 0, second);
                    ChangeConfigtime.text = string.Format("{0:00}:{1:00}", (int)ts.Minutes, ts.Seconds);
                }
            }
        }

        private void SetStateText()
        {
            if (TipEffectNode != null)
                TipEffectNode.gameObject.SetActive(false);

            if (DataContext.State == Proto.EnumMineState.EmsInitial)
            {
                StateText.text = string.Empty;
                StateText.color = COLOR_BARREN;
            }
            else if (DataContext.State == Proto.EnumMineState.EmsProducting ||
                DataContext.State == Proto.EnumMineState.EmsUnderAttack ||
                DataContext.State == Proto.EnumMineState.EmsChallenging)
            {
                StateText.text = DataContext.OwnerName;
                StateText.color = DataContext.IsSelfOwned ? COLOR_OWNEN : COLOR_OTHER;
                StateTime.color = StateText.color;

                if (TipEffectNode != null)
                {
                    TipEffectNode.gameObject.SetActive(true);

                    if (DataContext.State == Proto.EnumMineState.EmsProducting)
                    {
                        if (battleEffect != null)
                        {
                            ReleaseUIEffect(battleEffect);
                            battleEffect = null;
                        }

                        if (producingEffect == null)
                            producingEffect = CreateUIEffect(UIEffectloader.ui_gwrq_chutou_01, TipEffectNode);
                    }
                    else
                    {
                        if (producingEffect != null)
                        {
                            ReleaseUIEffect(producingEffect);
                            producingEffect = null;
                        }
                        if (battleEffect == null)
                            battleEffect = CreateUIEffect(UIEffectloader.ui_gwrq_jiaoji_01, TipEffectNode);
                    }
                }
            }

            CountDownNode.SetActive(
                DataContext.State == Proto.EnumMineState.EmsProducting ||
                DataContext.State == Proto.EnumMineState.EmsUnderAttack ||
                 DataContext.State == Proto.EnumMineState.EmsChallenging
                );

            if (ChangeConfigRemainTimeNode != null)
            {
                ChangeConfigRemainTimeNode.SetActive(
                    DataContext.State == EnumMineState.EmsInitial && DataContext.RemainChangeConfigTime <= 60
                    );
            }
        }

        private void OnClickMine()
        {
            if (DataContext == null) return;

            if (DataContext.IsSelfOwned)
            {
                GameDocument.Instance.UIManager.ShowUI<MineOccupyView>().SetupData(DataContext);
            }
            else
            {
                if (DataContext.State == Proto.EnumMineState.EmsInitial ||
                    DataContext.State == Proto.EnumMineState.EmsProducting
                    )
                {
                    if (GameDocument.Instance.MinecraftManager.HasIdleTeams)
                        GameDocument.Instance.UIManager.ShowUI<MineOccupyView>().SetupData(DataContext);
                    else if (GameDocument.Instance.MinecraftManager.HasNoneConfigTeam)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[2186]);
                        AudioManager.PlaySound(7);
                    }
                    else
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[2108]);
                }
            }
        }

        public static string GetMineName(Mine mine)
        {
            var strLib = GameDocument.Instance.StrLib;
            string LevelName = GetMineLevelName(mine.Level);
            string qualityName = GetMineQualityName(mine.Quality);
            return string.Format(strLib[2104], qualityName, LevelName, mine.ID);
        }

        public static string GetMineName(MineBaseConfig config, string id)
        {
            var strLib = GameDocument.Instance.StrLib;
            string LevelName = GetMineLevelName((EnumMineLevel)config.level);
            string qualityName = GetMineQualityName((EnumMineQuality)config.quality);
            return string.Format(strLib[2104], qualityName, LevelName, id);
        }

        private void SetMineName()
        {
            if (DataContext != null)
            {
                NameText.text = GetMineName(DataContext);
            }

        }

        public static string GetMineLevelName(Proto.EnumMineLevel LevelType)
        {
            var strLib = GameDocument.Instance.StrLib;
            switch (LevelType)
            {
                case Proto.EnumMineLevel.EmlHigh:
                    return strLib[2103];
                case Proto.EnumMineLevel.EmlMiddle:
                    return strLib[2102];
                case Proto.EnumMineLevel.EmlLow:
                    return strLib[2101];
                default:
                    return "????";
            }
        }

        public static string GetMineQualityName(Proto.EnumMineQuality qualityType)
        {
            var strLib = GameDocument.Instance.StrLib;
            switch (qualityType)
            {
                case Proto.EnumMineQuality.EmqRich:
                    return strLib[2120];
                case Proto.EnumMineQuality.EmqNormal:
                    return strLib[2119];
                case Proto.EnumMineQuality.EmqPoor:
                    return strLib[2118];
                default:
                    return "????";
            }
        }

        public static string GetMineQualityBorder(Proto.EnumMineQuality qualityType)
        {
            switch (qualityType)
            {
                case Proto.EnumMineQuality.EmqPoor:
                    return UISpriteLoader.Item._common_di_kapai_lv;
                case Proto.EnumMineQuality.EmqNormal:
                    return UISpriteLoader.Item._common_di_kapai_zi;
                case Proto.EnumMineQuality.EmqRich:
                    return UISpriteLoader.Item._common_di_kapai_hong;
                default:
                    return "????";
            }
        }

        private void SetMineImage()
        {
            if (DataContext == null) return;

            MineImage.SetMineIcon(DataContext);
        }
    }
}
