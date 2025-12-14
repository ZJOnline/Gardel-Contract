using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class FarmMineObject : UIControllerBase
    {
        [UIFieldInit("FarmMineObject")]
        public CImage FarmMineObject_Image;
        [UIFieldInit("FarmMineObject")]
        public ButtonEx FarmMineObject_ButtonEx;
        [UIFieldInit("nameTxt")]
        public UnityEngine.UI.Text nameTxt;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.Text PlayerName_Text;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.Outline PlayerName_Outline;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.ContentSizeFitter PlayerName_ContentSizeFitter;
        [UIFieldInit("MineEffectNode")]
        public UnityEngine.GameObject MineEffectNode;
        [UIFieldInit("Button_Steal")]
        public CImage Button_Steal_Image;
        [UIFieldInit("Button_Steal")]
        public ButtonEx Button_Steal_ButtonEx;
        [UIFieldInit("MineTitle")]
        public UnityEngine.UI.Text MineTitle;
        [UIFieldInit("Image_Icon")]
        public CImage Image_Icon;

        FarmManager manager => GameDocument.Instance.FarmManager;
        public FarmMineOneInfo MineInfo { get; private set; }

        protected override void OnAwake()
        {
            FarmMineObject_ButtonEx.onClick.Add(OnClick_Mine);
            Button_Steal_ButtonEx.onClick.Add(OnClick_Steal);
        }

        protected override void OnShow()
        {
            manager.action_Steals += UpdateSteal;
        }

        public void SetData(FarmMineOneInfo info)
        {
            MineInfo = info;
            UpdateMine();
        }

        public void UpdateMine()
        {
            FarmMineAward config = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineAward>()["id"][MineInfo.BaseProduceId];
            Image_Icon.SetSprite(new RewardView(config.reward).Icon);
            FarmMineObject_Image.SetSprite(CommonTools.Farm_MineIcon(config.quality, config.minetype));
            nameTxt.text = CommonTools.Farm_MineName(config.quality, config.minetype, MineInfo.Idx);
            PlayerName_Text.text = MineInfo.PlayerName;
            Button_Steal_ButtonEx.gameObject.SetActive(manager.CanSteal(MineInfo.Idx));
            if (MineInfo.TitleId == 0)
            {
                MineTitle.gameObject.SetActive(false);
            }
            else
            {
                NewTitleSytemConfig titleconfig = GameDocument.Instance.ExcelLoader.GetExcelData<NewTitleSytemConfig>()["id"][MineInfo.TitleId];
                MineTitle.text = GameDocument.Instance.StrLib[titleconfig.name];
                MineTitle.gameObject.SetActive(true);
            }
            SetMineEffect(config);
        }

        private string lastEffectName;
        private UIEffectObject mineEffect;
        private void SetMineEffect(FarmMineAward config)
        {
            if (MineEffectNode == null) return;

            var effectName = CommonTools.Farm_MineEffect(config.quality, config.minetype);
            if (effectName == lastEffectName) return;

            if (mineEffect != null)
            {
                ReleaseUIEffect(mineEffect);
                mineEffect = null;
            }

            if (effectName != null)
            {
                lastEffectName = effectName;
                mineEffect = CreateUIEffect(lastEffectName, MineEffectNode.transform);
            }
        }

        private void UpdateSteal()
        {
            Button_Steal_ButtonEx.gameObject.SetActive(manager.CanSteal(MineInfo.Idx));
        }

        private async void OnClick_Mine()
        {
            Debug.Log($"点击矿 {MineInfo.Idx }     这里手动刷新一下矿的数据");
            var b = await manager.Send_CS_FarmMineRefOneInfo(MineInfo.Idx);
            if (b)
            {
                MineInfo = manager.MineDic[MineInfo.Idx];
            }
            if (MineInfo.Idx == manager.MyMineInfo.Idx)
            {
                GameDocument.Instance.UIManager.ShowUI<FarmOwnView>();
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<FarmMineDetaillView>().SetData(MineInfo);
            }
        }

        private async void OnClick_Steal()
        {
            if(manager.MyMineInfo.StealCountSurplus > 0)
            {
                _ = await manager.Send_CS_FarmMineSteal(MineInfo.Idx);
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[8915]);
            }
        }

        protected override void OnHide()
        {
            manager.action_Steals -= UpdateSteal;
        }
    }
}
