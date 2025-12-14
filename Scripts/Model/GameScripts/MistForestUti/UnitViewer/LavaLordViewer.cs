using UnityEngine;

namespace GameClass
{
    public class LavaLordViewer : MistCommonViewer
    {
        public Collider2D WarningCollider;

        protected override void InitCollider()
        {
            Collider = WarningCollider;
        }
    }
}