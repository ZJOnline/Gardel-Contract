using ETHotfix.UI;
using ETModel;
using ETModel.Proto;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.EventSystems.EventTrigger;
using GPCommon;

namespace ETHotfix
{
    public partial class NewbeeUI_FocusTreasureBox : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("FocusNode")]
        public GameObject FocusNode;

        public UnitViewer Target => CheckTarget();
        public int UnitId { get; private set; }
        bool m_targetRemoved;
        public async ETTask FocuseMistUnit(int unitId)
        {
            UnitId = unitId;
            FocusNode.SetActive(false);
            m_targetRemoved = false;

            await new WaitUntil(() =>
            {
                return Target != null;
            });

            MistBattleEnvironment.Instance.UnitSystem.OnRemoveUnitByServerCommand += Instance_OnRemoveUnit;
            await new WaitUntil(() => m_targetRemoved);
            MistBattleEnvironment.Instance.UnitSystem.OnRemoveUnitByServerCommand -= Instance_OnRemoveUnit;
        }

        private void Instance_OnRemoveUnit(MistUnit obj)
        {
            if (Target != null && Target.DataContext != null)
                m_targetRemoved = obj == Target.DataContext;
            else
                m_targetRemoved = true;
        }

        private void UpdateMaskPosition()
        {
            if (Target == null)
            {
                FocusNode.SetActiveEx(false);
                return;
            }

            var pos = Vector2.zero;
            if (Target is BagViewer bag)
            {
                pos = GameDocument.Instance.MistBattleManager.Initer.Camera.WorldToScreenPoint(bag.transform.position + (Vector3)bag.randomOffset);
            }
            else
            {
                pos = GameDocument.Instance.MistBattleManager.Initer.Camera.WorldToScreenPoint(Target.transform.position);
            }
            pos = GameDocument.Instance.UIManager.UICamera.ScreenToWorldPoint(pos);
            FocusNode.transform.position = new Vector3(pos.x, pos.y, FocusNode.transform.position.z);
            FocusNode.SetActiveEx(true);
        }

        private UnitViewer CheckTarget()
        {
            if (MistBattleEnvironment.Instance != null && GameDocument.Instance.MistBattleManager.Initer != null)
            {
                var target = MistBattleEnvironment.Instance.GetUnitById(UnitId);
                if (target != null)
                {
                    return MistBattleEnvironment.Instance.GetViewerByUnit(target);
                }
            }

            return null;
        }

        public void OnUpdate()
        {
            UpdateMaskPosition();
        }
    }
}
