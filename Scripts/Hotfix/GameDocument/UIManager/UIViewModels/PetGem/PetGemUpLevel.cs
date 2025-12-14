using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using Excel;
using System.Collections;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    [UIViewModel("PetGemUpLevel", EnumUIType.Window)]
    public partial class PetGemUpLevel : UIViewModelBase
    {
        static readonly string color1 = "#bf9a9f";
        static readonly string color2 = "#02f926";
        static readonly float effectTime = 0.6f;
        private PetGemInfo curPetGemInfo;
        private bool isStartSimulation;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
            //evolveBtn_ButtonEx.onClick.Add(() =>
            //{
            //    //GameDocument.Instance.PetGemManager.PetGemLevelUp(petGemInfo,);
            //});
            evolveBtn_RepeatedButton.OnEventPointerDown += StartSimulationLvlUp;
            evolveBtn_RepeatedButton.OnEventPointerUpOrExit += StopSimulationLvlUp;
            evolveBtn_RepeatedButton.onClick.Add(SimulationPetLvlUp);

        }
        int simulationStartLvl;
        public List<List<int>> simulationLvlUpConsume = new List<List<int>>();
        public void StartSimulationLvlUp()
        {
            isStartSimulation = true;
            simulationStartLvl = curPetGemInfo.petGemConfig.lv;
            simulationLvlUpConsume.Clear();
        }

        public void StopSimulationLvlUp()
        {
            if (!isStartSimulation)
                return;
            isStartSimulation = false;
            //检验是否能完成升级
            bool isEnough = true;
            foreach (var it in simulationLvlUpConsume)
            {
                if (!ResUtil.EnoughRes(it))
                {
                    isEnough = false;
                    break;
                }
            }
            simulationLvlUpConsume.Clear();
            //模拟的当前等级
            int simulationCurrentLvl = curPetGemInfo.CopypetGemConfig.lv;
            int targetLvl = simulationCurrentLvl;
            if (!isEnough)
            {//当发现不能升到模拟等级时，需要给出最大升级值

                List<List<int>> MaxSumConsume = new List<List<int>>();
                for (int i = simulationStartLvl; i <= simulationCurrentLvl; i++)
                {
                    var levelconfig = GameDocument.Instance.PetGemManager.FindPetGemLevelConfigByLevelCost(i);
                    if (levelconfig != null)
                    {
                        MaxSumConsume = AddConsume(MaxSumConsume, levelconfig.uplvconsume);
                    }
                    foreach (var it in MaxSumConsume)
                    {
                        if (!ResUtil.EnoughRes(it))
                        {
                            targetLvl = i;
                            break;
                        }
                    }
                }
            }
            if (targetLvl > simulationStartLvl)
            {//当有等级提升时才能升级
                GameDocument.Instance.PetGemManager.PetGemLevelUp(curPetGemInfo.gem.Id, targetLvl - simulationStartLvl);
                Debug.Log(targetLvl - simulationStartLvl);
            }
        }
        List<UIEffectObject> uIEffects = new List<UIEffectObject>();

        private IEnumerator EffectNodeIEnumerator()
        {

            var effect1 = CreateUIEffect(UIEffectloader.ui_jinglian_liuguang, EffectNode1.transform);
            var effect2 = CreateUIEffect(UIEffectloader.ui_jinglian_liuguang, EffectNode2.transform);
            var effect3 = CreateUIEffect(UIEffectloader.ui_jinglian_liuguang, EffectNode3.transform);
            uIEffects.Add(effect1);
            uIEffects.Add(effect2);
            uIEffects.Add(effect3);
            yield return new WaitForSeconds(effectTime);
            ReleaseUIEffect(effect1);
            ReleaseUIEffect(effect2);
            ReleaseUIEffect(effect3);
            uIEffects.Remove(effect1);
            uIEffects.Remove(effect2);
            uIEffects.Remove(effect3);
        }

        public List<List<int>> AddConsume(List<List<int>> sumConsume, List<List<int>> consume2)
        {
            foreach (var it in consume2)
            {
                var consume = sumConsume.FirstOrDefault((s) => (s[0] == it[0] && s[1] == it[1]));
                if (consume != null)
                {
                    consume[2] += it[2];
                }
                else
                {
                    List<int> list = new List<int>();
                    foreach (var s in it)
                    {
                        list.Add(s);
                    }
                    sumConsume.Add(list);
                }
            }
            return sumConsume;
        }

        List<List<int>> currentLvlUpConsume;

        public void SimulationPetLvlUp()
        {
            if (!isStartSimulation)
                return;
            PetGemInfo petGemInfo = curPetGemInfo;
            //当前等级
            List<List<int>> upconsume = new List<List<int>>();

            var uplevelCost = GameDocument.Instance.PetGemManager.FindPetGemLevelConfigByLevelCost(petGemInfo.CopypetGemConfig.lv);
            if (uplevelCost != null)
            {
                currentLvlUpConsume = uplevelCost.uplvconsume;
            }
            upconsume.AddRange(currentLvlUpConsume);
            //需要总的资源
            List<List<int>> needSumConsume = AddConsume(simulationLvlUpConsume, upconsume);

            //检查升级材料是否充足
            foreach (var it in needSumConsume)
            {
                if (petGemInfo.CopypetGemConfig.lv == petGemInfo.petGemConfig.maxlv || (!ResUtil.TryUseResNotShowTip(it)))
                {
                    StopSimulationLvlUp();
                    return;
                }
            }
            simulationLvlUpConsume = needSumConsume;
            StartCoroutine(EffectNodeIEnumerator());
            petGemInfo.SimulationUpLvl();
            //扣除材料
            UpdateLvlRes();
            InitView(curPetGemInfo.CopypetGemConfig);
            if (petGemInfo.CopypetGemConfig.lv >= petGemInfo.petGemConfig.maxlv)
            {
                StopSimulationLvlUp();
            }

        }
        Dictionary<Vector2Int, int> sumRes = new Dictionary<Vector2Int, int>();
        private void UpdateLvlRes()
        {
            var uplevelCost = GameDocument.Instance.PetGemManager.FindPetGemLevelConfigByLevelCost(curPetGemInfo.CopypetGemConfig.lv);
            if (uplevelCost != null)
            {
                currentLvlUpConsume = uplevelCost.uplvconsume;
            }
            sumRes.Clear();
            if (simulationLvlUpConsume != null)
            {
                foreach (var it in simulationLvlUpConsume)
                {
                    if (it == null)
                    {
                        Debug.LogError("simulationLvlUpConsume 里的item 为null");
                        continue;
                    }
                    sumRes.Add(new Vector2Int() { x = it[0], y = it[1] }, it[2]);
                }
            }
            else
            {
                Debug.LogError("simulationLvlUpConsume is null");
            }

             consumes_UIControlPool.UpdateList<List<int>, ConsumeBar>(currentLvlUpConsume);
            //for (int i = 0; i < currentLvlUpConsume.Count; i++)
            //{
                //if (i < consum1_ConsumeBar.Count)
                //{
                //    long res = 0;
                //    res = ResUtil.GetCurResNumber(currentLvlUpConsume[i]) - GetCacheRes(type, i);
                //    consum1_ConsumeBar[i].SetSelfValue((long)Mathf.Max(0, res));
                //    consum1_ConsumeBar[i].SetCfgInfo(currentLvlUpConsume[i], true, true);
                //}

                //若没有剩余的consume组件，则先动态创建
                //if (i >= consum1_ConsumeBar.Count)
                //{
                //    ConsumeBar newConsumeBar = CreateChildController<ConsumeBar>("consume", this.consumes_HorizontalLayoutGroup.transform);
                //    consum1_ConsumeBar.Add(newConsumeBar);
                //    LayoutRebuilder.ForceRebuildLayoutImmediate(this.consumes_HorizontalLayoutGroup.GetComponent<RectTransform>());
                //}
                //int type = currentLvlUpConsume[i][0];
                //long res = 0;
                //res = ResUtil.GetCurResNumber(currentLvlUpConsume[i]) - GetCacheRes(type, i);
                //consum1_ConsumeBar[i].SetSelfValue((long)Mathf.Max(0, res));
                //consum1_ConsumeBar[i].SetCfgInfo(currentLvlUpConsume[i], true, true);
           // }


        }
        private int GetCacheRes(int type, int i)
        {
            if (currentLvlUpConsume == null || currentLvlUpConsume.Count == 0)
                return 0;
            var key = new Vector2Int() { x = type, y = currentLvlUpConsume[i][1] };
            if (sumRes.ContainsKey(key))
            {
                return sumRes[key];
            }
            return 0;
        }

        protected override void OnShow()
        {

        }

        protected override void OnHide()
        {
            base.OnHide();
            StopAllCoroutines();
            foreach (var item in uIEffects)
            {
                ReleaseUIEffect(item);
            }
            uIEffects.Clear();
        }

        public void SetData(PetGemInfo info)
        {
            simulationLvlUpConsume.Clear();
            if (info != null)
            {
                curPetGemInfo = info;
                InitView(info.petGemConfig, true);
            }

        }


        public void InitView(PetGemConfig petGemConfig, bool flag = false)
        {
            petGemItem.SetData(new PetGemInfo(new Gem() { Id = curPetGemInfo.gem.Id, GemPet = curPetGemInfo.gem.GemPet, GemLockStatus = curPetGemInfo.gem.GemLockStatus, GemConfigId = curPetGemInfo.CopypetGemConfig.id }));
            var levelconfig = GameDocument.Instance.PetGemManager.FindPetGemLevelConfigByLevelCost(petGemConfig.lv);
            if (levelconfig != null && flag == true)
            {
                consumes_UIControlPool.UpdateList<List<int>, ConsumeBar>(levelconfig.uplvconsume);
                // consum1_ConsumeBar.SetCfgInfo(levelconfig.uplvconsume[0], true, true);

                //for (int i = 0; i < levelconfig.uplvconsume.Count; i++)
                //{
                //    //if (i < consum1_ConsumeBar.Count)
                //    //{
                //    //    consum1_ConsumeBar[i].SetAutoValue();
                //    //    consum1_ConsumeBar[i].SetCfgInfo(levelconfig.uplvconsume[i], true, true);

                //    //}

                //    //若没有剩余的consume组件，则先动态创建
                //    if (i >= consum1_ConsumeBar.Count)
                //    {
                //        ConsumeBar newConsumeBar = CreateChildController<ConsumeBar>(AssetList.consumeBar, this.consumes_HorizontalLayoutGroup.transform);
                //        consum1_ConsumeBar.Add(newConsumeBar);
                //        LayoutRebuilder.ForceRebuildLayoutImmediate(this.consumes_HorizontalLayoutGroup.GetComponent<RectTransform>());
                //    }
                //    consum1_ConsumeBar[i].SetAutoValue();
                //    consum1_ConsumeBar[i].SetCfgInfo(levelconfig.uplvconsume[i], true, true);
                //}
            }

            var CurPetGemPropert = petGemConfig.baseproperties.GetPetPropertyData();
            var NextPetGemPropert = new List<PetPropertyData>();
            var nextConfig = GameDocument.Instance.PetGemManager.FindPetGemNextLevel(petGemConfig);
            if (nextConfig != null)
            {
                NextPetGemPropert = nextConfig.baseproperties.GetPetPropertyData();
            }
            lvlLimit.gameObject.SetActive(nextConfig == null);
            NotLimitGrid.gameObject.SetActive(nextConfig != null);

            consumes_HorizontalLayoutGroup.gameObject.SetActive(nextConfig != null && petGemConfig.star == nextConfig.star);
            evolveBtn_RepeatedButton.interactable = nextConfig != null && petGemConfig.star == nextConfig.star;
            Right.gameObject.SetActive(nextConfig != null);
            NextTips_LocalizationText.gameObject.SetActive(nextConfig != null&&GameDocument.Instance.GameConfig.inscriptionopenlv.Contains(nextConfig.lv)&& !GameDocument.Instance.GameConfig.inscriptionopenlv.Contains(petGemConfig.lv));
            if (Right.gameObject.activeSelf==false)
            {
                Left.padding.left = 35;
            }
            else
            {
                Left.padding.left = 0;
            }

            var CurconfigName = GameDocument.Instance.PetGemManager.FindPetGemNameIconByRarityGemType($"{petGemConfig.rarity}{petGemConfig.gemtype}");
            LeftNameText1.text = CurconfigName != null ? $"{GameDocument.Instance.StrLib[CurconfigName.name]}+{petGemConfig.lv}".SetNameByQuality(petGemConfig.rarity_hight) : string.Empty;

            if (CurPetGemPropert.Count == 3)
            {
                LeftAttributeText2.text = CurPetGemPropert[0].GetName();
                LeftAttributeValue1.text = CurPetGemPropert[0].Number.ToKMString();
                LeftAttributeText3.text = CurPetGemPropert[1].GetName();
                LeftAttributeValue2.text = CurPetGemPropert[1].Number.ToKMString();
                LeftAttributeText4.text = CurPetGemPropert[2].GetName();
                LeftAttributeValue3.text = CurPetGemPropert[2].Number.ToKMString();
            }
            AddAttributeValue1.gameObject.SetActive(nextConfig != null);
            AddAttributeValue2.gameObject.SetActive(nextConfig != null);
            AddAttributeValue3.gameObject.SetActive(nextConfig != null);
            if (nextConfig != null && NextPetGemPropert.Count == 3)
            {
                var NextconfigName = GameDocument.Instance.PetGemManager.FindPetGemNameIconByRarityGemType($"{nextConfig.rarity}{nextConfig.gemtype}");
                var color = color2;
                var tipsName = $"{GameDocument.Instance.StrLib[NextconfigName.name]}+{nextConfig.lv}".SetNameByQuality(petGemConfig.rarity_hight);
                if (petGemConfig.star != nextConfig.star)
                {
                    color = color1;
                    tipsName = string.Format(GameDocument.Instance.StrLib[659], nextConfig.star, $"{GameDocument.Instance.StrLib[NextconfigName.name].SetNameByQuality(nextConfig.rarity_hight)}");
                }

                RightName.text = NextconfigName != null ? tipsName: string.Empty;
                RightValue1.text = NextPetGemPropert[0].Number.ToKMString();
                RightValue2.text = NextPetGemPropert[1].Number.ToKMString();
                RightValue3.text = NextPetGemPropert[2].Number.ToKMString();

                AddAttributeValue1.text = $"+{(NextPetGemPropert[0].Number - CurPetGemPropert[0].Number).ToKMString()}";
                AddAttributeValue2.text = $"+{(NextPetGemPropert[1].Number - CurPetGemPropert[1].Number).ToKMString()}";
                AddAttributeValue3.text = $"+{(NextPetGemPropert[2].Number - CurPetGemPropert[2].Number).ToKMString()}";
            }

        }
    }
}
