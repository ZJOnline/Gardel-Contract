using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using Excel;

namespace ETHotfix
{
    [UIViewModel("CompareFightView", EnumUIType.Window)]
    public partial class CompareFightView : UIViewModelBase, IUIUpdator
    {
        CompareFightManager manager => GameDocument.Instance.CompareFightManager;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            ButtonCreate_ButtonEx.onClick.Add(OnClick_Create);
            ButtonGoBack_ButtonEx.onClick.Add(OnClick_GoBack);
            ButtonQueue_ButtonEx.onClick.Add(OnClick_Queue);
            ToggleShowEnter.onValueChanged.Add(OnShowEnterChange);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate += OnPrepareWarTeamNumUpdate;
            manager.action_UpdatePanel += OnUpdatePanel;
            manager.action_LookItemArray += OnLookItemArray;
            manager.action_LookItemDisable += OnLookItemDisable;
            ToggleShowEnter.isOn = false;
            ShowUI(true);
        }

        private void ShowUI(bool repos)
        {
            ArrayTipWindow.SetActive(false);
            ButtonCreate_ButtonEx.gameObject.SetActive(manager.SelfRoom == null);
            ButtonGoBack_ButtonEx.gameObject.SetActive(manager.SelfRoom != null);
            List<CompareFightRoomInfo> list = manager.RoomList;
            if (ToggleShowEnter.isOn)
            {
                list = list.FindAll(s => s.LevelPass && s.ConusmePass && s.TickPass && s.PetPass);
            }
            NoItem.gameObject.SetActive(list.Count == 0);
            ScrollView_LoopListView.UpdateListLoadMore<CompareFightRoomInfo, CompareFightItem>(this, list, "LoadMoreItem", async (action) =>
            {
                float startT = Time.time;
                _ = await manager.Send_CS_CrossArenaPvpRefresh(list[list.Count - 1].Room.Id);
                if (Time.time - startT < 1f)
                {
                    await Awaiters.Seconds(1 - (Time.time - startT));
                }
                list = manager.RoomList;
                if (ToggleShowEnter.isOn)
                {
                    list = list.FindAll(s => s.LevelPass && s.ConusmePass && s.TickPass && s.PetPass);
                }
                NoItem.gameObject.SetActive(list.Count == 0);
                action?.Invoke(list);
            }, RectTransform.Axis.Vertical, repos);
        }

        private void OnClick_Create()
        {
            if (GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneQiecuo] == null || GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneQiecuo].PetMap.FirstOrDefault(s => s != null && s.PetIdx != null) == null)
            {
                //TipsView.ShowTipsView("需要先完成编队才可以创建房间");
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[9420]);
                //MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9311], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                //{
                //    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                //    {
                //        //是否使用主线编队
                //        var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                //        view.SetEnterType(BattleSubTypeEnum.BsteCrossArenaPvp, TeamTypeEnum.TteQiecuo);
                //        view.UseMainLineBestTeam();
                //    }
                //});
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<CompareFightCreateView>().InitUI();
            }
        }

        private void OnClick_GoBack()
        {
            GameDocument.Instance.UIManager.ShowUI<CompareFightRoomView>().InitUI();
        }

        private void OnClick_Queue()
        {
            var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
            view.SetEnterType(BattleSubTypeEnum.BsteCrossArenaPvp, TeamTypeEnum.TteQiecuo);
            view.UseMainLineBestTeam();
        }

        private void OnShowEnterChange(bool selected)
        {
            ShowUI(true);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate -= OnPrepareWarTeamNumUpdate;
            manager.action_UpdatePanel -= OnUpdatePanel;
            manager.action_LookItemArray -= OnLookItemArray;
            manager.action_LookItemDisable -= OnLookItemDisable;
        }

        private void OnUpdatePanel()
        {
            ShowUI(false);
        }

        private void OnPrepareWarTeamNumUpdate(TeamNumEnum teamnum)
        {
            if(teamnum == TeamNumEnum.TneQiecuo)
            {
                ShowUI(false);
            }
        }

        private void OnLookItemArray(CompareFightItem item)
        {
            ShowTipWindow(item, true);
        }

        private void OnLookItemDisable(CompareFightItem item)
        {
            ShowTipWindow(item, false);
        }

        private void ShowTipWindow(CompareFightItem item, bool array)
        {
            popupFrame = Time.frameCount;
            ArrayTipWindow.SetActive(true);
            Array_Current.gameObject.SetActive(array);
            Array_Disable.gameObject.SetActive(!array);
            if (array)
            {
                CurrentGroup_UIControlPool.UpdateList<IPetDisplay, CommPetItem>(item.petlist);
            }
            else
            {
                List<PetBaseProperties> disableList = new List<PetBaseProperties>();
                foreach (var petid in item.data.Room.Blackpet)
                {
                    disableList.Add(GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petid]);
                }
                DisableGoup_UIControlPool.UpdateList<PetBaseProperties, CFPetDisableItem>(disableList);
            }
        }

        private int popupFrame;
        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0) && ArrayTipWindow.activeInHierarchy)
                {
                    ArrayTipWindow.SetActive(false);
                }
            }   
        }
    }
}
