using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    /// <summary>
    /// 宠物碎片合成弹窗
    /// </summary>
    [UIViewModel("PetDebrisCompoundView", EnumUIType.Window)]
    public partial class PetDebrisCompoundView : UIViewModelBase
    {
        private Dictionary<string, PetDebrisInfo> petDebrisInfo;
        private PetViewManager manager;
        private string insId;
        private int count = 1;
        private int amount;
        private StrLib strLib;
        protected override void OnAwake()
        {

            back.onClick.Add(() => this.Hide());
            manager = GameDocument.Instance.PetViewManager;
            strLib = GameDocument.Instance.StrLib;
            //debrisIdhandle = new OnItemDebriosIdDragHandle(GetView.DebrisIdx);

            plus_RepeatedButton.onClick.Add(() =>
            {
                if (petDebrisInfo[insId].petDebrisProto.Number < petDebrisInfo[insId].petDebrisConfig.amount * (count + 1))
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1676]);
                    return;
                }
                //if ((count + 1) > manager.PetPackageCapacity - manager.PetInfoDic.Count)
                //{
                //    manager.TryEnterAddPetBagView();
                //    return;
                //}
                if (count < amount)
                {
                    count++;
                    compoundNumber_InputField.text = count.ToString();
                }
            });
            subtract_RepeatedButton.onClick.Add(() =>
            {
                if (count > 1)
                {
                    count--;
                    compoundNumber_InputField.text = count.ToString();
                }
            });

            ComnonBtn_ButtonEx.onClick.Add(() =>
            {
                if (int.TryParse(compoundNumber_InputField.text, out count))
                {
                    if (petDebrisInfo[insId].petDebrisProto.Number < petDebrisInfo[insId].petDebrisConfig.amount)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[1676]);
                        return;
                    }
                    int shengyuNumber = manager.PetPackageCapacity - manager.PetDataInfoDic.Count;
                    if (shengyuNumber == 0 || count > shengyuNumber)
                    {
                        manager.TryEnterAddPetBagView();
                        return;
                    }
                    if (count <= amount)
                    {
                        manager.PetDebrisCompoundSend(petDebrisInfo[insId].petDebrisProto.Id, count);
                        this.Hide();
                        return;
                    }
                    else
                    {
                        count = amount;
                        TipsView.ShowTipsView(strLib[100388]);
                    }
                }
                else
                {
                    count = amount;
                    TipsView.ShowTipsView(strLib[1182]);
                }
                compoundNumber_InputField.text = count.ToString();
            });
        }
        private void LoadDebrisData()
        {
            petDevrisNumber.text = petDebrisInfo[insId].petDebrisConfig.amount.TargetColorByConCom(petDebrisInfo[insId].petDebrisProto.Number);
            petIcon_Image.SetSprite(petDebrisInfo[insId].petDebrisConfig.icon1);
            debrisSlider_Slider.value = petDebrisInfo[insId].petDebrisProto.Number / petDebrisInfo[insId].petDebrisConfig.amount;
            petFrame.SetPetQualityResBg(petDebrisInfo[insId].petDebrisConfig.debrisrarity);
            amount = petDebrisInfo[insId].petDebrisProto.Number / petDebrisInfo[insId].petDebrisConfig.amount;
            //amount = Mathf.Max(0, Mathf.Min(amount, manager.PetPackageCapacity - manager.PetInfoDic.Count));
            count = amount;
            compoundNumber_InputField.text = count.ToString();
            petType.SetTypeRes(petDebrisInfo[insId].petDebrisConfig.debristype);
            petType.gameObject.SetActive(petDebrisInfo[insId].petDebrisConfig.debristype > 0);
            name.text = GameDocument.Instance.StrLib[petDebrisInfo[insId].petDebrisConfig.name].SetPetNameByQuality(petDebrisInfo[insId].petDebrisConfig.debrisrarity); ;
            info.text = GameDocument.Instance.StrLib[petDebrisInfo[insId].petDebrisConfig.desc_tips];
            ComnonBtn_ButtonEx.interactable = count > 0;
        }


        public void PetIdx(string idx)
        {
            petDebrisInfo = manager.PetDebrisInfoDic;
            insId = idx;
            LoadDebrisData();
        }
    }
}