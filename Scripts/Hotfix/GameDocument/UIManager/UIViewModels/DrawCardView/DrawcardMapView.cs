using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    /// <summary>
    /// 图鉴展示哪些品质的魔灵
    /// </summary>
    [Flags]
    public enum DrawCardMapPetType
    {
        None = 0,
        CommonPet = 1,
        ElitePet = 2,
        EpicPet = 4,
        AncientPet = 8,
    }


    [UIViewModel("DrawcardMapView", EnumUIType.Window)]
    public partial class DrawcardMapView : UIViewModelBase
    {
        List<CommToggleData> toggleDatas = new List<CommToggleData>();
        ThatCardManager manager;
        int choesPetCore = 1;
        Dictionary<int, DrawRateInfo> drawRateInfoDic = new Dictionary<int, DrawRateInfo>();
        Dictionary<int, List<DrawPetLimit>> drawPetLimitDic = new Dictionary<int, List<DrawPetLimit>>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ThatCardManager;
            Btn_Close.onClick.Add(Hide);
        }
        //protected override void OnShow()
        //{
        //    choesPetCore = 1;
        //    drawRateInfoDic.Clear();
        //    drawPetLimitDic.Clear();
        //    toggleDatas.Clear();
        //    foreach (var data in manager.DrawRates)
        //    {
        //        //排除不显示的魔灵
        //        if (((int)showPetType & (data.PetCore)) == 0)
        //        {
        //            continue;
        //        }

        //        var config = data.PetCore.GetPetCoreConfig();
        //        if (config != null)
        //        {
        //            toggleDatas.Add(new CommToggleData() { Name = GameDocument.Instance.StrLib[config.name], parameter = data.PetCore });
        //        }
        //        drawRateInfoDic.Add(data.PetCore, data);
        //        drawPetLimitDic.Add(data.PetCore, data.Petinfo.ToList());
        //    }
        //    toggleGroup_UIControlPool.UpdateList<CommToggleData, CommToggle>(toggleDatas, (s) =>
        //    {
        //        if ((int)s.parameter == choesPetCore)
        //        {
        //            s.ChoesIt();
        //        }
        //        s.ChoesAction = OnChoesToggle;
        //    });
        //    RefreshView();
        //}


        public void SetData(DrawCardMapPetType showPetType = DrawCardMapPetType.CommonPet | DrawCardMapPetType.ElitePet | DrawCardMapPetType.EpicPet | DrawCardMapPetType.AncientPet)
        {
            choesPetCore = 1;
            drawRateInfoDic.Clear();
            drawPetLimitDic.Clear();
            toggleDatas.Clear();
            bool isSetUpChoes = false;
            foreach (var data in manager.DrawRates)
            {
                //排除不显示的魔灵
                int petCoreEnum = Convert.ToInt32(Math.Pow(2, data.PetCore - 1));//Flags枚举类型从2的0次方开始
                if (((int)showPetType & (petCoreEnum)) == 0)
                {
                    continue;
                }

                if(!isSetUpChoes)
                {
                    choesPetCore=data.PetCore;
                    isSetUpChoes = true;
                }
                var config = data.PetCore.GetPetCoreConfig();
                if (config != null)
                {
                    toggleDatas.Add(new CommToggleData() { Name = GameDocument.Instance.StrLib[config.name], parameter = data.PetCore });
                }
                drawRateInfoDic.Add(data.PetCore, data);
                drawPetLimitDic.Add(data.PetCore, data.Petinfo.ToList());
            }



            toggleGroup_UIControlPool.UpdateList<CommToggleData, CommToggle>(toggleDatas, (s) =>
            {
                if ((int)s.parameter == choesPetCore)
                {
                    s.ChoesIt();
                }
                s.ChoesAction = OnChoesToggle;
            });
            RefreshView();
        }

        private void RefreshView()
        {
            if (drawPetLimitDic.TryGetValue(choesPetCore, out List<DrawPetLimit> list))
            {
                LoopListScrollView_LoopListView.UpdateList<DrawPetLimit, DrawcardMapItem>(this, list);
                var config = choesPetCore.GetPetCoreConfig();
                probabilityTip.text = GameDocument.Instance.StrLib[config.drawcardratetip];
            }
        }

        private void OnChoesToggle(object arg1, bool arg2)
        {
            choesPetCore = (int)arg1;
            RefreshView();

        }

        protected override void OnHide()
        {
        }
    }
}