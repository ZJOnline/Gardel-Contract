using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;
using System.Text;

namespace FightLogic_Hotfix.Scripts.LogicObject
{
    public partial class LogicObjectBase
    {
        public void TurnFace()
        {
            FaceTo(Forward == FaceDir.Left ? FaceDir.Right : FaceDir.Left);
        }

        public void FaceTo(FaceDir forward)
        {
            if (forward != Forward)
            {
                Forward = forward;
                CastEvent(LogicObjectEvent.ForwardChange);
            }
        }

        public void FaceTo(LogicObjectBase logicObject)
        {
            FaceTo(logicObject.LogicPos);
        }

        public void FaceTo(FixVector3 logicPos)
        {
            FaceTo(logicPos.x);
        }

        public void FaceTo(FixVector2 logicPos)
        {
            FaceTo(logicPos.x);
        }

        public void FaceTo(Fix64 posX)
        {
            if (posX == LogicPosX)
                return;
            var forward = posX >= LogicPosX ? FaceDir.Right : FaceDir.Left;
            FaceTo(forward);
        }
    }
}
