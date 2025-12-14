using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 躲避物体的碰撞盒
    /// </summary>
    public class EscapeBoxCollider
    {
        private Transform m_target;
        public Vector2 Postion => m_target.localPosition;
        public Vector2 Size { get; private set; }
        public EscapeBoxCollider(Transform target, Vector2 size)
        {
            m_target = target;
            SetSize(size);
        }
        public void SetSize(Vector2 size) {
            Size = size;
        }
        /// <summary>
        /// 判断两个矩形是否相交
        /// 两个矩形相交的条件:两个矩形的中心距离在X和轴上都小于两个矩形长或宽的一半之和.
        /// </summary>
        public bool IsIntersect(EscapeBoxCollider target)
        {
            bool isIntersect;
            Vector2 moveOrthogonPos = target.Postion;
            Vector2 moveOrthogonScale = target.Size;
            //分别求出两个矩形X或Z轴的一半之和
            float halfSum_X = (moveOrthogonScale.x * 0.5f) + (Size.x * 0.5f);
            float halfSum_Y = (moveOrthogonScale.y * 0.5f) + (Size.y * 0.5f);
            //分别求出两个矩形X或Z轴的距离
            float distance_X = Mathf.Abs(moveOrthogonPos.x - Postion.x);
            float distance_Y = Mathf.Abs(moveOrthogonPos.y - Postion.y);
            //判断X和Z轴的是否小于他们各自的一半之和
            if (distance_X <= halfSum_X && distance_Y <= halfSum_Y)
            {
                isIntersect = true;
            }
            else
            {
                isIntersect = false;
            }
            return isIntersect;
        }
    }
}
