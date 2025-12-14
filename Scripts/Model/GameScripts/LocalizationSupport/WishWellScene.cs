using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameCore.Utils;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WishWellScene : MonoBehaviour
{
    public Transform RotationPanel;
    public List<Transform> PetSlotList;
    public float rotationSpeed = 1f;
    public GameObject PetNode;
    public UnitUIModel FrontPetModel { get; set; }
    public Action<UnitUIModel> OnClickPetModel;
    public GameObject FrontPetEffect;
    public Camera Camera;

    public UnitUIModel[] m_PetModels;

    Vector3 lastMousePosition;

    private void Awake()
    {
        m_PetModels = new UnitUIModel[PetSlotList.Count];
    }

    private void Update()
    {
        lastMousePosition = Input.mousePosition;

        SyncPetModelPosition();
    }

    private void SyncPetModelPosition()
    {
        for (int i = 0; i < PetSlotList.Count; i++)
        {
            var slot = PetSlotList[i];
            var petModel = m_PetModels[i];
            if (petModel == null) continue;
            else if (slot.gameObject.activeInHierarchy)
            {
                petModel.GameObject.SetActiveEx(true);
                petModel.GameObject.transform.position = slot.position;
                petModel.GameObject.transform.localScale = slot.localScale;
            }
            else
            {
                petModel.GameObject.SetActiveEx(false);
            }
        }
    }

    private Tweener rollBackAni;


    public void HidePet()
    {
        PetNode.gameObject.SetActiveEx(false);

        var euler = RotationPanel.localRotation.eulerAngles;
        euler.z = 0;
        RotationPanel.localRotation = Quaternion.Euler(euler);
    }

    public void Dispose()
    {
        for (int i = 0; i < m_PetModels.Length; i++)
        {
            var oldModel = m_PetModels[i];
            NonBattleObjectManager.Instance.DisposeUIModel(oldModel);
        }
    }

    public void SetPet(params UnitUIModel[] petModels)
    {
        PetNode.gameObject.SetActiveEx(true);

        for (int i = 0; i < m_PetModels.Length; i++)
        {
            var oldModel = m_PetModels[i];
            if (oldModel != null)
            {
                NonBattleObjectManager.Instance.DisposeUIModel(oldModel);
                m_PetModels[i] = null;
            }

            if (petModels.Length > i)
            {
                m_PetModels[i] = petModels[i];
            }
        }
        Update();
        CalcCurrentSelect();
        DragEnd(true);
    }

    private void Clicker_OnClickPetModel(GameObject sender)
    {
        foreach (var item in m_PetModels)
        {
            if (item == null) continue;
            if (item.GameObject == sender)
            {
                OnClickPetModel?.Invoke(item);
            }
        }
    }

    public void OnDrag()
    {
        rollBackAni?.Kill();
        rollBackAni = null;

        if (!PetNode.activeSelf) return;

        var delta = Input.mousePosition - lastMousePosition;

        var xDelta = delta.x;
        var euler = RotationPanel.localRotation.eulerAngles;
        euler.z += xDelta * rotationSpeed;
        RotationPanel.localRotation = Quaternion.Euler(euler);

        CalcCurrentSelect();
    }

    public void DragEnd(bool immediately = false)
    {
        rollBackAni?.Kill();
        rollBackAni = null;
        if (FrontPetModel == null) return;

        for (int i = 0; i < m_PetModels.Length; i++)
        {
            if (m_PetModels[i] == FrontPetModel)
            {
                var targetAngle = (360 / m_PetModels.Length) * i;
                var temp = RotationPanel.rotation.eulerAngles;
                temp.z = targetAngle;
                rollBackAni = RotationPanel.DORotate(temp, 0.1f, RotateMode.Fast);
                if (immediately)
                    rollBackAni.Complete();
                break;
            }
        }
    }

    private void CalcCurrentSelect()
    {
        UnitUIModel neareastModel = null;
        for (int i = 0; i < m_PetModels.Length; i++)
        {
            var model = m_PetModels[i];
            if (model == null) continue;
            if (neareastModel == null) neareastModel = model;
            else neareastModel = neareastModel.Position.z < model.Position.z ? neareastModel : model;
        }

        FrontPetModel = neareastModel;
    }

    private void OnDestroy()
    {
        OnClickPetModel = null;
    }

    public async void PlayFrontPetEffect()
    {
        FrontPetEffect.SetActiveEx(true);
        await 3f;
        FrontPetEffect.SetActiveEx(false);
    }
}
