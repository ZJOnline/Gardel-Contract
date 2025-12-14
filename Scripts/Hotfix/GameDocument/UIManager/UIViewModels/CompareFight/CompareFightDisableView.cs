using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using Excel;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("CompareFightDisableView", EnumUIType.Window)]
    public partial class CompareFightDisableView : UIViewModelBase
    {
        CompareFightManager manager => GameDocument.Instance.CompareFightManager;

        TeamInfo teamInfo;
        private Action<List<PetBaseProperties>> call;
        private List<PetBaseProperties> initList = null;        //保存传过来的数据
        private List<PetBaseProperties> disableList = null;     //修改的数据

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(OnClick_Close);
            ButtonSure_ButtonEx.onClick.Add(OnClick_Sure);
        }

        protected override void OnShow()
        {
            petType_PetTypeCurrecy.ChoesAction += OnChooseAction;
        }

        protected override void OnHide()
        {
            petType_PetTypeCurrecy.ChoesAction -= OnChooseAction;
        }

        public void InitUI(TeamInfo _teamInfo, Action<List<PetBaseProperties>> _call, List<PetBaseProperties> _initList)
        {
            teamInfo = _teamInfo;
            call = _call;
            initList = _initList;
            disableList = new List<PetBaseProperties>();
            disableList.AddRange(initList);
            //初始化界面,默认选全部
            TextDisableNum.text = string.Format(GameDocument.Instance.StrLib[100010037], disableList.Count);
            petType_PetTypeCurrecy.SetType(PetType.All, false);
            OnChooseAction(PetType.All);
        }

        private void OnClick_Close()
        {
            call?.Invoke(initList);
            Hide();
        }

        private void OnClick_Sure()
        {
            call?.Invoke(disableList);
            Hide();
        }

        private void OnChooseAction(PetType _type)
        {
            List<PetBaseProperties> petlist = null;
            switch (_type)
            {
                case PetType.All:
                    petlist = GameDocument.Instance.PetViewManager.PetBasePropertyList.FindAll(s => s.showmap == 1);
                    break;
                case PetType.Nature:
                case PetType.Wild:
                case PetType.Abyss:
                case PetType.Hell:
                    petlist = GameDocument.Instance.PetViewManager.PetBasePropertyList.FindAll(s => s.pettype == (int)_type && s.showmap == 1);
                    break;
                default:
                    break;
            }
            petlist = petlist.OrderBy(s => -s.startrarity).ToList();
            PetScrollView_LoopListView.UpdateList<PetBaseProperties, CompareFightDisableItem>(this, petlist, (item)=>
            {
                item.SetBack(GetDataIndex(item.data) != -1);
                item.ItemClickCall(OnItemClick);
            });
        }

        private void OnItemClick(CompareFightDisableItem item)
        {
            bool petInSelfTeam = false;
            foreach (var pet in teamInfo.PetMap)
            {
                var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(pet.PetIdx);
                if(petinfo != null && petinfo.Id == item.data.petid)
                {
                    petInSelfTeam = true;
                    break;
                }
            }
            if (petInSelfTeam)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010062]);
                return;
            }

            int index = GetDataIndex(item.data);
            if (index == -1)
            {
                //添加禁用
                if(disableList.Count < manager.DisableNum)
                {
                    disableList.Add(item.data);
                    TextDisableNum.text = string.Format(GameDocument.Instance.StrLib[100010037], disableList.Count);
                    item.SetBack(true);
                }
                else
                {
                    TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[100010063], manager.DisableNum));
                }
            }
            else
            {
                //取消禁用
                disableList.RemoveAt(index);
                TextDisableNum.text = string.Format(GameDocument.Instance.StrLib[100010037], disableList.Count);
                item.SetBack(false);
            }
        }

        private int GetDataIndex(PetBaseProperties _data)
        {
            int index = -1;
            for (int i = 0; i < disableList.Count; i++)
            {
                if (disableList[i].petid == _data.petid)
                {
                    index = i;
                    break;
                }
            }
            return index;
        }
    }
}
