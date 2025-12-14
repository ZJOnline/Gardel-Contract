using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    [UIViewModel("StoneRiftDetailView", EnumUIType.Window)]
    public partial class StoneRiftDetailView : UIViewModelBase
    {

        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        StoneRiftObjInfo info;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            ButtonLvup_ButtonEx.onClick.Add(OnClick_Lvup);
            ButtonLoad_ButtonEx.onClick.Add(OnClick_Load);
            ButtonGet_ButtonEx.onClick.Add(OnClick_Get);
            ButtonAdd_ButtonEx.onClick.Add(OnClick_AddPet);
            ButtonLock_ButtonEx.onClick.Add(OnClick_UnLock);
        }

        protected override void OnShow()
        {
            manager.action_StoneVo += OnUpdateStoneInfo;
            manager.action_UpdatePet += OnUpdatePet;
        }

        protected override void OnHide()
        {
            manager.action_StoneVo -= OnUpdateStoneInfo;
            manager.action_UpdatePet -= OnUpdatePet;
        }

        public void InitUI(StoneRiftObjInfo _info)
        {
            info = _info;
            ImageIcon.SetSprite(info.Icon);
            TextName.text = info.Name;
            InfoPool_UIControlPool.ReleaseAll();
            if (info.Unlock)
            {
                if (info.FactoryData != null)
                {
                    //自己的矿
                    //Left
                    SRDV_InfoItem item = InfoPool_UIControlPool.GetItem<SRDV_InfoItem>();
                    item.SetData(GameDocument.Instance.StrLib[1001843] + ":"/*"生产效率:"*/, (info.FactoryData.Efficiency / 1000f).ToPercentStr());
                    item = InfoPool_UIControlPool.GetItem<SRDV_InfoItem>();
                    item.SetData(GameDocument.Instance.StrLib[1001844] + ":"/*"储存上限:"*/, info.FactoryData.MaxStore.ToKMString());
                    item = InfoPool_UIControlPool.GetItem<SRDV_InfoItem>();
                    item.SetData(GameDocument.Instance.StrLib[1001845] + ":"/*"已收取:"*/, info.FactoryData.ClaimTime + GameDocument.Instance.StrLib[1001859]);
                    item = InfoPool_UIControlPool.GetItem<SRDV_InfoItem>();
                    item.SetData(GameDocument.Instance.StrLib[1001821] + ":"/*"含矿量:"*/, ((float)info.FactoryData.CurDurable / info.FactoryData.MaxDurable).ToPercentStr());
                    //Right
                    if (string.IsNullOrEmpty(info.FactoryData.PetId))
                    {
                        CommPetItem.gameObject.SetActive(false);
                        TextPetDesc.text = GameDocument.Instance.StrLib[manager.StoneConfig.pettypedesc[0]];
                        TextPetUp.text = "";
                    }
                    else
                    {
                        CommPetItem.SetPet(GameDocument.Instance.PetViewManager.PetDataInfoDic[info.FactoryData.PetId]);
                        CommPetItem.gameObject.SetActive(true);
                        var petinfo = GameDocument.Instance.PetViewManager.PetDataInfoDic[info.FactoryData.PetId];
                        TextPetDesc.text = GameDocument.Instance.StrLib[manager.StoneConfig.pettypedesc[petinfo.PetType]];
                        TextPetUp.text = manager.PetRityGain(petinfo);
                    }
                    RewardView rv = new RewardView(info.FactoryData.Reward[0]);
                    float percent_get = (float)info.FactoryData.CurStore / info.FactoryData.MaxStore;
                    float percent_have = (float)info.FactoryData.CurDurable / info.FactoryData.MaxDurable;
                    ImageIconGet.SetSprite(rv.Icon);
                    SliderGet.value = percent_get;
                    TextPercentGet_LocalizationTextEx.text = percent_get.ToPercentStr();
                    ImageIconHave.SetSprite(rv.Icon);
                    SliderHave.value = percent_have;
                    Fill.SetSprite(manager.SliderSprite_Fill(percent_have));
                    Handle.SetSprite(manager.SliderSprite_Handle(percent_have));
                    TextPercentHave_LocalizationTextEx.text = percent_have.ToPercentStr();
                }
                else
                {
                    Debug.LogError("自己的矿数据为空");
                }
                //按钮处理
                StoneMineLevel lvcfg = GameDocument.Instance.ExcelLoader.GetExcelData<StoneMineLevel>()["level"][info.Level + 1];
                ButtonLvup_ButtonEx.gameObject.SetActive(lvcfg != null && info.config.type != 2);
                ButtonLoad_ButtonEx.gameObject.SetActive(info.config.type != 2);
                ButtonGet_ButtonEx.gameObject.SetActive(true);
                ButtonMax_ButtonEx.gameObject.SetActive(!(lvcfg != null && info.config.type != 2));
                ButtonLock_ButtonEx.gameObject.SetActive(false);
            }
            else
            {
                //Left
                SRDV_InfoItem item = InfoPool_UIControlPool.GetItem<SRDV_InfoItem>();
                item.SetData(GameDocument.Instance.StrLib[1001843] + ":"/*"生产效率:"*/, 0f.ToPercentStr());
                item = InfoPool_UIControlPool.GetItem<SRDV_InfoItem>();
                item.SetData(GameDocument.Instance.StrLib[1001844] + ":"/*"储存上限:"*/, "0");
                item = InfoPool_UIControlPool.GetItem<SRDV_InfoItem>();
                item.SetData(GameDocument.Instance.StrLib[1001845] + ":"/*"已收取:"*/, 0 + GameDocument.Instance.StrLib[1001859]);
                item = InfoPool_UIControlPool.GetItem<SRDV_InfoItem>();
                item.SetData(GameDocument.Instance.StrLib[1001821] + ":"/*"含矿量:"*/, 0f.ToPercentStr());
                //Right
                CommPetItem.gameObject.SetActive(false);
                TextPetDesc.text = GameDocument.Instance.StrLib[manager.StoneConfig.pettypedesc[0]];
                TextPetUp.text = "";
                RewardView rv = new RewardView(info.config.output[0]);
                ImageIconGet.SetSprite(rv.Icon);
                SliderGet.value = 0;
                TextPercentGet_LocalizationTextEx.text = 0f.ToPercentStr();
                ImageIconHave.SetSprite(rv.Icon);
                SliderHave.value = 0;
                Fill.SetSprite(manager.SliderSprite_Fill(0));
                Handle.SetSprite(manager.SliderSprite_Handle(0));
                TextPercentHave_LocalizationTextEx.text = 0f.ToPercentStr();
                //按钮
                ButtonLvup_ButtonEx.gameObject.SetActive(false);
                ButtonLoad_ButtonEx.gameObject.SetActive(false);
                ButtonGet_ButtonEx.gameObject.SetActive(false);
                ButtonMax_ButtonEx.gameObject.SetActive(false);
                ButtonLock_ButtonEx.gameObject.SetActive(true);
                TextLock.text = GameDocument.Instance.StrLib[info.config.unlockdesc];
                if (info.config.unlockcondition == -1)
                {
                    RewardView consume = new RewardView(info.config.unlockconsume);
                    Debug.Log(ResUtil.GetCurResNumber(consume) >= consume.Num);
                    ButtonLock_ButtonEx.interactable = ResUtil.GetCurResNumber(consume) >= consume.Num;
                }
                else
                {
                    ButtonLock_ButtonEx.interactable = false;
                }
            }
        }

        private void OnClick_Lvup()
        {
            GameDocument.Instance.UIManager.ShowUI<StoneRiftLevelupView>().Init(info);
        }

        private async void OnClick_Load()
        {
            var cfg = GameDocument.Instance.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_StoneRiftLevel>()["level"][info.Level];
            if (cfg != null)
            {
                RewardView rv = new RewardView(cfg.recoveryconsume);
                MessageBox.Invoke(GameDocument.Instance.StrLib[1001822], string.Format("是否消耗{0}个{1}提升效率?", rv.Num, rv.Name),
                    MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, async (flag) =>
                {
                    if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        if (ResUtil.GetCurResNumber(rv) < rv.Num)
                        {
                            TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[970], rv.Name));
                        }
                        else
                        {
                            var b = await manager.Send_CS_RecoveryStoneFactory(info.Id);
                            if (b)
                            {

                            }
                        }
                    }
                });
            }
            else
            {
                Debug.LogError($"读取配置为空{info.Level}");
            }
        }

        private async void OnClick_Get()
        {
            var list = await manager.Send_CS_QueryStoneRiftCanClaimReward(info.Id);
            if (list != null)
            {
                if (list.Count == 0)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1001846]/*"当前无任何可收取资源"*/);
                }
                else
                {
                    //GameDocument.Instance.UIManager.ShowUI<StoneRiftOneKeyView>().Init(list, OnSureGet);
                    OnSureGet();
                }
            }
        }

        private void OnSureGet()
        {
            manager.Send_CS_ClaimOneStone(info.Id);
        }

        private void OnClick_AddPet()
        {
            Debug.Log("OnClick_AddPet");
            if (info.Level < manager.StoneConfig.defendpetneedriftlv)
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[1001847]/*"需要矿石达到{0}级才可进行魔灵驻守"*/, manager.StoneConfig.defendpetneedriftlv));
                return;
            }
            GameDocument.Instance.UIManager.ShowUI<StoneRiftPetView>().Init(info.FactoryData.PetId, OnChoosePet);
        }

        private void OnChoosePet(PetInfo petinfo)
        {
            GameDocument.Instance.StoneRiftManager.Send_CS_StoneRiftDefendPet(petinfo, info.Id);
        }

        private void OnUpdateStoneInfo(StoneRiftObjInfo stonevo)
        {
            if (info == null || info?.Id == stonevo.Id)
            {
                InitUI(stonevo);
            }
        }

        private void OnUpdatePet(StoneRiftObjInfo stonevo)
        {
            if (info == null || info?.Id == stonevo.Id)
            {
                InitUI(stonevo);
            }
        }

        private void OnClick_UnLock()
        {
            if (info.config.type == 2)
            {
                RewardView rv = new RewardView(info.config.unlockconsume);
                //询问是否购买解锁
                MessageBox.Invoke(GameDocument.Instance.StrLib[1001850]/*"矿石解锁"*/, string.Format(GameDocument.Instance.StrLib[1001851]/*"是否花费{0}{1}解锁该矿石"*/, rv.Num, rv.Name), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL,
                    async (flag) =>
                    {
                        if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            long selfnum = ResUtil.GetCurResNumber(rv);
                            if (selfnum < rv.Num)
                            {
                                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[4118], rv.Name));
                                return;
                            }
                            var b = await GameDocument.Instance.StoneRiftManager.Send_CS_UnlockStoneFactory(info.Id);
                            if (b)
                            {
                                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1001852]/*"已成功解锁"*/ + info.Name);
                            }
                        }
                    });
            }
        }
    }
}
