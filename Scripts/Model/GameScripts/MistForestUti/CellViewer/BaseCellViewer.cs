using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class BaseCellViewer : MonoBehaviour
    {
        public virtual void SetData(CellObject dataContext)
        {
            if (dataContext.IsBlock)
            {
                var collider = gameObject.AddComponent<BoxCollider2D>();
                collider.size = Vector2.one;
                gameObject.layer = MistBattleEnvironment.OBSTRUCT_LAYER;
            }

            transform.localScale = Vector3.one;
            transform.localPosition = dataContext.UnityPosition + Vector2.one / 2;
        }
    }
}
