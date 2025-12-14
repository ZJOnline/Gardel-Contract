using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using System.Linq;
using Excel;
using ETHotfix.PetUtils;
using ETHotfix.Proto;
using System;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    /// <summary>
    /// 符文装备操作item
    /// </summary>
    public class RuneCenterItem : UIControllerBase, IPetCenterComp, IHeedCallUI
    {
        [UIFieldInit("effects")]
        public List<GameObject> effects;
        [UIFieldInit("commonEffect")]
        public GameObject commonEffect;
        [UIFieldInit("dischargeBtn")]
        public ButtonEx dischargeBtn_Button;
        [UIFieldInit("dischargeBtn")]
        public Image discharge;
        [UIFieldInit("PetPropertiesView")]
        public PetPropertiesView petPropertiesView;
        [UIFieldInit("propertyScroll")]
        public ScrollRect propertyScroll;
        [UIFieldInit("Dropdown")]
        private DropBtn dropdown;
        [UIFieldInit("oneKeyEquip")]
        private ButtonEx oneKeyEquip;
        [UIFieldInit("equipRunes")]
        private List<EquipRune> equipRunes;
        [UIFieldInit("comRedPoints")]
        public List<RedPoint> comRedPoints;
        [UIFieldInit("EquipVoidStoneItem")]
        EquipVoidStoneItem EquipVoidStoneItem_EquipVoidStoneItem;
        [UIFieldInit("lookcomRedPoint")]
        public List<RedPoint> lookcomRedPoint;

        private RuneManager runeManager;
        private PetViewManager petManager;

        private List<ETHotfix.Proto.Rune> runesSave;
        private string petid => petCommonData.insId;

        PetCommonData petCommonData;
        private List<int> sortProperties;
        private List<PetProperty> showProperties = new List<PetProperty>();

        private Vector3 startPos;
        List<string> optionDatas = new List<string>();
        WaitForSeconds waitForSeconds;

        protected override void OnAwake()
        {
            runeManager = GameDocument.Instance.RuneManager;
            petManager = GameDocument.Instance.PetViewManager;
            runesSave = new List<Proto.Rune>();

            foreach (EquipRune equipRune in equipRunes)
            {
                equipRune.equipAction = LoadRunePackage;
                equipRune.ClickRuneItem = SendRuneData;
            }
            //一键卸下
            dischargeBtn_Button.onClick.Add(() =>
            {
                if (runesSave.Count > 0)
                {
                    runeManager.PetRuneDischarge(runesSave, petid);
                }
            });
            sortProperties = GameDocument.Instance.GameConfig.runeallproperies;
            foreach (var it in sortProperties)
            {
                showProperties.Add((PetProperty)it);
            }
            petPropertiesView.SetShow(showProperties);
            for (int i = 0; i < RuneManager.oneKeyRuneMax; i++)
            {
                optionDatas.Add(GameDocument.Instance.StrLib[1027 + i]);
            }

            dropdown.OnClickItem += Dropdown_OnClickItem;
            oneKeyEquip.onClick.Add(OnOneKeyEquipment);
            startPos = propertyScroll.content.localPosition;

            for (int i = 0; i < equipRunes.Count; i++)
            {
                equipRunes[i].Init(i + 1);
            }

        }
        int dropIndex = 0;
        private void Dropdown_OnClickItem(DropBtnItem sender)
        {
            dropIndex = sender.Index;
            runeManager.PetEquipType(petid, dropIndex);
        }

        //List<Rune> recommendedRunes = new List<Rune>();




        /// <summary>
        /// 一件装备
        /// </summary>
        void OnOneKeyEquipment()
        {
            List<PetRuneInfo> petRuneInfos = runeManager.PetRuneInfo.Where((it) => runesSave.FirstOrDefault((s) => it.rune.Id == s.Id) != null).ToList();
            if (string.IsNullOrEmpty(petid))
                return;
            var pet = petManager.FindPetInfoByIdx(petid).petProto;
            //Debug.Log("selfRune==>>");
            //foreach (var it in petRuneInfos)
            //{
            //    Debug.Log(it.rune.Id + ":  type:" + it.petRuneConfig.runetype + "     " + it.GetSortPetRuneweight(pet.OneKeyEquipType));
            //}
            List<Rune> recommendedRunes = PetTools.GetOneKeyEquipment(dropIndex, petid);
            //Debug.Log("recommendedRunes==>>");
            //foreach (var it in recommendedRunes)
            //{
            //    var sortPetRuneweight = GameDocument.Instance.PetViewManager.PetRuneInfo.FirstOrDefault((s) => s.rune.Id == it.Id);
            //    Debug.Log(it.Id + ":  type:" + sortPetRuneweight.petRuneConfig.runetype + "     " + sortPetRuneweight.GetSortPetRuneweight(pet.OneKeyEquipType));
            //}
            List<string> ids = new List<string>();
            if (recommendedRunes.Count > 0)
            {
                ids = recommendedRunes.Where((it) => it.RunePet != petid).Select((it) => it.Id).ToList();
                if (ids.Count == 0)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1071]);
                }
                else
                {
                    runeManager.PetRuneEquip(petid, ids);
                }
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1032]);
            }
            waitForSeconds = new WaitForSeconds(time);
        }

        private void OnStoneUpdate()
        {
            ModifyPetProperties();
        }

        protected override void OnShow()
        {
            runeManager.OnPetRuneDischarge += DischargRune;
            runeManager.OnPetRuneEquip += PetRuneEquip;
            runeManager.OnPetRuneLvlUp += OnPetRuneLvlUp;
            //petManager.StoneUpdateAction += OnStoneUpdate;
        }

        protected override void OnHide()
        {
            StopEffect();
            runeManager.OnPetRuneDischarge -= DischargRune;
            runeManager.OnPetRuneEquip -= PetRuneEquip;
            runeManager.OnPetRuneLvlUp -= OnPetRuneLvlUp;
            //petManager.StoneUpdateAction -= OnStoneUpdate;
        }
        public void RestRune()
        {
            foreach (var it in equipRunes)
            {
                it.RestView();
            }
        }

        private void OnPetRuneLvlUp(Rune rune)
        {
            Rune findRune = runesSave.FirstOrDefault((it) => it.Id == rune.Id);
            if (findRune != null)
            {
                runesSave.Remove(findRune);
                runesSave.Add(rune);
                int idx = runeManager.PetRuneBaseFindId(rune.RuneBookId).runetype - 1;
                SetRune(idx, rune);
                ModifyPetProperties();
            }
            AudioManager.PlaySound(42);
        }
        /// <summary>
        /// 加载符文背包
        /// </summary>
        private void LoadRunePackage(int petRunePlace)
        {
            GameDocument.Instance.UIManager.ShowUI<SelectRune>().EquipRune(petRunePlace, petid, runesSave, null);
        }
        void DischargRune(string petid,List<string> runeIds)
        {
            foreach (var runeId in runeIds)
            {
                var petRuneInfo = runeManager.PetRuneInfo.FirstOrDefault((it) => it.rune.Id == runeId);
                if (petRuneInfo != null)
                {
                    int idx = runeManager.PetRuneBaseFindId(petRuneInfo.petRuneConfig.runeid).runetype - 1;
                    RuneInit(idx, petRuneInfo.rune);
                }
            }
            AudioManager.PlaySound(56);
            ModifyPetProperties();
        }
        /// <summary>
        /// 宠物符文初始化
        /// </summary>
        /// <param name="runes"></param>
        private void PetRuneInit()
        {
            var runes = runeManager.FindPetRunesByPetIdx(petid);
            propertyScroll.content.localPosition = startPos;
            runesSave.Clear();
            RuneInit(0, null);
            RuneInit(1, null);
            RuneInit(2, null);
            RuneInit(3, null);
            foreach (var item in runes)
            {
                runesSave.Add(item.rune);
            }

            comRedPoints[0].SetPoint(RedTreeNodeName.RUNE_LEAF, petid + RedNoticeManager.RuneStr_1);
            comRedPoints[1].SetPoint(RedTreeNodeName.RUNE_LEAF, petid + RedNoticeManager.RuneStr_2);
            comRedPoints[2].SetPoint(RedTreeNodeName.RUNE_LEAF, petid + RedNoticeManager.RuneStr_3);
            comRedPoints[3].SetPoint(RedTreeNodeName.RUNE_LEAF, petid + RedNoticeManager.RuneStr_4);
            for (int i = 0; i < runes.Count; i++)
            {
                int idx = runeManager.PetRuneBaseFindId(runes[i].rune.RuneBookId).runetype - 1;
                Rune rune = runes[i].rune;
                SetRune(idx, rune);
            }
            InitPetProperties();
            PetInfo PetInfo = petManager.FindPetInfoByIdx(petid);
            dropIndex = PetInfo.petProto.OneKeyEquipType;
            dropdown.InitStr(optionDatas, dropIndex, false, DropBtn.AssetList.NotBtnDropBtnItem, false);
            //EquipVoidStoneItem_EquipVoidStoneItem.SetInfo(PetInfo);
        }
        private void SetRune(int index, Rune rune)
        {
            EquipRune(index, rune);
        }

        private void RuneInit(int index, ETHotfix.Proto.Rune rune)
        {
            if (rune != null && runesSave.FirstOrDefault(s => s.Id == rune.Id) != null)
            {
                ETHotfix.Proto.Rune runeSave = runesSave.FirstOrDefault(s => s.Id == rune.Id);
                runesSave.Remove(runeSave);
            }
            EquipRune(index, null);
        }

        List<int> indexs = new List<int>();

        private void EquipRune(int index, Rune rune)
        {
            equipRunes[index].EquiRune(rune);
            if (rune != null)
            {
                lookcomRedPoint[index].SetPoint(RedTreeNodeName.LOOKRUNE_LEAF, rune.Id);
            }
            else
            {
                lookcomRedPoint[index].SetPoint(RedTreeNodeName.LOOKRUNE_LEAF, string.Empty);
            }
        }

        /// <summary>
        /// 装备宠物符文
        /// </summary>
        /// <param name="runeId"></param>
        private void PetRuneEquip(string petID, List<string> runeIds)
        {
            indexs.Clear();
            bool first = true;
            int firstRunesuit = -1;
            //第一个套装的数量
            int firstSuitNumber = 0;
            foreach (var runeId in runeIds)
            {
                if (runeId == null) { return; }

                foreach (var item in runeManager.PetRuneInfo)
                {
                    if (item.rune.Id == runeId)
                    {
                        for (int i = 0; i < runesSave.Count; i++)
                        {
                            if (runeManager.PetRuneBaseFindId(runesSave[i].RuneBookId).runetype == item.petRuneConfig.runetype)
                            {
                                runesSave.Remove(runesSave[i]);
                            }
                        }

                        runesSave.Add(item.rune);
                        PetRuneProperties runeCfg = runeManager.PetRuneBaseFindId(item.rune.RuneBookId);
                        int runesuit = runeCfg.runesuit;
                        int index = runeCfg.runetype - 1;
                        EquipRune(index, item.rune);

                        indexs.Add(index);
                        effects[index].SetActive(true);
                    }
                    if (first && (item.rune.RunePet == petid))
                    {
                        PetRuneProperties runeCfg = runeManager.PetRuneBaseFindId(item.rune.RuneBookId);
                        if (firstRunesuit > 0)
                        {
                            if (runeCfg.runesuit == firstRunesuit)
                            {
                                firstSuitNumber++;
                            }
                        }
                        else
                        {
                            firstRunesuit = runeCfg.runesuit;
                            firstSuitNumber = 1;
                        }

                    }
                }
                first = false;

            }
            StartPlayEffect(indexs);
            AudioManager.PlaySound(32);
            ModifyPetProperties();
            if (firstSuitNumber >= 4)
            {
                //TODO：需要播放特效
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[9700]);
            }
        }
        float time = 1.2f;
        Coroutine coroutine;
        public void StartPlayEffect(List<int> indexs)
        {
            StopEffect();
            coroutine = StartCoroutine(PlayEffect(indexs));
        }
        IEnumerator PlayEffect(List<int> indexs)
        {
            foreach (var it in effects)
            {
                it.SetActive(false);
            }
            yield return 1;
            foreach (var it in indexs)
            {
                effects[it].SetActive(true);
            }
            commonEffect.SetActive(true);
            yield return waitForSeconds;
            commonEffect.SetActive(false);
            foreach (var it in indexs)
            {
                effects[it].SetActive(false);
            }
        }
        public void StopEffect()
        {
            foreach (var it in effects)
            {
                it.SetActive(false);
            }
            commonEffect.SetActive(false);
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
                coroutine = null;
            }
        }
        /// <summary>
        /// 向下一个界面发送符文消息
        /// </summary>
        private void SendRuneData(int idx)
        {
            foreach (var data in runesSave)
            {
                if (runeManager.PetRuneBaseFindId(data.RuneBookId).runetype == idx)
                {
                    //foreach (var info in manager.PetRuneInfo)
                    //{
                    //    Debug.Log(info.rune.Id+"????????");
                    //}
                    //Debug.Log(data.Id+"//////////////");
                    PetRuneInfo info = runeManager.PetRuneInfo.FirstOrDefault(s => s.rune.Id == data.Id);
                    if (info != null)
                    {
                        Proto.Rune petRuneInfo = info.rune;
                        GameDocument.Instance.UIManager.ShowUI<RunePropertyView>().LoadRuneInfo(petRuneInfo, petid, runeManager.PetRuneBaseFindId(data.RuneBookId).runetype, runesSave);
                    }

                }
            }
        }
        public void InitPetProperties()
        {
            if (string.IsNullOrEmpty(petid))
                return;
            var pet = petManager.FindPetInfoByIdx(petid).petProto;
            Dictionary<PetProperty, PetPropertyData> ppdata = new Dictionary<PetProperty, PetPropertyData>();
            petPropertiesView.InitInfo(runesSave.GetRuneAddition(pet));
        }
        public void ModifyPetProperties()
        {
            if (string.IsNullOrEmpty(petid))
                return;
            var pet = petManager.FindPetInfoByIdx(petid).petProto;
            Dictionary<PetProperty, PetPropertyData> ppdata = new Dictionary<PetProperty, PetPropertyData>();
            petPropertiesView.ModifyView(runesSave.GetRuneAddition(pet));

        }

        public void ShowAndSetData(PetCommonData petCommonData)
        {
            this.petCommonData = petCommonData;
            Show();
            PetRuneInit();
        }

        public void HideComp()
        {
            Hide();
        }


        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetViewRune_OneKeyEquip };

        public IPointerClickHandler InterableUI => oneKeyEquip;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            return CanHeedtype.Contains(heedCallType);
        }
    }
    public class Runes
    {
        public ETHotfix.Proto.Rune rune;
        public int idx;
    }
}